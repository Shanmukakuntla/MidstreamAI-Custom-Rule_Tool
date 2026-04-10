using System.Text.RegularExpressions;

namespace CustomRuleChecker_Frontend.Rules;

/// <summary>MFE1061 — Side effects must clean up on unmount or dependency change.</summary>
public sealed class SubscriptionsTimersCleanupRule : IRule
{
    private static readonly Regex AddEventListener = new(
        @"\baddEventListener\s*\(",
        RegexOptions.Compiled);

    private static readonly Regex SetInterval = new(
        @"\bsetInterval\s*\(",
        RegexOptions.Compiled);

    private static readonly Regex SetTimeout = new(
        @"\bsetTimeout\s*\(",
        RegexOptions.Compiled);

    public string Id => "MFE1061";
    public string Name => "Subscriptions, timers, and listeners must be cleaned up";
    public string Description => "Side effects must clean up on unmount or dependency change.";
    public string Type => "BUG";
    public string Severity => "MAJOR";
    public IReadOnlySet<string> FileExtensions => FrontendRuleHelpers.ScriptExtensions;

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (FrontendRuleHelpers.IsTestLikeFile(filePath))
            yield break;

        var hasAddEvent = AddEventListener.IsMatch(sourceCode);
        var hasSetInterval = SetInterval.IsMatch(sourceCode);
        var hasSetTimeout = SetTimeout.IsMatch(sourceCode);
        var hasCleanup = sourceCode.Contains("removeEventListener") ||
                         sourceCode.Contains("clearInterval") ||
                         sourceCode.Contains("clearTimeout");

        if ((hasAddEvent || hasSetInterval || hasSetTimeout) && !hasCleanup)
        {
            yield return FrontendRuleHelpers.ResultAt(
                Id,
                "Subscriptions, timers, or listeners detected without cleanup - ensure proper cleanup in useEffect return.",
                filePath,
                sourceCode,
                0,
                Math.Min(sourceCode.Length, 50));
        }
    }
}
