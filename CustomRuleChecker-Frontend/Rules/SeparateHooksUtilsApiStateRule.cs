namespace CustomRuleChecker_Frontend.Rules;

/// <summary>MFE1004 — Keep hooks, utilities, API clients, and global state in clearly separated modules.</summary>
public sealed class SeparateHooksUtilsApiStateRule : IRule
{
    public string Id => "MFE1004";
    public string Name => "Separate hooks, utils, API, and state modules";
    public string Description => "Keep hooks, utilities, API clients, and global state in clearly separated modules.";
    public string Type => "ARCH";
    public string Severity => "MAJOR";
    public IReadOnlySet<string> FileExtensions => FrontendRuleHelpers.ScriptExtensions;

    // NOT POSSIBLE via single-file static analysis.
    // Reason: enforcing that hooks/utils/api/state live in separate modules requires knowing the
    // full project folder layout. Related per-file heuristics are covered by MFE1036 (side effects
    // through hooks) and MFE1031 (no API calls in components). Use ESLint import rules or Nx to
    // enforce module-level separation across the whole project.
    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        yield break;
    }
}
