namespace CustomRuleChecker_Frontend.Rules;

/// <summary>MFE1079 — Test multi-component behavior and realistic data flow across feature boundaries.</summary>
public sealed class WriteIntegrationTestsFeatureFlowsRule : IRule
{
    public string Id => "MFE1079";
    public string Name => "Write integration tests for feature flows";
    public string Description => "Test multi-component behavior and realistic data flow across feature boundaries.";
    public string Type => "TESTING";
    public string Severity => "MAJOR";
    public IReadOnlySet<string> FileExtensions => FrontendRuleHelpers.ScriptExtensions;

    // NOT POSSIBLE via single-file static analysis.
    // Reason: detecting whether integration tests for a feature flow exist requires:
    // (a) knowing what constitutes a "feature flow" across multiple components, and
    // (b) identifying test files that exercise those multi-component flows.
    // This requires test runner output, test suite analysis, or project-wide file scanning.
    // Per-file test existence is checked by MFE1078. Enforce integration test coverage via
    // jest/vitest coverage reports, Playwright/Cypress test suites, and PR review.
    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        yield break;
    }
}
