using System.Text.RegularExpressions;

namespace CustomRuleChecker_Frontend.Rules;

/// <summary>MFE1081 — Tests that access internal state, private members, or React internals are brittle implementation-detail tests.</summary>
/// <remarks>
/// Semantic judgment about whether an assertion tests behavior vs. implementation is NOT POSSIBLE
/// in all cases via static analysis — use Enzyme/React Testing Library audit for thorough review.
/// This rule flags the most common structural patterns that indicate implementation-detail testing.
/// </remarks>
public sealed class BehaviorDrivenTestsOverImplementationDetailRule : IRule
{
    // Accessing .state() or .instance() (Enzyme-style implementation access)
    private static readonly Regex EnzymeInternals = new(
        @"\b(?:wrapper|component|mounted)\.(?:state\s*\(|instance\s*\(|setState\s*\()",
        RegexOptions.Compiled);

    // Directly reading component instance state in RTL
    private static readonly Regex DirectStateRead = new(
        @"\b(?:component|instance)\._?state\b",
        RegexOptions.Compiled);

    // Testing internal method calls rather than outcomes
    private static readonly Regex SpyOnPrivateMethod = new(
        @"jest\.spyOn\s*\([^,]+,\s*['""]_[a-z]",
        RegexOptions.Compiled);

    // Snapshot tests that include implementation details (very large snapshots > 50 lines indicate this)
    private static readonly Regex LargeSnapshot = new(
        @"toMatchSnapshot\s*\(\s*\)|toMatchInlineSnapshot\s*\(`[^`]{500,}`\s*\)",
        RegexOptions.Compiled);

    public string Id => "MFE1081";
    public string Name => "Prefer behavior-driven tests over implementation-detail tests";
    public string Description => "Tests should validate user-observable behavior (rendered output, interactions, emitted events) — not internal state, private methods, or component internals.";
    public string Type => "CODE_SMELL";
    public string Severity => "MAJOR";
    public IReadOnlySet<string> FileExtensions => FrontendRuleHelpers.ScriptExtensions;

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        // Only apply to test files
        if (!FrontendRuleHelpers.IsTestLikeFile(filePath)) yield break;

        foreach (Match m in EnzymeInternals.Matches(sourceCode))
        {
            yield return FrontendRuleHelpers.ResultAt(
                Id,
                "Accessing .state()/.instance() tests component internals — test observable DOM output or behavior instead.",
                filePath,
                sourceCode,
                m.Index,
                m.Index + m.Length);
        }

        foreach (Match m in DirectStateRead.Matches(sourceCode))
        {
            yield return FrontendRuleHelpers.ResultAt(
                Id,
                "Directly reading component._state is an implementation-detail test — assert on rendered output or emitted events instead.",
                filePath,
                sourceCode,
                m.Index,
                m.Index + m.Length);
        }

        foreach (Match m in SpyOnPrivateMethod.Matches(sourceCode))
        {
            yield return FrontendRuleHelpers.ResultAt(
                Id,
                "jest.spyOn on a private (_) method tests internals — test the public behavior triggered by the interaction instead.",
                filePath,
                sourceCode,
                m.Index,
                m.Index + m.Length);
        }

        foreach (Match m in LargeSnapshot.Matches(sourceCode))
        {
            yield return FrontendRuleHelpers.ResultAt(
                Id,
                "Large snapshot tests are brittle implementation-detail tests — prefer targeted assertions on specific elements or behaviors.",
                filePath,
                sourceCode,
                m.Index,
                m.Index + m.Length);
        }
    }
}
