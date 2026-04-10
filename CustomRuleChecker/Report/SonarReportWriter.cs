using System.Text;
using System.Text.Json;
using CustomRuleChecker.Rules;

namespace CustomRuleChecker.Report;

/// <summary>
/// Builds the SonarQube Generic Issue Import JSON from collected CheckResults
/// and writes it to the specified output path.
/// </summary>
public static class SonarReportWriter
{
    private const string EngineId = "midstream-custom-csharp";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    public static void Write(
        string outputPath,
        IReadOnlyList<IRule> rules,
        IReadOnlyList<CheckResult> results,
        string sourceBaseDir)
    {
        var ruleDefinitions = rules.Select(r => new SonarRuleDefinition(
            Id: r.Id,
            Name: r.Name,
            EngineId: EngineId,
            Description: r.Description,
            CleanCodeAttribute: MapCleanCodeAttribute(r.Type),
            Type: r.Type,
            Severity: r.Severity,
            Impacts: MapImpacts(r.Type, r.Severity))).ToList();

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
            var (startCol, endCol) = ClampTextRangeToSourceLine(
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
                        StartLine: r.StartLine,
                        EndLine: r.EndLine,
                        StartColumn: startCol,
                        EndColumn: endCol)));
        }).ToList();

        var report = new SonarReport(ruleDefinitions, issues);

        var dir = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);

        File.WriteAllText(outputPath, JsonSerializer.Serialize(report, JsonOptions));
    }

    /// <summary>
    /// Returns the absolute path with forward slashes.
    /// Absolute paths are unambiguous across SonarQube multi-module project layouts —
    /// relative paths can resolve against the wrong module's sonar.projectBaseDir.
    /// </summary>
    private static string ToSonarPath(string absolutePath, string baseDir)
    {
        _ = baseDir; // kept in signature for future flexibility
        return Path.GetFullPath(absolutePath).Replace('\\', '/');
    }

    /// <summary>
    /// SonarQube rejects external issues when start/end column exceed the indexed line length
    /// (e.g. Roslyn spans inside verbatim strings can map to a short physical line). Clamp to valid offsets.
    /// Columns are 0-based; end column is exclusive (standard Sonar text range).
    /// For multi-line ranges, Sonar validates the start pointer on <paramref name="startLine"/> and the end
    /// pointer on <paramref name="endLine"/> — columns must be clamped per line, not using only the first line.
    /// </summary>
    private static (int StartColumn, int EndColumn) ClampTextRangeToSourceLine(
        Dictionary<string, string[]> lineCache,
        string absoluteFilePath,
        int startLine,
        int endLine,
        int startColumn,
        int endColumn)
    {
        // Normalize so cache key matches across runs; avoid leaking raw columns when file is missing or empty.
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

        if (lines.Length == 0 || startLine < 1 || endLine < 1 || startLine > lines.Length || endLine > lines.Length
            || endLine < startLine)
            return (0, 1);

        if (startLine == endLine)
            return ClampColumnsSingleLine(lines[startLine - 1], startColumn, endColumn);

        // Multi-line: start column applies to the first line; end column (exclusive) applies to the last line.
        var startClamped = ClampStartColumnOnLine(lines[startLine - 1], startColumn);
        var endClamped = ClampEndColumnOnLine(lines[endLine - 1], endColumn);
        return (startClamped, endClamped);
    }

    /// <summary>Single physical line: 0-based start, exclusive end, both on <paramref name="line"/>.</summary>
    private static (int StartColumn, int EndColumn) ClampColumnsSingleLine(string line, int startColumn, int endColumn)
    {
        var len = line.Length;
        if (len == 0)
            return (0, 0);

        // Sonar: 0-based columns; endColumn is exclusive. Valid start ∈ [0, len-1], end ∈ (start, len].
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

    /// <summary>Exclusive end offset on the last line of a multi-line range; valid values are 1..len.</summary>
    private static int ClampEndColumnOnLine(string line, int endColumnExclusive)
    {
        var len = line.Length;
        if (len == 0)
            return 0;
        var atLeastOne = Math.Max(endColumnExclusive, 1);
        return Math.Clamp(atLeastOne, 1, len);
    }

    private static string MapCleanCodeAttribute(string ruleType) => ruleType switch
    {
        "BUG" => "LOGICAL",
        "VULNERABILITY" => "TRUSTWORTHY",
        "SECURITY_HOTSPOT" => "TRUSTWORTHY",
        _ => "CONVENTIONAL"
    };

    /// <summary>
    /// SonarQube 10.8+ (MQR mode) expects <c>impacts</c> on each rule; BUG rules need RELIABILITY or issues are not imported.
    /// See: generic issue import format — impacts.softwareQuality / impacts.severity.
    /// </summary>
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

    private static int MapEffortMinutes(string ruleId) => ruleId switch
    {
        "MBA1001" => 10,   // One class per file — easy split
        "MBA1003" => 30,   // Broad catch — requires understanding the exception flow
        "MBA1007" => 15,   // Magic indexer key literals (ACTION-11)
        "MBA1008" => 20,   // Service locator — refactor constructor
        "MBA1010" => 15,   // Environment.Exit — replace with StopApplication
        "MBA1011" => 25,   // ExecuteAsync try-catch on hosted workers
        "MBA1012" => 60,   // File I/O without try / transactional write guidance
        "MBA1014" => 15,   // Console.Write* → structured logging (Serilog / ILogger)
        "MBA1015" => 120,  // Large / god-class decomposition
        "MBA1016" => 45,   // Duplicate method signature across types (DRY)
        "MBA1017" => 30,   // UNC interpolated path prefix
        "MBA1030" => 5,    // Redundant await Task.CompletedTask
        "MBA1031" => 25,   // Pipeline CancellationToken propagation
        "MBA1032" => 30,   // Sequential pipeline try isolation
        "MBA1033" => 20,   // Dynamic Path.Combine segments
        "MBA1034" => 15,   // Path literal with '..'
        "MBA1035" => 15,   // Magic configuration key literals
        "MBA1036" => 15,   // Magic path/filename literals
        "MBA1037" => 15,   // Magic spreadsheet Row/Column/Offset numbers
        "MBA1018" => 45,   // Mutable static / SetCurrent* ambient state
        "MBA1019" => 20,   // Unused parameter — remove or discard; update callers if needed
        "MBA1020" => 25,   // Correlation / path verbosity — LogContext, PushProperty, Debug for full paths (ACTION-12)
        "MBA1021" => 30,   // Options BindConfiguration + ValidateDataAnnotations + ValidateOnStart (ACTION-13)
        "MBA1022" => 15,   // Log level / exception-first logging (ACTION-14)
        "MBA1023" => 25,   // File mutation audit trail — structured log / Serilog sink (ACTION-15)
        "MBA1024" => 10,   // Outdated PackageReference vs policy floor (ACTION-16)
        "MBA1025" => 5,    // Redundant IsNullOrEmpty || IsNullOrWhiteSpace (ACTION-17)
        "MBA1026" => 10,   // FirstOrDefault(.Key == …) → TryGetValue hint (ACTION-17)
        "MBA1027" => 5,    // AddJsonFile reloadOnChange (ACTION-18)
        "MBA1028" => 5,    // Hardcoded deployment path literals (ACTION-18)
        "MBA1029" => 5,    // JSON line comments vs RFC 8259 (ACTION-18)
        _ => 10
    };
}
