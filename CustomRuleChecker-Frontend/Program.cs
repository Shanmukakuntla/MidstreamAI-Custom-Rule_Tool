using System.Text;
using CustomRuleChecker_Frontend.Eslint;
using CustomRuleChecker_Frontend.Report;
using CustomRuleChecker_Frontend.Rules;

// ── Usage ────────────────────────────────────────────────────────────────────
//   dotnet run --project tools/CustomRuleChecker-Frontend -- <source-dir> <output-file> [--no-eslint]
//
//   Scans: *.ts, *.tsx, *.js, *.jsx, *.mjs, *.cjs, *.html, *.htm, *.json
//   Always skips: any path under node_modules/, package.json (anywhere), tests (__tests__, *.test.*, …).
//   JSON: lockfiles excluded.
//
//   ESLint baseline (default): eslint:recommended + @typescript-eslint/recommended when TS tooling exists,
//   via a generated temp config (ignores the repo’s own eslint config). Set CRCF_ESLINT_PROJECT_CONFIG=1
//   to use only the project’s ESLint config. Requires eslint; ESLint 9+ also needs @eslint/js; TypeScript
//   needs typescript-eslint (or @typescript-eslint/parser + plugin). Pass --no-eslint to skip ESLint.
// ─────────────────────────────────────────────────────────────────────────────

var argv = args.Where(a => !string.Equals(a, "--no-eslint", StringComparison.OrdinalIgnoreCase)).ToArray();
var skipEslint = argv.Length != args.Length;

if (argv.Length < 2)
{
    Console.Error.WriteLine("Usage: CustomRuleChecker-Frontend <source-dir> <output-file> [--no-eslint]");
    return 1;
}

var sourceDir = Path.GetFullPath(argv[0]);
var outputFile = Path.GetFullPath(argv[1]);

if (!Directory.Exists(sourceDir))
{
    Console.Error.WriteLine($"Source directory not found: {sourceDir}");
    return 1;
}

IReadOnlyList<IRule> rules =
[
    // Core architecture (MFE1001, MFE1004, MFE1005)
    new OrganizeByFeatureDomainRule(),
    new SeparateHooksUtilsApiStateRule(),
    new SeparatePagesRoutesFeaturesUtilsRule(),
    // Core components (MFE1008–MFE1010)
    new ComponentSingleResponsibilityRule(),
    new LargeComponentDecompositionRule(),
    new PresentationalNoBusinessLogicRule(),
    // Core TypeScript (MFE1013, MFE1014, MFE1019)
    new ExplicitlyTypePropsStateContextRule(),
    new AvoidExplicitAnyRule(),
    new AvoidUnsafeTypeAssertionsRule(),
    // Core state (MFE1022, MFE1025, MFE1029)
    new KeepStateLocalRule(),
    new UseLocalStateByDefaultRule(),
    new NeverMutateReactStateRule(),
    // Core API & async (MFE1030–MFE1032, MFE1034–MFE1038, MFE1040)
    new CentralizeApiConfigRule(),
    new NoDirectApiInPresentationalRule(),
    new RouteBackendThroughApiLayerRule(),
    new ApiRequestsResponsesTypedRule(),
    new AsyncUiLoadingErrorEmptyStatesRule(),
    new AsyncEffectErrorHandlingRule(),
    new AsyncWorkCancellationCleanupRule(),
    new NoUnhandledRejectedPromisesRule(),
    // Core error handling (MFE1041–MFE1043, MFE1046)
    new NoSwallowExceptionsBroadCatchRule(),
    new ErrorsLoggedAndSurfacedRule(),
    new UseErrorBoundariesRule(),
    new AvoidRawConsoleInProductionRule(),
    // Core hooks (MFE1058, MFE1059, MFE1061)
    new FollowRulesOfHooksRule(),
    new ExtractReusableLogicToCustomHooksRule(),
    new SubscriptionsTimersCleanupRule(),
    // Core security (MFE1062–MFE1063, MFE1065–MFE1067)
    new NoHardcodedSecretsInFrontendRule(),
    new UseEnvironmentForConfigRule(),
    new SanitizeExternalHtmlRule(),
    new AvoidDangerouslySetInnerHtmlRule(),
    new TreatExternalInputAsUntrustedRule(),
    // Core reuse (MFE1075, MFE1077)
    new AvoidCopyPasteImplementationsRule(),
    new NoPrematureOverAbstractionRule(),
    // Core testing (MFE1078–MFE1081)
    new WriteUnitTestsComponentsHooksUtilsRule(),
    new WriteIntegrationTestsFeatureFlowsRule(),
    new CoverCriticalUserJourneysE2eRule(),
    new BehaviorDrivenTestsOverImplementationDetailRule()
];

// node_modules is mandatory — also enforced by IsUnderNodeModules() on every enumerated file.
var excludedSegments = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
{
    "node_modules", "bin", "obj", ".git", ".sonarqube", "dist", "build", "coverage",
    ".next", ".nuxt", "out", "target", "TestResults",
    "__tests__", "__mocks__", "e2e", "cypress", "playwright", "playwright-report",
    "vendor", ".jest", "storybook-static"
};

var scriptAndMarkupExtensions = new[]
{
    ".ts", ".tsx", ".js", ".jsx", ".mjs", ".cjs", ".html", ".htm"
};

var scriptFiles = scriptAndMarkupExtensions
    .SelectMany(ext => Directory.EnumerateFiles(sourceDir, "*" + ext, SearchOption.AllDirectories))
    .Where(f => !IsUnderNodeModules(f, sourceDir))
    .Where(f => !IsExcluded(f, sourceDir, excludedSegments))
    .Where(f => !IsMinifiedBundle(f))
    .Where(FrontendRuleHelpers.ShouldScanScriptOrMarkupFile)
    .OrderBy(f => f, StringComparer.OrdinalIgnoreCase)
    .ToList();

var jsonFiles = Directory
    .EnumerateFiles(sourceDir, "*.json", SearchOption.AllDirectories)
    .Where(f => !IsUnderNodeModules(f, sourceDir))
    .Where(f => !IsExcluded(f, sourceDir, excludedSegments))
    .Where(f => !IsLockfile(f))
    .Where(f => !IsPackageJsonFile(f))
    .Where(FrontendRuleHelpers.ShouldScanJsonFile)
    .OrderBy(f => f, StringComparer.OrdinalIgnoreCase)
    .ToList();

Console.WriteLine(
    $"[CustomRuleChecker-Frontend] {scriptFiles.Count} script/markup + {jsonFiles.Count} .json under {sourceDir}");

var allResults = new List<CheckResult>();

foreach (var file in scriptFiles)
{
    if (!TryRead(file, out var source))
        continue;

    var ext = Path.GetExtension(file);
    RunRulesForFile(rules, file, ext, source, allResults);
}

foreach (var file in jsonFiles)
{
    if (!TryRead(file, out var source))
        continue;

    var ext = Path.GetExtension(file);
    RunRulesForFile(rules, file, ext, source, allResults);
}

List<SonarRuleDefinition>? eslintRuleDefs = null;
if (!skipEslint)
{
    if (EslintAnalyzer.TryAnalyze(sourceDir, excludedSegments, out var eslintResults, out var eslintDefs, out var eslintDiag))
    {
        allResults.AddRange(eslintResults);
        eslintRuleDefs = eslintDefs;
        if (eslintResults.Count > 0)
            Console.WriteLine($"[CustomRuleChecker-Frontend] ESLint: {eslintResults.Count} issue(s) merged into report.");
    }
    else if (!string.IsNullOrEmpty(eslintDiag))
    {
        Console.WriteLine($"[CustomRuleChecker-Frontend] {eslintDiag}");
    }
}

SonarReportWriter.Write(outputFile, rules, allResults, sourceDir, eslintRuleDefs);

Console.WriteLine($"[CustomRuleChecker-Frontend] {allResults.Count} issue(s) found.");
Console.WriteLine($"[CustomRuleChecker-Frontend] Report written → {outputFile}");

foreach (var group in allResults.GroupBy(r => r.RuleId).OrderBy(g => g.Key))
    Console.WriteLine($"  {group.Key}: {group.Count()} issue(s)");

return 0;

static void RunRulesForFile(
    IReadOnlyList<IRule> rules,
    string file,
    string ext,
    string source,
    List<CheckResult> sink)
{
    foreach (var rule in rules)
    {
        if (rule.FileExtensions.Count > 0 && !rule.FileExtensions.Contains(ext))
            continue;

        try
        {
            sink.AddRange(rule.Check(file, source));
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"  [ERROR] Rule {rule.Id} failed on {file}: {ex.Message}");
        }
    }
}

static bool TryRead(string file, out string source)
{
    try
    {
        source = File.ReadAllText(file, Encoding.UTF8);
        return true;
    }
    catch (IOException ex)
    {
        Console.Error.WriteLine($"  [SKIP] Cannot read {file}: {ex.Message}");
        source = "";
        return false;
    }
}

static bool IsExcluded(string filePath, string baseDir, HashSet<string> excludedSegments)
{
    var relativePath = Path.GetRelativePath(baseDir, filePath);
    var segments = relativePath.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
    return segments.Any(seg => excludedSegments.Contains(seg));
}

/// <summary>Always skip files inside a <c>node_modules</c> directory (defense in depth beside <see cref="IsExcluded"/>).</summary>
static bool IsUnderNodeModules(string filePath, string baseDir)
{
    try
    {
        var rel = Path.GetRelativePath(baseDir, filePath);
        return rel.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
            .Any(seg => seg.Equals("node_modules", StringComparison.OrdinalIgnoreCase));
    }
    catch (ArgumentException)
    {
        return false;
    }
}

static bool IsPackageJsonFile(string filePath) =>
    Path.GetFileName(filePath).Equals("package.json", StringComparison.OrdinalIgnoreCase);

static bool IsMinifiedBundle(string filePath)
{
    var name = Path.GetFileName(filePath);
    return name.EndsWith(".min.js", StringComparison.OrdinalIgnoreCase)
        || name.EndsWith(".min.css", StringComparison.OrdinalIgnoreCase);
}

static bool IsLockfile(string filePath)
{
    var n = Path.GetFileName(filePath);
    return n.Equals("package-lock.json", StringComparison.OrdinalIgnoreCase)
        || n.Equals("npm-shrinkwrap.json", StringComparison.OrdinalIgnoreCase);
}
