using System.Text.RegularExpressions;

namespace CustomRuleChecker_Frontend.Rules;

/// <summary>MFE1059 — Non-hook components with many useState+useEffect calls should extract logic into a custom hook.</summary>
/// <remarks>
/// Detecting cross-file duplication of stateful logic requires project-wide analysis and is NOT POSSIBLE
/// from single-file static analysis. This rule catches the within-file structural signal: a component
/// function (not a custom hook) that accumulates ≥ 3 useState + ≥ 2 useEffect calls — a strong
/// indicator that the logic should be extracted into a dedicated custom hook.
/// </remarks>
public sealed class ExtractReusableLogicToCustomHooksRule : IRule
{
    private const int StateThreshold = 3;
    private const int EffectThreshold = 2;

    // Component function declaration (PascalCase = component, not a hook)
    private static readonly Regex ComponentFunction = new(
        @"(?:^|\n)\s*(?:export\s+)?(?:default\s+)?(?:function|const)\s+([A-Z][A-Za-z0-9_]*)\s*",
        RegexOptions.Compiled | RegexOptions.Multiline);

    private static readonly Regex UseStateCall = new(
        @"\buseState\s*[<(]",
        RegexOptions.Compiled);

    private static readonly Regex UseEffectCall = new(
        @"\buseEffect\s*\(",
        RegexOptions.Compiled);

    public string Id => "MFE1059";
    public string Name => "Extract reusable stateful logic into custom hooks";
    public string Description => $"Components with ≥ {StateThreshold} useState and ≥ {EffectThreshold} useEffect calls likely contain reusable stateful logic — extract into a custom hook (useXxx) for clarity and reuse.";
    public string Type => "CODE_SMELL";
    public string Severity => "MINOR";
    public IReadOnlySet<string> FileExtensions => FrontendRuleHelpers.ScriptExtensions;

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (FrontendRuleHelpers.IsTestLikeFile(filePath))
            yield break;

        // Only applicable in .tsx/.jsx (component files)
        if (!filePath.EndsWith(".tsx", StringComparison.OrdinalIgnoreCase)
            && !filePath.EndsWith(".jsx", StringComparison.OrdinalIgnoreCase))
            yield break;

        foreach (Match m in ComponentFunction.Matches(sourceCode))
        {
            var name = m.Groups[1].Value;

            // Find the component body
            var openBrace = sourceCode.IndexOf('{', m.Index + m.Length - 1);
            if (openBrace < 0) continue;

            if (!TryGetBody(sourceCode, openBrace, out var body))
                continue;

            var stateCount = UseStateCall.Matches(body).Count;
            var effectCount = UseEffectCall.Matches(body).Count;

            if (stateCount >= StateThreshold && effectCount >= EffectThreshold)
            {
                yield return FrontendRuleHelpers.ResultAt(
                    Id,
                    $"Component '{name}' has {stateCount} useState and {effectCount} useEffect calls — extract the stateful logic into a custom hook (use{name}State or similar) to improve readability and enable reuse.",
                    filePath,
                    sourceCode,
                    m.Groups[1].Index,
                    m.Groups[1].Index + name.Length);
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
