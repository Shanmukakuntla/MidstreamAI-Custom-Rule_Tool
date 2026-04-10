namespace CustomRuleChecker_Frontend.Rules;

/// <summary>MFE1080 — Use Playwright, Cypress, or equivalent for important end-to-end user flows.</summary>
public sealed class CoverCriticalUserJourneysE2eRule : IRule
{
    public string Id => "MFE1080";
    public string Name => "Cover critical user journeys with E2E tests";
    public string Description => "Use Playwright, Cypress, or equivalent for important end-to-end user flows.";
    public string Type => "TESTING";
    public string Severity => "MAJOR";
    public IReadOnlySet<string> FileExtensions => FrontendRuleHelpers.ScriptExtensions;

    // NOT POSSIBLE via static text analysis.
    // Reason: what constitutes a "critical user journey" is product/business knowledge, not
    // inferable from source code. Verifying E2E coverage requires inspecting Playwright/Cypress
    // test files against a list of journeys defined by the product team.
    // Enforce via: E2E test suite audit, coverage reports from Playwright/Cypress, and
    // product-defined test scenarios reviewed in sprint/release ceremonies.
    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        yield break;
    }
}
