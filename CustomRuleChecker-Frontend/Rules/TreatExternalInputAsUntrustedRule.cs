using System.Text.RegularExpressions;

namespace CustomRuleChecker_Frontend.Rules;

/// <summary>MFE1067 — URL query parameters, location state, and postMessage data must be validated before use.</summary>
/// <remarks>
/// Complete taint-flow analysis (tracking untrusted data through all code paths) is NOT POSSIBLE
/// via single-file static text analysis — use a SAST tool for full coverage.
/// This rule catches the most common unguarded patterns: direct use of location.search,
/// URLSearchParams.get(), and window.location.hash without any validation.
/// </remarks>
public sealed class TreatExternalInputAsUntrustedRule : IRule
{
    // Direct use of location.search or window.location.search without validation
    private static readonly Regex RawLocationSearch = new(
        @"\b(?:window\.)?location\.(?:search|hash|pathname)\b(?!\s*(?:&&|\|\||===|!==|\.includes|\.startsWith|\.match|\.test))",
        RegexOptions.Compiled);

    // URLSearchParams.get() result used directly (no null-check or parsing)
    private static readonly Regex UrlSearchParamsGet = new(
        @"new\s+URLSearchParams\s*\([^)]*\)\s*\.get\s*\(",
        RegexOptions.Compiled);

    // postMessage listener without origin check
    private static readonly Regex PostMessageNoOriginCheck = new(
        @"addEventListener\s*\(\s*['""]message['""][^)]*\)\s*\{(?![^}]*(?:origin|source)\s*[=!]==)",
        RegexOptions.Compiled);

    // document.referrer used directly without validation
    private static readonly Regex RawReferrer = new(
        @"\bdocument\.referrer\b(?!\s*(?:&&|\|\||===|!==|\.includes|\.startsWith|\.match|\.test))",
        RegexOptions.Compiled);

    public string Id => "MFE1067";
    public string Name => "Treat all external input as untrusted";
    public string Description => "URL query parameters, hash, location state, postMessage data, and document.referrer are external inputs — validate/parse before use to prevent injection.";
    public string Type => "VULNERABILITY";
    public string Severity => "MAJOR";
    public IReadOnlySet<string> FileExtensions => FrontendRuleHelpers.ScriptExtensions;

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (FrontendRuleHelpers.IsTestLikeFile(filePath))
            yield break;

        foreach (Match m in RawLocationSearch.Matches(sourceCode))
        {
            yield return FrontendRuleHelpers.ResultAt(
                Id,
                "location.search/hash is external input — parse with URLSearchParams and validate values before use.",
                filePath,
                sourceCode,
                m.Index,
                m.Index + m.Length);
        }

        foreach (Match m in UrlSearchParamsGet.Matches(sourceCode))
        {
            yield return FrontendRuleHelpers.ResultAt(
                Id,
                "URLSearchParams.get() returns untrusted user-supplied data — validate the value (null-check, allow-list, parse) before use.",
                filePath,
                sourceCode,
                m.Index,
                m.Index + m.Length);
        }

        foreach (Match m in PostMessageNoOriginCheck.Matches(sourceCode))
        {
            yield return FrontendRuleHelpers.ResultAt(
                Id,
                "postMessage listener does not check event.origin — validate origin before processing the message to prevent cross-origin injection.",
                filePath,
                sourceCode,
                m.Index,
                m.Index + Math.Min(m.Length, 80));
        }

        foreach (Match m in RawReferrer.Matches(sourceCode))
        {
            yield return FrontendRuleHelpers.ResultAt(
                Id,
                "document.referrer is external input — validate before using it in navigation, logging, or rendering.",
                filePath,
                sourceCode,
                m.Index,
                m.Index + m.Length);
        }
    }
}
