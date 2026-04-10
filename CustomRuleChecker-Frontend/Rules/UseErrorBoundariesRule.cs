using System.Text.RegularExpressions;

namespace CustomRuleChecker_Frontend.Rules;

/// <summary>MFE1043 — Page/route-level components that fetch async data should be wrapped in an ErrorBoundary.</summary>
/// <remarks>
/// Determining whether ANY component in the app is missing an ErrorBoundary requires a full
/// component tree traversal and is NOT POSSIBLE from single-file analysis.
/// This rule catches the highest-impact case: page or route-level components (.tsx files in
/// /pages/ or /routes/) that fetch remote data (fetch/axios/useQuery) but neither import an
/// ErrorBoundary nor use withErrorBoundary — the most common missing safety net.
/// </remarks>
public sealed class UseErrorBoundariesRule : IRule
{
    // Async data sources in the component
    private static readonly Regex AsyncDataSource = new(
        @"\b(?:useQuery|useSWR|useFetch|useInfiniteQuery|fetch\s*\(|axios\s*[.(])\b",
        RegexOptions.Compiled);

    // Signs that error boundary is already handled
    private static readonly Regex ErrorBoundaryPresent = new(
        @"\b(?:ErrorBoundary|withErrorBoundary|componentDidCatch|getDerivedStateFromError|react-error-boundary)\b",
        RegexOptions.Compiled);

    public string Id => "MFE1043";
    public string Name => "Use error boundaries for critical UI areas";
    public string Description => "Page/route components that fetch async data should be wrapped in an ErrorBoundary to prevent full-tree crashes from unhandled render errors.";
    public string Type => "BUG";
    public string Severity => "MAJOR";
    public IReadOnlySet<string> FileExtensions => FrontendRuleHelpers.ScriptExtensions;

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (FrontendRuleHelpers.IsTestLikeFile(filePath))
            yield break;

        // Only flag page/route-level components — highest risk of missing error boundaries
        var normalized = filePath.Replace('\\', '/');
        var isPageLevel = normalized.Contains("/pages/", StringComparison.OrdinalIgnoreCase)
            || normalized.Contains("/routes/", StringComparison.OrdinalIgnoreCase)
            || normalized.Contains("/screens/", StringComparison.OrdinalIgnoreCase)
            || normalized.Contains("/views/", StringComparison.OrdinalIgnoreCase);

        if (!isPageLevel) yield break;
        if (!filePath.EndsWith(".tsx", StringComparison.OrdinalIgnoreCase)) yield break;

        // Only flag if async data is present
        if (!AsyncDataSource.IsMatch(sourceCode)) yield break;

        // If ErrorBoundary is already referenced, skip
        if (ErrorBoundaryPresent.IsMatch(sourceCode)) yield break;

        var m = AsyncDataSource.Match(sourceCode);
        yield return FrontendRuleHelpers.ResultAt(
            Id,
            "Page-level component fetches async data but has no ErrorBoundary — wrap with <ErrorBoundary> or withErrorBoundary() (e.g. react-error-boundary) to prevent full-page crashes.",
            filePath,
            sourceCode,
            m.Index,
            m.Index + m.Length);
    }
}
