using System.Text.RegularExpressions;

namespace CustomRuleChecker_Frontend.Rules;

/// <summary>MFE1066 — Raw HTML injection creates XSS risk unless sanitization is enforced and trusted.</summary>
public sealed class AvoidDangerouslySetInnerHtmlRule : IRule
{
    private static readonly Regex DangerouslySetInnerHtml = new(
        @"\bdangerouslySetInnerHTML\b",
        RegexOptions.Compiled);

    public string Id => "MFE1066";
    public string Name => "Avoid dangerouslySetInnerHTML unless sanitization is guaranteed";
    public string Description => "Raw HTML injection creates XSS risk unless sanitization is enforced and trusted.";
    public string Type => "VULNERABILITY";
    public string Severity => "CRITICAL";
    public IReadOnlySet<string> FileExtensions => FrontendRuleHelpers.ScriptExtensions;

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (FrontendRuleHelpers.IsTestLikeFile(filePath))
            yield break;

        // Skip if DOMPurify or similar is used
        if (sourceCode.Contains("DOMPurify") || sourceCode.Contains("sanitize-html"))
            yield break;

        foreach (Match m in DangerouslySetInnerHtml.Matches(sourceCode))
        {
            yield return FrontendRuleHelpers.ResultAt(
                Id,
                "dangerouslySetInnerHTML without sanitization detected - use DOMPurify or similar library.",
                filePath,
                sourceCode,
                m.Index,
                m.Index + m.Length);
        }
    }
}
