using System.Text.RegularExpressions;

namespace CustomRuleChecker_Frontend.Rules;

/// <summary>MFE1019 — Do not use assertions to silence the compiler when a safer type model is possible.</summary>
public sealed class AvoidUnsafeTypeAssertionsRule : IRule
{
    private static readonly Regex UnsafeAssertionPattern = new(
        @"\)\s*as\s+\w+|as\s+unknown\s+as",
        RegexOptions.Compiled);

    public string Id => "MFE1019";
    public string Name => "Avoid unsafe type assertions that bypass type safety";
    public string Description => "Do not use assertions to silence the compiler when a safer type model is possible.";
    public string Type => "CODE_SMELL";
    public string Severity => "MAJOR";
    public IReadOnlySet<string> FileExtensions => FrontendRuleHelpers.ScriptExtensions;

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (FrontendRuleHelpers.IsTestLikeFile(filePath))
            yield break;

        foreach (Match m in UnsafeAssertionPattern.Matches(sourceCode))
        {
            yield return FrontendRuleHelpers.ResultAt(
                Id,
                "Avoid unsafe type assertions - use proper type guards or fix the underlying type issue.",
                filePath,
                sourceCode,
                m.Index,
                m.Index + m.Length);
        }
    }
}
