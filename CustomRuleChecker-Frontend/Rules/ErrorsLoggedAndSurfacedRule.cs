using System.Text.RegularExpressions;

namespace CustomRuleChecker_Frontend.Rules;

/// <summary>MFE1042 — catch blocks must log the error and/or surface feedback; silent catches hide failures.</summary>
public sealed class ErrorsLoggedAndSurfacedRule : IRule
{
    private static readonly Regex CatchBlock = new(
        @"\bcatch\s*\([^)]*\)\s*\{",
        RegexOptions.Compiled);

    // Patterns that indicate the error is being handled (logged or surfaced to user)
    private static readonly string[] HandledIndicators =
    [
        "console.error", "console.warn", "logger.", "log.error", "log.warn",
        "logError", "LogError", "Sentry.", "captureException", "reportError",
        "toast.", "notify(", "showError", "setError", "setErrorMessage",
        "dispatch(", "throw ", "reject(", "onError("
    ];

    public string Id => "MFE1042";
    public string Name => "Errors must be logged and surfaced appropriately";
    public string Description => "catch blocks must log the error (console.error, Sentry, logger) and/or surface user feedback (toast, setError) — silent empty catches hide failures.";
    public string Type => "BUG";
    public string Severity => "MAJOR";
    public IReadOnlySet<string> FileExtensions => FrontendRuleHelpers.ScriptAndMarkupExtensions;

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (FrontendRuleHelpers.IsTestLikeFile(filePath))
            yield break;

        foreach (Match m in CatchBlock.Matches(sourceCode))
        {
            var body = FrontendRuleHelpers.TryGetCatchBlockBody(sourceCode, m.Index);
            if (body == null) continue;

            var isHandled = HandledIndicators.Any(indicator =>
                body.Contains(indicator, StringComparison.OrdinalIgnoreCase));

            if (!isHandled)
            {
                yield return FrontendRuleHelpers.ResultAt(
                    Id,
                    "catch block does not log the error or surface user feedback — add console.error/logger/Sentry, or show a toast/setError so failures are visible.",
                    filePath,
                    sourceCode,
                    m.Index,
                    m.Index + m.Length);
            }
        }
    }
}
