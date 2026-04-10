namespace CustomRuleChecker_Frontend.Rules;

/// <summary>MFE1008 — Each component should focus on one concern and avoid mixing unrelated responsibilities.</summary>
public sealed class ComponentSingleResponsibilityRule : IRule
{
    public string Id => "MFE1008";
    public string Name => "Component must have a single responsibility";
    public string Description => "Each component should focus on one concern and avoid mixing unrelated responsibilities.";
    public string Type => "CODE_SMELL";
    public string Severity => "MAJOR";
    public IReadOnlySet<string> FileExtensions => FrontendRuleHelpers.ScriptExtensions;

    // NOT POSSIBLE via static text analysis.
    // Reason: "single responsibility" is a semantic concept — there is no textual pattern that
    // reliably distinguishes a focused component from one mixing unrelated concerns. Related
    // heuristics (large component size, many props) are covered by MFE1009 (LargeComponentDecompositionRule)
    // and MFE1011 (ReusableComponentSmallApiRule). Enforce the concept via code review.
    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        yield break;
    }
}
