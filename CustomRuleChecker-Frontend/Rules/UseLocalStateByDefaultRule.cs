namespace CustomRuleChecker_Frontend.Rules;

/// <summary>MFE1025 — Start with local component state unless shared access or lifecycle requirements justify broader scope.</summary>
public sealed class UseLocalStateByDefaultRule : IRule
{
    public string Id => "MFE1025";
    public string Name => "Use local state by default";
    public string Description => "Start with local component state unless shared access or lifecycle requirements justify broader scope.";
    public string Type => "ARCH";
    public string Severity => "MINOR";
    public IReadOnlySet<string> FileExtensions => FrontendRuleHelpers.ScriptExtensions;

    // NOT POSSIBLE via static text analysis.
    // Reason: judging whether global state is "justified" for a given useState or useSelector call
    // requires understanding how many components consume the same data — cross-file data-flow analysis.
    // The inverse check (detecting global state used where local state would suffice) would require
    // knowing the full component tree. Enforce via architecture review and prefer-local-state conventions.
    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        yield break;
    }
}
