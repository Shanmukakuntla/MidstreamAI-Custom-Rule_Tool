namespace CustomRuleChecker_Frontend.Rules;

/// <summary>MFE1005 — Keep page-level routing code, shared UI, feature modules, and utility code clearly separated.</summary>
public sealed class SeparatePagesRoutesFeaturesUtilsRule : IRule
{
    public string Id => "MFE1005";
    public string Name => "Separate pages/routes, shared UI, features, and utilities";
    public string Description => "Keep page-level routing code, shared UI, feature modules, and utility code clearly separated.";
    public string Type => "ARCH";
    public string Severity => "MAJOR";
    public IReadOnlySet<string> FileExtensions => FrontendRuleHelpers.ScriptExtensions;

    // NOT POSSIBLE via single-file static analysis.
    // Reason: enforcing that pages/routes/features/utilities are in separate folders requires
    // project-wide folder structure analysis and knowledge of what is a "page" vs. "utility".
    // Enforce via: Nx module boundaries, folder naming conventions, or ESLint import restrictions.
    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        yield break;
    }
}
