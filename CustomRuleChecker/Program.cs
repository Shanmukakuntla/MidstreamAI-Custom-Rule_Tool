using CustomRuleChecker.Report;
using CustomRuleChecker.Rules;

// ── Usage ────────────────────────────────────────────────────────────────────
//   dotnet run --project tools/CustomRuleChecker -- <source-dir> <output-file>
//
//   <source-dir>   Root of the repository to scan (*.cs, *.csproj, *.json; minus
//                  bin/, obj/, .sonarqube/, tools/ itself; .cs excludes *.Tests projects)
//   <output-file>  Path to write the SonarQube generic-issue JSON
//
// Example:
//   dotnet run --project tools/CustomRuleChecker -- . reports/sonar-external.json
// ─────────────────────────────────────────────────────────────────────────────

if (args.Length < 2)
{
    Console.Error.WriteLine("Usage: CustomRuleChecker <source-dir> <output-file>");
    return 1;
}

var sourceDir  = Path.GetFullPath(args[0]);
var outputFile = Path.GetFullPath(args[1]);

if (!Directory.Exists(sourceDir))
{
    Console.Error.WriteLine($"Source directory not found: {sourceDir}");
    return 1;
}

// ── Rules ────────────────────────────────────────────────────────────────────
IReadOnlyList<IRule> rules =
[
    new OneClassPerFileRule(),
    new BroadCatchRule(),
    new MagicIndexerLiteralRule(),
    new MagicConfigKeyLiteralRule(),
    new MagicPathLiteralRule(),
    new MagicSpreadsheetNumericLiteralRule(),
    new ServiceLocatorRule(),
    new EnvironmentExitRule(),
    new HostedServiceExecuteAsyncTryCatchRule(),
    new RedundantAwaitTaskCompletedRule(),
    new PipelineCancellationTokenPropagationRule(),
    new SequentialPipelineTryIsolationRule(),
    new FileIoResilienceRule(),
    new ConsoleStructuredLoggingRule(),
    new LargeTypeDecompositionRule(),
    new DuplicateMethodAcrossTypesRule(),
    new UncInterpolatedPathPrefixRule(),
    new DynamicPathCombineSegmentsRule(),
    new PathDoubleDotLiteralRule(),
    new MutableStaticStateRule(),
    new UnusedParameterRule(),
    new CorrelationLoggingContextRule(),
    new OptionsStartupValidationRule(),
    new LogLevelMisuseRule(),
    new FileMutationAuditTrailRule(),
    new OutdatedPackageReferenceRule(),
    new RedundantStringNullCheckRule(),
    new DictionaryFirstOrDefaultLookupRule(),
    new JsonReloadOnChangeRule(),
    new HardcodedDeploymentPathRule(),
    new JsonLineCommentsRule(),
    new ControllerMultiplePrimitivesRule(),
    new LongMethodBodyRule(),
    new PublicApiMissingXmlDocRule(),
    new LocalDisposableResourceRule(),
    new ControllerPersistenceRule(),
    new DtoInstanceMethodRule(),
    new DtoDataAnnotationsValidationRule()
];

// ── Discover source files ─────────────────────────────────────────────────────
// Exact folder-name segments to skip entirely
var excludedSegments = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
{
    "bin", "obj", ".sonarqube", "tools", "TestResults"
};

var csFiles = Directory
    .EnumerateFiles(sourceDir, "*.cs", SearchOption.AllDirectories)
    .Where(f => !IsExcluded(f, sourceDir, excludedSegments))
    .Where(f => !IsTestProjectFile(f, sourceDir))
    .OrderBy(f => f)
    .ToList();

// *.csproj: include test projects (e.g. coverlet) for dependency rules; same exclusions as .cs
var csprojFiles = Directory
    .EnumerateFiles(sourceDir, "*.csproj", SearchOption.AllDirectories)
    .Where(f => !IsExcluded(f, sourceDir, excludedSegments))
    .OrderBy(f => f)
    .ToList();

var jsonFiles = Directory
    .EnumerateFiles(sourceDir, "*.json", SearchOption.AllDirectories)
    .Where(f => !IsExcluded(f, sourceDir, excludedSegments))
    .OrderBy(f => f)
    .ToList();

Console.WriteLine($"[CustomRuleChecker] Scanning {csFiles.Count} .cs + {csprojFiles.Count} .csproj + {jsonFiles.Count} .json in {sourceDir}");

// ── Load sources once (per-file rules + global duplicate-method pass) ─────────
var fileSources = new List<(string Path, string Source)>();
foreach (var file in csFiles)
{
    try
    {
        fileSources.Add((file, File.ReadAllText(file)));
    }
    catch (IOException ex)
    {
        Console.Error.WriteLine($"  [SKIP] Cannot read {file}: {ex.Message}");
    }
}

var csprojSources = new List<(string Path, string Source)>();
foreach (var file in csprojFiles)
{
    try
    {
        csprojSources.Add((file, File.ReadAllText(file)));
    }
    catch (IOException ex)
    {
        Console.Error.WriteLine($"  [SKIP] Cannot read {file}: {ex.Message}");
    }
}

var jsonSources = new List<(string Path, string Source)>();
foreach (var file in jsonFiles)
{
    try
    {
        jsonSources.Add((file, File.ReadAllText(file)));
    }
    catch (IOException ex)
    {
        Console.Error.WriteLine($"  [SKIP] Cannot read {file}: {ex.Message}");
    }
}

var allFileSources = fileSources.Concat(csprojSources).Concat(jsonSources).ToList();

// ── Run rules ─────────────────────────────────────────────────────────────────
var allResults = new List<CheckResult>();

foreach (var (file, source) in allFileSources)
{
    foreach (var rule in rules)
    {
        if (rule is DuplicateMethodAcrossTypesRule)
            continue;

        if (file.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase))
        {
            if (rule is not OutdatedPackageReferenceRule)
                continue;
        }
        else if (file.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
        {
            if (rule is not JsonLineCommentsRule)
                continue;
        }
        else
        {
            if (rule is OutdatedPackageReferenceRule or JsonLineCommentsRule)
                continue;
        }

        try
        {
            var violations = rule.Check(file, source).ToList();
            allResults.AddRange(violations);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"  [ERROR] Rule {rule.Id} failed on {file}: {ex.Message}");
        }
    }
}

allResults.AddRange(DuplicateMethodAcrossTypesRule.AnalyzeGlobal(fileSources));

// ── Write report ──────────────────────────────────────────────────────────────
SonarReportWriter.Write(outputFile, rules, allResults, sourceDir);

// ── Summary ───────────────────────────────────────────────────────────────────
Console.WriteLine($"[CustomRuleChecker] {allResults.Count} issue(s) found.");
Console.WriteLine($"[CustomRuleChecker] Report written → {outputFile}");

foreach (var group in allResults.GroupBy(r => r.RuleId).OrderBy(g => g.Key))
    Console.WriteLine($"  {group.Key}: {group.Count()} issue(s)");

return allResults.Count > 0 ? 0 : 0; // Always exit 0; CI decides whether to fail on count

// ── Helpers ───────────────────────────────────────────────────────────────────
static bool IsExcluded(string filePath, string baseDir, HashSet<string> excludedSegments)
{
    var relativePath = Path.GetRelativePath(baseDir, filePath);
    var segments = relativePath.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
    return segments.Any(seg => excludedSegments.Contains(seg));
}

/// <summary>
/// Excludes any file whose first path segment (i.e. the top-level folder under
/// the repo root) ends with ".Tests" — these are xUnit/MSTest projects and should
/// not be checked for production-code violations.
/// </summary>
static bool IsTestProjectFile(string filePath, string baseDir)
{
    var relativePath = Path.GetRelativePath(baseDir, filePath);
    var firstSegment = relativePath.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)[0];
    return firstSegment.EndsWith(".Tests", StringComparison.OrdinalIgnoreCase)
        || firstSegment.EndsWith(".Test", StringComparison.OrdinalIgnoreCase);
}
