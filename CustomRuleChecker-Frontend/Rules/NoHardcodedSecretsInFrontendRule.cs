using System.Text.RegularExpressions;

namespace CustomRuleChecker_Frontend.Rules;

/// <summary>MFE1062 — Secrets must never be embedded in client-side code.</summary>
public sealed class NoHardcodedSecretsInFrontendRule : IRule
{
    private static readonly Regex SecretPattern = new(
        @"\b(?:api[_-]?key|api[_-]?secret|client[_-]?secret|secret[_-]?key|private[_-]?key|access[_-]?token|refresh[_-]?token|auth[_-]?token)\s*[:=]\s*['""][^'""]{8,}['""]",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public string Id => "MFE1062";
    public string Name => "Do not hardcode secrets, tokens, or credentials in frontend source";
    public string Description => "Secrets must never be embedded in client-side code.";
    public string Type => "VULNERABILITY";
    public string Severity => "BLOCKER";
    public IReadOnlySet<string> FileExtensions => FrontendRuleHelpers.ScriptExtensions;

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (FrontendRuleHelpers.IsTestLikeFile(filePath))
            yield break;

        foreach (Match m in SecretPattern.Matches(sourceCode))
        {
            yield return FrontendRuleHelpers.ResultAt(
                Id,
                "Hardcoded secret detected - use environment variables and build-time injection instead.",
                filePath,
                sourceCode,
                m.Index,
                m.Index + m.Length);
        }
    }
}
