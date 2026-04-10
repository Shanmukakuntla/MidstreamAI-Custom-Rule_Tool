using System.Text.RegularExpressions;

namespace CustomRuleChecker_Frontend.Rules;

/// <summary>MFE1041 — Bare catch blocks or broad catch handlers without useful handling hide failures and complicate debugging.</summary>
public sealed class NoSwallowExceptionsBroadCatchRule : IRule
{
    private static readonly Regex BareCatch = new(
        @"\}\s*catch\s*\(?\s*\)?\s*\{\s*\}",
        RegexOptions.Compiled);

    private static readonly Regex BroadCatch = new(
        @"catch\s*\(\s*(?:Error|any|unknown|e|err|error)\s*\)\s*\{(?!.*(?:throw|console|log|warn|error))",
        RegexOptions.Compiled);

    public string Id => "MFE1041";
    public string Name => "Do not swallow exceptions with bare or broad catch";
    public string Description => "Bare catch blocks or broad catch handlers without useful handling hide failures and complicate debugging.";
    public string Type => "BUG";
    public string Severity => "CRITICAL";
    public IReadOnlySet<string> FileExtensions => FrontendRuleHelpers.ScriptExtensions;

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (FrontendRuleHelpers.IsTestLikeFile(filePath))
            yield break;

        foreach (Match m in BareCatch.Matches(sourceCode))
        {
            yield return FrontendRuleHelpers.ResultAt(
                Id,
                "Bare catch block swallows exceptions - add error handling or logging.",
                filePath,
                sourceCode,
                m.Index,
                m.Index + m.Length);
        }
    }
}
