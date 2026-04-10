using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using CustomRuleChecker_Frontend.Report;
using CustomRuleChecker_Frontend.Rules;

namespace CustomRuleChecker_Frontend.Eslint;

/// <summary>
/// Runs ESLint with JSON output on <paramref name="scanDirectory"/>.
/// By default applies a <strong>baseline JS/TS standards</strong> profile (<c>eslint:recommended</c> plus
/// <c>@typescript-eslint/recommended</c> when TypeScript ESLint packages exist), independent of the
/// repo's own ESLint config. Set env <c>CRCF_ESLINT_PROJECT_CONFIG=1</c> to use only the project's config.
/// </summary>
public static class EslintAnalyzer
{
    private const string RuleIdPrefix = "eslint:";
    private const string EngineId = "eslint";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static bool TryAnalyze(
        string scanDirectory,
        IReadOnlySet<string> excludedPathSegments,
        [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out List<CheckResult>? results,
        [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out List<SonarRuleDefinition>? ruleDefinitions,
        out string? skipOrErrorMessage)
    {
        results = null;
        ruleDefinitions = null;
        skipOrErrorMessage = null;

        if (!Directory.Exists(scanDirectory))
        {
            skipOrErrorMessage = "ESLint: scan directory does not exist.";
            return false;
        }

        var eslintExe = ResolveEslintExecutable(scanDirectory);
        if (eslintExe is null)
        {
            skipOrErrorMessage =
                "ESLint: not found (install devDependency eslint or set ESLINT_EXE to the eslint CLI path). Skipping.";
            return false;
        }

        var useProjectConfigOnly = string.Equals(
            Environment.GetEnvironmentVariable("CRCF_ESLINT_PROJECT_CONFIG"),
            "1",
            StringComparison.OrdinalIgnoreCase)
            || string.Equals(
                Environment.GetEnvironmentVariable("CRCF_ESLINT_PROJECT_CONFIG"),
                "true",
                StringComparison.OrdinalIgnoreCase);

        string? tempConfigPath = null;
        var eslintMajor = 8;
        try
        {
            if (!useProjectConfigOnly)
            {
                TryGetEslintMajor(eslintExe, scanDirectory, out eslintMajor);
                if (eslintMajor >= 9)
                {
                    if (!TryWriteFlatBaselineConfig(scanDirectory, out tempConfigPath, out var flatErr))
                    {
                        skipOrErrorMessage = flatErr;
                        return false;
                    }
                }
                else
                {
                    if (!TryWriteClassicBaselineConfig(scanDirectory, out tempConfigPath, out var classicErr))
                    {
                        skipOrErrorMessage = classicErr;
                        return false;
                    }
                }
            }

            var psi = new ProcessStartInfo
            {
                WorkingDirectory = scanDirectory,
                FileName = eslintExe,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8,
                CreateNoWindow = true
            };

            if (useProjectConfigOnly)
            {
                AddProjectOnlyArgs(psi.ArgumentList);
            }
            else if (eslintMajor >= 9)
            {
                AddFlatBaselineArgs(psi.ArgumentList, tempConfigPath!);
            }
            else
            {
                var ext = HasTypeScriptEslint(scanDirectory)
                    ? ".js,.jsx,.cjs,.mjs,.ts,.tsx"
                    : ".js,.jsx,.cjs,.mjs";
                AddClassicBaselineArgs(psi.ArgumentList, tempConfigPath!, scanDirectory, ext);
            }

            string stdout;
            string stderr;
            int exit;
            try
            {
                using var p = new Process { StartInfo = psi };
                if (!p.Start())
                {
                    skipOrErrorMessage = "ESLint: failed to start process.";
                    return false;
                }

                stdout = p.StandardOutput.ReadToEnd();
                stderr = p.StandardError.ReadToEnd();
                if (!p.WaitForExit(milliseconds: 300_000))
                {
                    try { p.Kill(entireProcessTree: true); } catch { /* ignore */ }
                    skipOrErrorMessage = "ESLint: timed out after 5 minutes.";
                    return false;
                }
                exit = p.ExitCode;
            }
            catch (Exception ex)
            {
                skipOrErrorMessage = $"ESLint: execution failed — {ex.Message}";
                return false;
            }

            if (exit == 2 && string.IsNullOrWhiteSpace(stdout))
            {
                skipOrErrorMessage = $"ESLint: failed (exit {exit}). {(stderr.Trim().Length > 0 ? stderr.Trim() : "No JSON output.")}";
                return false;
            }

            List<EslintFileResult>? files;
            try
            {
                files = JsonSerializer.Deserialize<List<EslintFileResult>>(stdout, JsonOptions);
            }
            catch (JsonException ex)
            {
                skipOrErrorMessage = $"ESLint: invalid JSON output — {ex.Message}";
                return false;
            }

            if (files is null)
            {
                skipOrErrorMessage = "ESLint: empty parse result.";
                return false;
            }

            results = new List<CheckResult>();
            var ruleMeta = new Dictionary<string, (string Name, string Desc, string Type, string Severity)>(StringComparer.Ordinal);

            foreach (var file in files)
            {
                if (string.IsNullOrEmpty(file.FilePath))
                    continue;
                var normalized = file.FilePath.Replace('/', Path.DirectorySeparatorChar);
                var full = Path.IsPathRooted(normalized)
                    ? Path.GetFullPath(normalized)
                    : Path.GetFullPath(Path.Combine(scanDirectory, normalized));
                if (IsExcluded(full, scanDirectory, excludedPathSegments))
                    continue;
                if (full.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
                {
                    if (!FrontendRuleHelpers.ShouldScanJsonFile(full))
                        continue;
                }
                else if (!FrontendRuleHelpers.ShouldScanScriptOrMarkupFile(full))
                {
                    continue;
                }

                foreach (var msg in file.Messages)
                {
                    if (string.IsNullOrEmpty(msg.RuleId))
                        continue;

                    var sonarRuleId = RuleIdPrefix + msg.RuleId;
                    if (!ruleMeta.ContainsKey(sonarRuleId))
                        ruleMeta[sonarRuleId] = BuildRuleMeta(msg.RuleId, msg.Severity);

                    var (startLine, endLine, startCol0, endCol0) = ToSonarRange(msg);
                    results.Add(new CheckResult(
                        sonarRuleId,
                        msg.Message.Trim(),
                        full,
                        startLine,
                        endLine,
                        startCol0,
                        endCol0));
                }
            }

            ruleDefinitions = ruleMeta.Select(kv =>
            {
                var m = kv.Value;
                return new SonarRuleDefinition(
                    Id: kv.Key,
                    Name: m.Name,
                    EngineId: EngineId,
                    Description: m.Desc,
                    CleanCodeAttribute: MapCleanCodeAttribute(m.Type),
                    Type: m.Type,
                    Severity: m.Severity,
                    Impacts: MapImpacts(m.Type, m.Severity));
            }).ToList();

            skipOrErrorMessage = null;
            return true;
        }
        finally
        {
            if (tempConfigPath is not null)
            {
                try { File.Delete(tempConfigPath); } catch { /* ignore */ }
            }
        }
    }

    private static void AddProjectOnlyArgs(IList<string> args)
    {
        args.Add(".");
        args.Add("--ext");
        args.Add(".js,.jsx,.cjs,.mjs,.ts,.tsx");
        args.Add("--format");
        args.Add("json");
        args.Add("--no-error-on-unmatched-pattern");
    }

    private static void AddClassicBaselineArgs(IList<string> args, string configPath, string scanDirectory, string extensions)
    {
        args.Add(".");
        args.Add("--no-eslintrc");
        args.Add("--config");
        args.Add(configPath);
        args.Add("--resolve-plugins-relative-to");
        args.Add(scanDirectory);
        args.Add("--ext");
        args.Add(extensions);
        args.Add("--format");
        args.Add("json");
        args.Add("--no-error-on-unmatched-pattern");
    }

    private static void AddFlatBaselineArgs(IList<string> args, string configPath)
    {
        args.Add(".");
        args.Add("--config");
        args.Add(configPath);
        args.Add("--format");
        args.Add("json");
        args.Add("--no-error-on-unmatched-pattern");
    }

    private static void TryGetEslintMajor(string eslintExe, string workingDir, out int major)
    {
        major = 8;
        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = eslintExe,
                ArgumentList = { "--version" },
                WorkingDirectory = workingDir,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };
            using var p = Process.Start(psi);
            if (p is null)
                return;
            var v = p.StandardOutput.ReadToEnd().Trim();
            p.WaitForExit(30_000);
            var digits = new string(v.SkipWhile(c => !char.IsDigit(c)).TakeWhile(c => char.IsDigit(c) || c == '.').ToArray());
            var parts = digits.Split('.', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length > 0 && int.TryParse(parts[0], out var m))
                major = m;
        }
        catch
        {
            /* keep default */
        }
    }

    private static bool HasPackage(string scanDirectory, string packageName)
    {
        var rel = Path.Combine("node_modules", packageName.Replace('/', Path.DirectorySeparatorChar));
        var dir = Path.Combine(scanDirectory, rel);
        return Directory.Exists(dir) && File.Exists(Path.Combine(dir, "package.json"));
    }

    /// <summary>typescript-eslint v8+ unified package, or classic parser+plugin.</summary>
    private static bool HasTypeScriptEslint(string scanDirectory) =>
        HasPackage(scanDirectory, "typescript-eslint")
        || (HasPackage(scanDirectory, "@typescript-eslint/parser")
            && HasPackage(scanDirectory, "@typescript-eslint/eslint-plugin"));

    private static bool HasUnifiedTypeScriptEslint(string scanDirectory) =>
        HasPackage(scanDirectory, "typescript-eslint");

    private static bool TryWriteClassicBaselineConfig(string scanDirectory, out string? path, out string? error)
    {
        path = null;
        error = null;

        var hasTs = HasTypeScriptEslint(scanDirectory);
        var tsBlock = hasTs
            ? @"
    {
      files: ['*.ts', '*.tsx'],
      env: { es2022: true, node: true, browser: true },
      extends: ['eslint:recommended', 'plugin:@typescript-eslint/recommended'],
      parser: '@typescript-eslint/parser',
      plugins: ['@typescript-eslint'],
      parserOptions: { ecmaVersion: 'latest', sourceType: 'module' },
    },
"
            : "";

        if (!hasTs && HasAnyTsFiles(scanDirectory))
        {
            error =
                "ESLint: .ts/.tsx files found but typescript-eslint is not installed. " +
                "Run: npm i -D typescript-eslint (or @typescript-eslint/parser + @typescript-eslint/eslint-plugin). Skipping.";
            return false;
        }

        var body = $@"'use strict';
module.exports = {{
  root: true,
  ignorePatterns: [
    'node_modules/**',
    'dist/**',
    'build/**',
    'coverage/**',
    '.next/**',
    'out/**',
    'bin/**',
    'obj/**',
    '**/package.json',
    '**/*.test.*',
    '**/*.spec.*',
    '**/*.stories.*',
    '**/__tests__/**',
    '**/__mocks__/**',
    '**/e2e/**',
    '**/cypress/**',
    '**/playwright/**',
  ],
  overrides: [
    {{
      files: ['*.js', '*.jsx', '*.mjs', '*.cjs'],
      env: {{ es2022: true, node: true, browser: true }},
      extends: ['eslint:recommended'],
      parserOptions: {{ ecmaVersion: 'latest', sourceType: 'module' }},
    }},{tsBlock}
  ],
}};
";
        var target = Path.Combine(Path.GetTempPath(), $"crcf-eslint-{Guid.NewGuid():N}.cjs");
        try
        {
            File.WriteAllText(target, body, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            path = target;
            return true;
        }
        catch (Exception ex)
        {
            error = $"ESLint: could not write temp config — {ex.Message}";
            return false;
        }
    }

    private const string BaselineConfigIgnoreLine =
        "'**/node_modules/**', '**/dist/**', '**/build/**', '**/coverage/**', '**/.next/**', '**/out/**', '**/bin/**', '**/obj/**', "
        + "'**/package.json', '**/package-lock.json', '**/*.test.*', '**/*.spec.*', '**/*.stories.*', '**/__tests__/**', '**/__mocks__/**', "
        + "'**/e2e/**', '**/cypress/**', '**/playwright/**', '**/.crcf-eslint-baseline-*.mjs'";

    private static bool TryWriteFlatBaselineConfig(string scanDirectory, out string? path, out string? error)
    {
        path = null;
        error = null;

        var hasJs = HasPackage(scanDirectory, "@eslint/js");
        var hasTs = HasTypeScriptEslint(scanDirectory);

        if (!hasJs)
        {
            error =
                "ESLint 9+ requires @eslint/js for the built-in standards profile. " +
                "Run: npm i -D @eslint/js (and typescript-eslint for TypeScript). Or set CRCF_ESLINT_PROJECT_CONFIG=1 to use only your eslint.config. Skipping.";
            return false;
        }

        if (!hasTs && HasAnyTsFiles(scanDirectory))
        {
            error =
                "ESLint 9+: .ts/.tsx found but TypeScript ESLint is not installed. " +
                "Run: npm i -D typescript-eslint (or @typescript-eslint/parser + @typescript-eslint/eslint-plugin). " +
                "Or set CRCF_ESLINT_PROJECT_CONFIG=1. Skipping.";
            return false;
        }

        string content;
        if (hasTs && HasUnifiedTypeScriptEslint(scanDirectory))
        {
            content = $@"import eslint from '@eslint/js';
import tseslint from 'typescript-eslint';

export default tseslint.config(
  {{ ignores: [{BaselineConfigIgnoreLine}] }},
  eslint.configs.recommended,
  ...tseslint.configs.recommended,
);
";
        }
        else if (hasTs)
        {
            content = $@"import eslint from '@eslint/js';
import tsplugin from '@typescript-eslint/eslint-plugin';

export default [
  {{ ignores: [{BaselineConfigIgnoreLine}] }},
  eslint.configs.recommended,
  {{
    ...tsplugin.configs.recommended,
    files: ['**/*.ts', '**/*.tsx'],
  }},
];
";
        }
        else
        {
            content = $@"import eslint from '@eslint/js';

export default [
  {{ ignores: [{BaselineConfigIgnoreLine}] }},
  eslint.configs.recommended,
];
";
        }

        // Write under the scan directory so Node can resolve @eslint/js from node_modules.
        var target = Path.Combine(scanDirectory, $".crcf-eslint-baseline-{Guid.NewGuid():N}.mjs");
        try
        {
            File.WriteAllText(target, content, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            path = target;
            return true;
        }
        catch (Exception ex)
        {
            error = $"ESLint: could not write temp config — {ex.Message}";
            return false;
        }
    }

    private static bool HasAnyTsFiles(string scanDirectory)
    {
        foreach (var ext in new[] { "*.ts", "*.tsx" })
        {
            foreach (var f in Directory.EnumerateFiles(scanDirectory, ext, SearchOption.AllDirectories))
            {
                if (f.Contains($"{Path.DirectorySeparatorChar}node_modules{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase))
                    continue;
                return true;
            }
        }
        return false;
    }

    private static (string Name, string Desc, string Type, string Severity) BuildRuleMeta(string eslintRuleId, int severity)
    {
        var name = $"ESLint: {eslintRuleId}";
        var desc = severity >= 2
            ? $"ESLint error — {eslintRuleId} (baseline JS/TS standards: eslint:recommended / typescript-eslint recommended)."
            : $"ESLint warning — {eslintRuleId} (baseline JS/TS standards: eslint:recommended / typescript-eslint recommended).";
        var sonarSev = severity >= 2 ? "MAJOR" : "MINOR";
        var type = eslintRuleId.Contains("security", StringComparison.OrdinalIgnoreCase)
            || eslintRuleId.Contains("injection", StringComparison.OrdinalIgnoreCase)
            ? "VULNERABILITY"
            : "CODE_SMELL";
        return (name, desc, type, sonarSev);
    }

    private static (int StartLine, int EndLine, int StartCol0, int EndColExclusive) ToSonarRange(EslintMessage msg)
    {
        var line = Math.Max(1, msg.Line);
        var endLine = msg.EndLine is > 0 ? msg.EndLine.Value : line;
        var startCol0 = msg.Column > 0 ? msg.Column - 1 : 0;
        int endColExclusive;
        if (msg.EndColumn is > 0)
            endColExclusive = msg.EndColumn.Value - 1;
        else
            endColExclusive = startCol0 + 1;

        if (endColExclusive <= startCol0)
            endColExclusive = startCol0 + 1;
        if (endLine < line)
            endLine = line;

        return (line, endLine, startCol0, endColExclusive);
    }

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

    private static bool IsExcluded(string filePath, string baseDir, IReadOnlySet<string> excludedSegments)
    {
        var relativePath = Path.GetRelativePath(baseDir, filePath);
        var segments = relativePath.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        return segments.Any(seg => excludedSegments.Contains(seg));
    }

    private static string? ResolveEslintExecutable(string scanDirectory)
    {
        var env = Environment.GetEnvironmentVariable("ESLINT_EXE");
        if (!string.IsNullOrWhiteSpace(env))
        {
            var p = Environment.ExpandEnvironmentVariables(env.Trim().Trim('"'));
            if (File.Exists(p))
                return p;
        }

        var binDir = Path.Combine(scanDirectory, "node_modules", ".bin");
        var win = Path.Combine(binDir, "eslint.cmd");
        if (File.Exists(win))
            return win;
        var unix = Path.Combine(binDir, "eslint");
        if (File.Exists(unix))
            return unix;

        return FindEslintOnPath();
    }

    private static string? FindEslintOnPath()
    {
        var path = Environment.GetEnvironmentVariable("PATH");
        if (string.IsNullOrEmpty(path))
            return null;

        foreach (var dir in path.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            if (string.IsNullOrWhiteSpace(dir))
                continue;
            try
            {
                if (OperatingSystem.IsWindows())
                {
                    var cmd = Path.Combine(dir, "eslint.cmd");
                    if (File.Exists(cmd))
                        return cmd;
                }

                var sh = Path.Combine(dir, "eslint");
                if (File.Exists(sh))
                    return sh;
            }
            catch
            {
                // invalid path segment
            }
        }

        return null;
    }

    private sealed class EslintFileResult
    {
        [JsonPropertyName("filePath")]
        public string FilePath { get; init; } = "";

        [JsonPropertyName("messages")]
        public List<EslintMessage> Messages { get; init; } = new();
    }

    private sealed class EslintMessage
    {
        [JsonPropertyName("ruleId")]
        public string? RuleId { get; init; }

        [JsonPropertyName("severity")]
        public int Severity { get; init; }

        [JsonPropertyName("message")]
        public string Message { get; init; } = "";

        [JsonPropertyName("line")]
        public int Line { get; init; }

        [JsonPropertyName("column")]
        public int Column { get; init; }

        [JsonPropertyName("endLine")]
        public int? EndLine { get; init; }

        [JsonPropertyName("endColumn")]
        public int? EndColumn { get; init; }
    }
}
