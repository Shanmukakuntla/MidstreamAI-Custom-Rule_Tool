using System.Text.RegularExpressions;

namespace CustomRuleChecker_Frontend.Rules;

/// <summary>MFE1065 — Treat all HTML content as untrusted and sanitize it before rendering.</summary>
public sealed class SanitizeExternalHtmlRule : IRule
{
    private static readonly Regex DangerousInnerHtml = new(
        @"dangerouslySetInnerHTML\s*=\s*\{\s*\{[^}]+\}\s*\}",
        RegexOptions.Compiled);

    public string Id => "MFE1065";
    public string Name => "Sanitize external or user-generated HTML before rendering";
    public string Description => "Treat all HTML content as untrusted and sanitize it before rendering.";
    public string Type => "VULNERABILITY";
    public string Severity => "CRITICAL";
    public IReadOnlySet<string> FileExtensions => FrontendRuleHelpers.ScriptExtensions;

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (FrontendRuleHelpers.IsTestLikeFile(filePath))
            yield break;

        foreach (Match m in DangerousInnerHtml.Matches(sourceCode))
        {
            yield return FrontendRuleHelpers.ResultAt(
                Id,
                "dangerouslySetInnerHTML detected - ensure content is sanitized before rendering.",
                filePath,
                sourceCode,
                m.Index,
                m.Index + m.Length);
        }
    }
}
