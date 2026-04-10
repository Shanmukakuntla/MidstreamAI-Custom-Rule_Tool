using System.Text.RegularExpressions;

namespace CustomRuleChecker_Frontend.Rules;

/// <summary>MFE1046 — Do not leave debug-oriented console statements in production frontend code.</summary>
public sealed class AvoidRawConsoleInProductionRule : IRule
{
    private static readonly Regex DebugConsolePattern = new(
        @"\bconsole\.(?:log|debug|info)\s*\(",
        RegexOptions.Compiled);

    public string Id => "MFE1046";
    public string Name => "Avoid raw console output in shipped code";
    public string Description => "Do not leave debug-oriented console statements in production frontend code.";
    public string Type => "CODE_SMELL";
    public string Severity => "MAJOR";
    public IReadOnlySet<string> FileExtensions => FrontendRuleHelpers.ScriptExtensions;

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (FrontendRuleHelpers.IsTestLikeFile(filePath))
            yield break;

        foreach (Match m in DebugConsolePattern.Matches(sourceCode))
        {
            yield return FrontendRuleHelpers.ResultAt(
                Id,
                "Remove debug console statements before shipping to production.",
                filePath,
                sourceCode,
                m.Index,
                m.Index + m.Length);
        }
    }
}
