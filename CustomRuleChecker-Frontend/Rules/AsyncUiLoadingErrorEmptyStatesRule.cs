using System.Text.RegularExpressions;

namespace CustomRuleChecker_Frontend.Rules;

/// <summary>MFE1035 — Components that fetch data must handle loading, error, and empty states.</summary>
/// <remarks>
/// Visual completeness (correct spinners, error copy, etc.) requires UI review and is NOT POSSIBLE
/// via static analysis. This rule detects the code-level gap: a component that calls fetch/axios
/// or uses useQuery but does not branch on loading OR error in its render path.
/// </remarks>
public sealed class AsyncUiLoadingErrorEmptyStatesRule : IRule
{
    private static readonly Regex AsyncDataSource = new(
        @"\b(?:useQuery|useSWR|useFetch|useInfiniteQuery|fetch\s*\(|axios\s*[.(])\b",
        RegexOptions.Compiled);

    // Checks for any loading-related conditional rendering
    private static readonly Regex LoadingBranch = new(
        @"\b(?:isLoading|isPending|isFetching|loading)\b",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private static readonly Regex ErrorBranch = new(
        @"\b(?:isError|error|hasError)\b",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public string Id => "MFE1035";
    public string Name => "Async UI must show loading, error, and empty states";
    public string Description => "Components that fetch async data must render loading, error, and empty state feedback — never silently show nothing or stale UI.";
    public string Type => "BUG";
    public string Severity => "MAJOR";
    public IReadOnlySet<string> FileExtensions => FrontendRuleHelpers.ScriptExtensions;

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (FrontendRuleHelpers.IsTestLikeFile(filePath))
            yield break;

        // Only check component files (.tsx)
        if (!filePath.EndsWith(".tsx", StringComparison.OrdinalIgnoreCase))
            yield break;

        if (!AsyncDataSource.IsMatch(sourceCode))
            yield break;

        var hasLoadingBranch = LoadingBranch.IsMatch(sourceCode);
        var hasErrorBranch = ErrorBranch.IsMatch(sourceCode);

        if (!hasLoadingBranch && !hasErrorBranch)
        {
            var m = AsyncDataSource.Match(sourceCode);
            yield return FrontendRuleHelpers.ResultAt(
                Id,
                "Component fetches data but has no loading or error state handling — add loading/error branches to avoid blank or broken UI.",
                filePath,
                sourceCode,
                m.Index,
                m.Index + m.Length);
        }
        else if (!hasLoadingBranch)
        {
            var m = AsyncDataSource.Match(sourceCode);
            yield return FrontendRuleHelpers.ResultAt(
                Id,
                "Component fetches data but has no loading state handling — add a loading indicator to avoid layout shift or blank UI.",
                filePath,
                sourceCode,
                m.Index,
                m.Index + m.Length);
        }
        else if (!hasErrorBranch)
        {
            var m = AsyncDataSource.Match(sourceCode);
            yield return FrontendRuleHelpers.ResultAt(
                Id,
                "Component fetches data but has no error state handling — show a user-friendly error message instead of silently failing.",
                filePath,
                sourceCode,
                m.Index,
                m.Index + m.Length);
        }
    }
}
