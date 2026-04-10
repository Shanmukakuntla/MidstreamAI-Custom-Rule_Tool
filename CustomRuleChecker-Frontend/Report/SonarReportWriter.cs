using System.Text;
using System.Text.Json;
using CustomRuleChecker_Frontend.Rules;

namespace CustomRuleChecker_Frontend.Report;

/// <summary>
/// Builds the SonarQube Generic Issue Import JSON from collected CheckResults
/// (same shape as tools/CustomRuleChecker).
/// </summary>
public static class SonarReportWriter
{
    private const string EngineId = "midstream-custom-frontend";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    public static void Write(
        string outputPath,
        IReadOnlyList<IRule> rules,
        IReadOnlyList<CheckResult> results,
        string sourceBaseDir,
        IReadOnlyList<SonarRuleDefinition>? additionalRuleDefinitions = null)
    {
        var ruleDefinitions = rules.Select(r =>
        {
            // Sonar external issues only accept org.sonar.api.rules.RuleType:
            // CODE_SMELL, BUG, VULNERABILITY, SECURITY_HOTSPOT (not ARCH, TESTING, etc.).
            var sonarType = NormalizeSonarRuleType(r.Type);
            return new SonarRuleDefinition(
                Id: r.Id,
                Name: r.Name,
                EngineId: EngineId,
                Description: r.Description,
                CleanCodeAttribute: MapCleanCodeAttribute(sonarType),
                Type: sonarType,
                Severity: r.Severity,
                Impacts: MapImpacts(sonarType, r.Severity));
        }).ToList();

        if (additionalRuleDefinitions is { Count: > 0 })
        {
            var seen = new HashSet<string>(ruleDefinitions.Select(r => r.Id), StringComparer.Ordinal);
            foreach (var extra in additionalRuleDefinitions)
            {
                if (!seen.Add(extra.Id))
                    continue;
                var t = NormalizeSonarRuleType(extra.Type);
                ruleDefinitions.Add(extra with
                {
                    Type = t,
                    CleanCodeAttribute = MapCleanCodeAttribute(t),
                    Impacts = MapImpacts(t, extra.Severity)
                });
            }
        }

        var lineCache = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);

        var issues = results.Select(r =>
        {
            string resolvedPath;
            try
            {
                resolvedPath = Path.GetFullPath(r.FilePath);
            }
            catch (ArgumentException)
            {
                resolvedPath = r.FilePath;
            }

            var path = ToSonarPath(resolvedPath, sourceBaseDir);
            var (adjStart, adjEnd, startCol, endCol) = ResolveTextRangeForSonar(
                lineCache,
                resolvedPath,
                r.StartLine,
                r.EndLine,
                r.StartColumn,
                r.EndColumn);

            return new SonarIssue(
                RuleId: r.RuleId,
                EffortMinutes: MapEffortMinutes(r.RuleId),
                PrimaryLocation: new SonarLocation(
                    Message: r.Message,
                    FilePath: path,
                    TextRange: new SonarTextRange(
                        StartLine: adjStart,
                        EndLine: adjEnd,
                        StartColumn: startCol,
                        EndColumn: endCol)));
        }).ToList();

        var report = new SonarReport(ruleDefinitions, issues);

        var dir = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);

        File.WriteAllText(outputPath, JsonSerializer.Serialize(report, JsonOptions));
    }

    private static string ToSonarPath(string absolutePath, string baseDir)
    {
        _ = baseDir;
        return Path.GetFullPath(absolutePath).Replace('\\', '/');
    }

    /// <summary>
    /// SonarQube 26+ rejects <c>startColumn</c> on an empty line. Trim leading/trailing blank lines from the range
    /// and omit columns when the target line has no characters.
    /// </summary>
    private static (int StartLine, int EndLine, int? StartColumn, int? EndColumn) ResolveTextRangeForSonar(
        Dictionary<string, string[]> lineCache,
        string absoluteFilePath,
        int startLine,
        int endLine,
        int startColumn,
        int endColumn)
    {
        if (!lineCache.TryGetValue(absoluteFilePath, out var lines))
        {
            try
            {
                lines = File.Exists(absoluteFilePath)
                    ? File.ReadAllLines(absoluteFilePath, Encoding.UTF8)
                    : Array.Empty<string>();
            }
            catch (IOException)
            {
                lines = Array.Empty<string>();
            }

            lineCache[absoluteFilePath] = lines;
        }

        var origStart = startLine;
        var origEnd = endLine;
        if (lines.Length == 0 || startLine < 1 || endLine < 1 || startLine > lines.Length || endLine > lines.Length
            || endLine < startLine)
            return (Math.Max(1, startLine), Math.Max(1, endLine), null, null);

        var s = startLine;
        var e = endLine;
        while (s <= e && string.IsNullOrWhiteSpace(lines[s - 1]))
            s++;
        while (e >= s && string.IsNullOrWhiteSpace(lines[e - 1]))
            e--;
        if (s > e)
        {
            s = origStart;
            e = Math.Max(origStart, origEnd);
            if (e > lines.Length) e = lines.Length;
            if (s > lines.Length) s = lines.Length;
        }

        if (string.IsNullOrEmpty(lines[s - 1]))
            return (s, e, null, null);

        if (s == e)
        {
            var (sc, ec) = ClampColumnsSingleLine(lines[s - 1], startColumn, endColumn);
            return (s, e, sc, ec);
        }

        var startClamped = ClampStartColumnOnLine(lines[s - 1], startColumn);
        var endClamped = ClampEndColumnOnLine(lines[e - 1], endColumn);
        if (lines[s - 1].Length == 0 || lines[e - 1].Length == 0)
            return (s, e, null, null);

        return (s, e, startClamped, endClamped);
    }

    private static (int? StartColumn, int? EndColumn) ClampColumnsSingleLine(string line, int startColumn, int endColumn)
    {
        var len = line.Length;
        if (len == 0)
            return (null, null);

        var maxStart = len - 1;
        var startClamped = Math.Clamp(startColumn, 0, maxStart);
        var endClamped = Math.Max(endColumn, startColumn + 1);
        endClamped = Math.Max(endClamped, startClamped + 1);
        endClamped = Math.Clamp(endClamped, startClamped + 1, len);
        return (startClamped, endClamped);
    }

    private static int ClampStartColumnOnLine(string line, int startColumn)
    {
        var len = line.Length;
        if (len == 0)
            return 0;
        return Math.Clamp(startColumn, 0, len - 1);
    }

    private static int ClampEndColumnOnLine(string line, int endColumnExclusive)
    {
        var len = line.Length;
        if (len == 0)
            return 0;
        var atLeastOne = Math.Max(endColumnExclusive, 1);
        return Math.Clamp(atLeastOne, 1, len);
    }

    /// <summary>
    /// Maps internal labels (e.g. architecture/testing) to values accepted by
    /// <c>org.sonar.api.rules.RuleType</c> when importing generic issue JSON.
    /// </summary>
    private static string NormalizeSonarRuleType(string type) => type switch
    {
        "CODE_SMELL" => "CODE_SMELL",
        "BUG" => "BUG",
        "VULNERABILITY" => "VULNERABILITY",
        "SECURITY_HOTSPOT" => "SECURITY_HOTSPOT",
        "ARCH" => "CODE_SMELL",
        "TESTING" => "CODE_SMELL",
        _ => "CODE_SMELL"
    };

    private static string MapCleanCodeAttribute(string ruleType) => ruleType switch
    {
        "BUG" => "LOGICAL",
        "VULNERABILITY" => "TRUSTWORTHY",
        "SECURITY_HOTSPOT" => "TRUSTWORTHY",
        _ => "CONVENTIONAL"
    };

    private static IReadOnlyList<SonarImpact> MapImpacts(string type, string severity)
    {
        var softwareQuality = type switch
        {
            "BUG" => "RELIABILITY",
            "VULNERABILITY" => "SECURITY",
            _ => "MAINTAINABILITY"
        };

        var mqrSeverity = severity switch
        {
            "BLOCKER" => "BLOCKER",
            "CRITICAL" => "HIGH",
            "MAJOR" => "MEDIUM",
            "MINOR" => "LOW",
            "INFO" => "INFO",
            _ => "MEDIUM"
        };

        return new[] { new SonarImpact(softwareQuality, mqrSeverity) };
    }

    /// <summary>Same effort hints as tools/CustomRuleChecker (shared rule ids).</summary>
    private static int MapEffortMinutes(string ruleId)
    {
        if (ruleId.StartsWith("eslint:", StringComparison.Ordinal))
            return 5;

        return ruleId switch
        {
            "MBA1001" => 10,
            "MBA1003" => 30,
            "MBA1007" => 15,
            "MBA1011" => 25,
            "MBA1014" => 15,
            "MBA1015" => 120,
            "MBA1016" => 45,
            "MBA1030" => 5,
            "MBA1031" => 25,
            "MBA1033" => 20,
            "MBA1034" => 15,
            "MBA1035" => 15,
            "MBA1036" => 15,
            "MBA1037" => 15,
            "MBA1018" => 45,
            "MBA1019" => 20,
            "MBA1020" => 25,
            "MBA1021" => 30,
            "MBA1022" => 15,
            "MBA1025" => 5,
            "MBA1026" => 10,
            "MBA1029" => 5,
            "MBA1038" => 20,
            "MBA1039" => 25,
            "MBA1040" => 15,
            "MBA1042" => 45,
            "MBA1043" => 30,
            "MBA1044" => 25,
            "MBA1045" => 15,
            "MBA1046" => 20,
            "MBA1047" => 30,
            "MBA1048" => 45,
            "MBA1049" => 30,
            "MBA1050" => 15,
            _ => 10
        };
    }
}
