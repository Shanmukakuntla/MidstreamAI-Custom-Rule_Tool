using System.Text.RegularExpressions;

namespace CustomRuleChecker_Frontend.Rules;

/// <summary>MFE1014 — Prefer precise types, generics, unknown, or unions instead of any.</summary>
public sealed class AvoidExplicitAnyRule : IRule
{
    private static readonly Regex AnyPattern = new(
        @"\b\s*:\s*any\b|\bas\s+any\b",
        RegexOptions.Compiled);

    public string Id => "MFE1014";
    public string Name => "Avoid explicit any";
    public string Description => "Prefer precise types, generics, unknown, or unions instead of any.";
    public string Type => "CODE_SMELL";
    public string Severity => "MAJOR";
    public IReadOnlySet<string> FileExtensions => FrontendRuleHelpers.ScriptExtensions;

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (FrontendRuleHelpers.IsTestLikeFile(filePath))
            yield break;

        foreach (Match m in AnyPattern.Matches(sourceCode))
        {
            yield return FrontendRuleHelpers.ResultAt(
                Id,
                "Avoid using 'any' - use specific types, generics, or 'unknown' instead.",
                filePath,
                sourceCode,
                m.Index,
                m.Index + m.Length);
        }
    }
}
