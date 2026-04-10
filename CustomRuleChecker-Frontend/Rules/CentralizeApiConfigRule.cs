namespace CustomRuleChecker_Frontend.Rules;

/// <summary>MFE1030 — Define API clients and configuration in dedicated modules instead of duplicating request setup across the app.</summary>
public sealed class CentralizeApiConfigRule : IRule
{
    public string Id => "MFE1030";
    public string Name => "Centralize API configuration";
    public string Description => "Define API clients and configuration in dedicated modules instead of duplicating request setup across the app.";
    public string Type => "ARCH";
    public string Severity => "MAJOR";
    public IReadOnlySet<string> FileExtensions => FrontendRuleHelpers.ScriptExtensions;

    // NOT POSSIBLE via single-file static analysis.
    // Reason: detecting whether API configuration (baseURL, interceptors, auth headers) is
    // scattered vs. centralized requires comparing all files that create axios instances or
    // configure fetch — project-wide cross-file analysis. Related: MFE1031 detects direct API
    // calls inside component folders. Enforce via project-wide analysis or ESLint import rules
    // restricting axios.create() to a dedicated api/ module.
    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        yield break;
    }
}
