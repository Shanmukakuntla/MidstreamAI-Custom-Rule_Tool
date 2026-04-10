using System.Text.RegularExpressions;

namespace CustomRuleChecker_Frontend.Rules;

/// <summary>MFE1034 — API calls must have typed request payloads and response shapes; .json() without a generic is a red flag.</summary>
/// <remarks>
/// Full enforcement (detecting every untyped API payload) requires TypeScript compiler analysis.
/// This rule catches the most common gap: response.json() called without a generic type parameter,
/// and axios calls without a typed response generic.
/// NOT POSSIBLE via static text alone: detecting all missing payload type annotations — use tsc --strict + zod/io-ts.
/// </remarks>
public sealed class ApiRequestsResponsesTypedRule : IRule
{
    // .json() without generic type: response.json() — not response.json<MyType>()
    private static readonly Regex UntypedJsonCall = new(
        @"\.json\s*\(\s*\)(?!\s*as\b)",
        RegexOptions.Compiled);

    // axios.get/post/... without generic: axios.get('url') not axios.get<MyType>('url')
    private static readonly Regex UntypedAxiosCall = new(
        @"\baxios\s*\.\s*(?:get|post|put|patch|delete|head|options)\s*\(\s*(?!.*<)",
        RegexOptions.Compiled);

    public string Id => "MFE1034";
    public string Name => "API requests and responses must be typed";
    public string Description => "Use TypeScript generics on .json<T>() and axios.get<T>() to ensure API responses are typed at the call site, not cast to any downstream.";
    public string Type => "CODE_SMELL";
    public string Severity => "MAJOR";
    public IReadOnlySet<string> FileExtensions => FrontendRuleHelpers.ScriptExtensions;

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (FrontendRuleHelpers.IsTestLikeFile(filePath))
            yield break;

        if (!filePath.EndsWith(".ts", StringComparison.OrdinalIgnoreCase)
            && !filePath.EndsWith(".tsx", StringComparison.OrdinalIgnoreCase))
            yield break;

        foreach (Match m in UntypedJsonCall.Matches(sourceCode))
        {
            yield return FrontendRuleHelpers.ResultAt(
                Id,
                "response.json() has no generic type — use response.json<MyResponseType>() or cast with a validated schema to avoid implicit any.",
                filePath,
                sourceCode,
                m.Index,
                m.Index + m.Length);
        }

        foreach (Match m in UntypedAxiosCall.Matches(sourceCode))
        {
            yield return FrontendRuleHelpers.ResultAt(
                Id,
                "axios call has no generic response type — use axios.get<MyResponseType>(...) so the response is typed end-to-end.",
                filePath,
                sourceCode,
                m.Index,
                m.Index + m.Length);
        }
    }
}
