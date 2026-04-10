using System.Text.RegularExpressions;

namespace CustomRuleChecker_Frontend.Rules;

/// <summary>MFE1031 — Network calls should go through an API layer, data hook, or query abstraction rather than reusable UI components.</summary>
public sealed class NoDirectApiInPresentationalRule : IRule
{
    private static readonly Regex ApiCallPattern = new(
        @"\b(fetch|axios)\s*\(|\buseQuery\s*\(|\buseMutation\s*\(",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public string Id => "MFE1031";
    public string Name => "Do not call APIs directly from presentational components";
    public string Description => "Network calls should go through an API layer, data hook, or query abstraction rather than reusable UI components.";
    public string Type => "CODE_SMELL";
    public string Severity => "MAJOR";
    public IReadOnlySet<string> FileExtensions => FrontendRuleHelpers.ScriptExtensions;

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (FrontendRuleHelpers.IsTestLikeFile(filePath))
            yield break;

        // Only check files in /components/ folder
        if (!filePath.Replace('\\', '/').Contains("/components/", StringComparison.OrdinalIgnoreCase))
            yield break;

        foreach (Match m in ApiCallPattern.Matches(sourceCode))
        {
            yield return FrontendRuleHelpers.ResultAt(
                Id,
                "Presentational component should not make direct API calls - use container components or hooks.",
                filePath,
                sourceCode,
                m.Index,
                m.Index + m.Length);
        }
    }
}
