namespace CustomRuleChecker_Frontend.Rules;

/// <summary>MFE1001 — Organize code by feature or domain rather than by file type.</summary>
public sealed class OrganizeByFeatureDomainRule : IRule
{
    public string Id => "MFE1001";
    public string Name => "Organize by feature/domain";
    public string Description => "Organize code by feature or domain rather than by file type.";
    public string Type => "ARCH";
    public string Severity => "MAJOR";
    public IReadOnlySet<string> FileExtensions => FrontendRuleHelpers.ScriptExtensions;

    // NOT POSSIBLE via single-file static analysis.
    // Reason: determining whether code is organized "by feature/domain" vs. "by file type" requires
    // scanning and reasoning over the entire project folder tree and the team's architectural intent.
    // Enforce via: code review, Architecture Decision Records (ADRs), Nx module boundary rules,
    // or ESLint import/no-restricted-imports scoped to feature modules.
    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        yield break;
    }
}
