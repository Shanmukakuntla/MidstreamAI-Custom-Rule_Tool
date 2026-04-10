using System.Text.RegularExpressions;

namespace CustomRuleChecker_Frontend.Rules;

/// <summary>MFE1040 — Every promise chain must resolve, reject, or be explicitly handled.</summary>
public sealed class NoUnhandledRejectedPromisesRule : IRule
{
    private static readonly Regex UnhandledPromise = new(
        @"\b(fetch|axios)\s*\([^)]+\)(?!\s*\.(?:then|catch|finally)|\s*await)",
        RegexOptions.Compiled);

    public string Id => "MFE1040";
    public string Name => "Do not leave rejected promises unhandled";
    public string Description => "Every promise chain must resolve, reject, or be explicitly handled.";
    public string Type => "BUG";
    public string Severity => "CRITICAL";
    public IReadOnlySet<string> FileExtensions => FrontendRuleHelpers.ScriptExtensions;

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (FrontendRuleHelpers.IsTestLikeFile(filePath))
            yield break;

        foreach (Match m in UnhandledPromise.Matches(sourceCode))
        {
            yield return FrontendRuleHelpers.ResultAt(
                Id,
                "Unhandled promise detected - add .catch(), .finally(), or use try/catch with await.",
                filePath,
                sourceCode,
                m.Index,
                m.Index + m.Length);
        }
    }
}
