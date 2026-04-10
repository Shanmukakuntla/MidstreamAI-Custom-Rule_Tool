using System.Text.RegularExpressions;

namespace CustomRuleChecker_Frontend.Rules;

/// <summary>MFE1038 — useEffect bodies that call fetch/axios without an AbortController or cleanup return are leak candidates.</summary>
public sealed class AsyncWorkCancellationCleanupRule : IRule
{
    // Detect useEffect(() => { ... }) — captures the arrow body start
    private static readonly Regex UseEffectStart = new(
        @"\buseEffect\s*\(\s*(?:async\s*)?\(\s*\)\s*=>",
        RegexOptions.Compiled);

    // Indicators that cancellation/cleanup is present inside the effect
    private static readonly string[] CleanupIndicators =
    [
        "AbortController", "abortController", "abort()", ".signal",
        "clearTimeout", "clearInterval", "removeEventListener",
        "return () =>", "return function", "return () =>"
    ];

    // Indicators that a network call is present
    private static readonly Regex NetworkCall = new(
        @"\bfetch\s*\(|\baxios\s*[.(]",
        RegexOptions.Compiled);

    public string Id => "MFE1038";
    public string Name => "Async work must support cancellation or cleanup";
    public string Description => "useEffect bodies that perform fetch/axios calls should use AbortController and return a cleanup function to prevent memory leaks and race conditions on unmount.";
    public string Type => "BUG";
    public string Severity => "MAJOR";
    public IReadOnlySet<string> FileExtensions => FrontendRuleHelpers.ScriptExtensions;

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (FrontendRuleHelpers.IsTestLikeFile(filePath))
            yield break;

        foreach (Match m in UseEffectStart.Matches(sourceCode))
        {
            // Find the opening brace of the effect body
            var openBrace = sourceCode.IndexOf('{', m.Index + m.Length - 1);
            if (openBrace < 0) continue;

            if (!TryGetBody(sourceCode, openBrace, out var body))
                continue;

            // Only flag effects that contain a network call
            if (!NetworkCall.IsMatch(body))
                continue;

            // Check if any cleanup pattern is present
            var hasCleanup = CleanupIndicators.Any(c =>
                body.Contains(c, StringComparison.Ordinal));

            if (!hasCleanup)
            {
                yield return FrontendRuleHelpers.ResultAt(
                    Id,
                    "useEffect performs a network call with no AbortController or cleanup return — use AbortController.signal and return () => controller.abort() to prevent stale updates on unmount.",
                    filePath,
                    sourceCode,
                    m.Index,
                    m.Index + m.Length);
            }
        }
    }

    private static bool TryGetBody(string source, int openBrace, out string body)
    {
        body = string.Empty;
        var depth = 0;
        for (var i = openBrace; i < source.Length; i++)
        {
            if (source[i] == '{') depth++;
            else if (source[i] == '}')
            {
                depth--;
                if (depth == 0)
                {
                    body = source.Substring(openBrace + 1, i - openBrace - 1);
                    return true;
                }
            }
        }
        return false;
    }
}
