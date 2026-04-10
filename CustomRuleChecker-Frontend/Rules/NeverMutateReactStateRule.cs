using System.Text.RegularExpressions;

namespace CustomRuleChecker_Frontend.Rules;

/// <summary>MFE1029 — Always update state immutably using state setters or controlled immutable update patterns.</summary>
public sealed class NeverMutateReactStateRule : IRule
{
    private static readonly Regex DirectMutationPattern = new(
        @"\bstate\.\w+\s*=\s*|\b\w+\[\w+\]\s*=\s*(?!.*setState|set\w+)",
        RegexOptions.Compiled);

    private static readonly Regex ArrayMutationPattern = new(
        @"\b\w+\.(?:push|pop|shift|unshift|splice)\s*\(",
        RegexOptions.Compiled);

    public string Id => "MFE1029";
    public string Name => "Never mutate React state directly";
    public string Description => "Always update state immutably using state setters or controlled immutable update patterns.";
    public string Type => "BUG";
    public string Severity => "CRITICAL";
    public IReadOnlySet<string> FileExtensions => FrontendRuleHelpers.ScriptExtensions;

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (FrontendRuleHelpers.IsTestLikeFile(filePath))
            yield break;

        foreach (Match m in ArrayMutationPattern.Matches(sourceCode))
        {
            yield return FrontendRuleHelpers.ResultAt(
                Id,
                "Direct array mutation detected - always update state immutably using state setters.",
                filePath,
                sourceCode,
                m.Index,
                m.Index + m.Length);
        }
    }
}
