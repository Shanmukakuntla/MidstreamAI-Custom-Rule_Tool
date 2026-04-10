using System.Text.RegularExpressions;

namespace CustomRuleChecker_Frontend.Rules;

/// <summary>MFE1058 — Hooks must be called unconditionally and only from valid React function or custom hook contexts.</summary>
public sealed class FollowRulesOfHooksRule : IRule
{
    private static readonly Regex ConditionalHook = new(
        @"(?:if\s*\([^)]*\)|\?.*:)\s*\{?\s*\buse[A-Z]\w+\b",
        RegexOptions.Compiled);

    private static readonly Regex HookInLoop = new(
        @"(?:for\s*\(|while\s*\(|\.map\s*\(|\.forEach\s*\()[^)]*\)\s*\{?[^}]*\buse[A-Z]\w+\b",
        RegexOptions.Compiled);

    public string Id => "MFE1058";
    public string Name => "Follow the Rules of Hooks";
    public string Description => "Hooks must be called unconditionally and only from valid React function or custom hook contexts.";
    public string Type => "BUG";
    public string Severity => "CRITICAL";
    public IReadOnlySet<string> FileExtensions => FrontendRuleHelpers.ScriptExtensions;

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (FrontendRuleHelpers.IsTestLikeFile(filePath))
            yield break;

        foreach (Match m in ConditionalHook.Matches(sourceCode))
        {
            yield return FrontendRuleHelpers.ResultAt(
                Id,
                "Hook called conditionally - hooks must be called unconditionally at the top level.",
                filePath,
                sourceCode,
                m.Index,
                m.Index + m.Length);
        }

        foreach (Match m in HookInLoop.Matches(sourceCode))
        {
            yield return FrontendRuleHelpers.ResultAt(
                Id,
                "Hook called inside loop/map - hooks must be called unconditionally at the top level.",
                filePath,
                sourceCode,
                m.Index,
                m.Index + m.Length);
        }
    }
}
