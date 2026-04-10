using System.Text.RegularExpressions;

namespace CustomRuleChecker_Frontend.Rules;

/// <summary>MFE1063 — Configuration such as API base URLs should come from environment or build config, not inline literals.</summary>
public sealed class UseEnvironmentForConfigRule : IRule
{
    private static readonly Regex HardcodedApiUrl = new(
        @"['""]https?://[^'""]+['""]",
        RegexOptions.Compiled);

    public string Id => "MFE1063";
    public string Name => "Use environment/build configuration for API URLs and runtime config";
    public string Description => "Configuration such as API base URLs should come from environment or build config, not inline literals.";
    public string Type => "ARCH";
    public string Severity => "MAJOR";
    public IReadOnlySet<string> FileExtensions => FrontendRuleHelpers.ScriptExtensions;

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (FrontendRuleHelpers.IsTestLikeFile(filePath))
            yield break;

        foreach (Match m in HardcodedApiUrl.Matches(sourceCode))
        {
            var value = m.Value;
            // Skip localhost and env variable references
            if (value.Contains("localhost") || value.Contains("127.0.0.1") ||
                value.Contains("process.env") || value.Contains("import.meta.env"))
                continue;

            yield return FrontendRuleHelpers.ResultAt(
                Id,
                $"Hardcoded URL detected: {value} - use environment variables for configuration.",
                filePath,
                sourceCode,
                m.Index,
                m.Index + m.Length);
        }
    }
}
