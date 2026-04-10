using System.Text.RegularExpressions;

namespace CustomRuleChecker_Frontend.Rules;

/// <summary>MFE1037 — Wrap async useEffect work, listeners, and handlers in try/catch or attach .catch(...).</summary>
public sealed class AsyncEffectErrorHandlingRule : IRule
{
    private static readonly Regex AsyncUseEffect = new(
        @"useEffect\s*\(\s*async",
        RegexOptions.Compiled);

    public string Id => "MFE1037";
    public string Name => "Async effect or listener must handle errors";
    public string Description => "Wrap async useEffect work, listeners, and handlers in try/catch or attach .catch(...).";
    public string Type => "BUG";
    public string Severity => "MAJOR";
    public IReadOnlySet<string> FileExtensions => FrontendRuleHelpers.ScriptExtensions;

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (FrontendRuleHelpers.IsTestLikeFile(filePath))
            yield break;

        foreach (Match m in AsyncUseEffect.Matches(sourceCode))
        {
            yield return FrontendRuleHelpers.ResultAt(
                Id,
                "Async useEffect detected - ensure errors are handled with try/catch or .catch().",
                filePath,
                sourceCode,
                m.Index,
                m.Index + m.Length);
        }
    }
}
