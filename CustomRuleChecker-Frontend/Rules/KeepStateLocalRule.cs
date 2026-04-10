namespace CustomRuleChecker_Frontend.Rules;

/// <summary>MFE1022 — Use local state by default and only lift or globalize state when multiple consumers require it.</summary>
public sealed class KeepStateLocalRule : IRule
{
    public string Id => "MFE1022";
    public string Name => "Keep state as local as possible";
    public string Description => "Use local state by default and only lift or globalize state when multiple consumers require it.";
    public string Type => "CODE_SMELL";
    public string Severity => "MAJOR";
    public IReadOnlySet<string> FileExtensions => FrontendRuleHelpers.ScriptExtensions;

    // NOT POSSIBLE via single-file static analysis.
    // Reason: determining whether state "should be local" requires understanding the full component
    // tree and which consumers need the same data — multi-file data-flow analysis.
    // Complementary detections: MFE1025 (use local state by default), MFE1026 (Context justification),
    // MFE1028 (global state selectors). Enforce via code review and state management architecture decisions.
    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        yield break;
    }
}
