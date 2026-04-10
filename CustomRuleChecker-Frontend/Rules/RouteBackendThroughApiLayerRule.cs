namespace CustomRuleChecker_Frontend.Rules;

/// <summary>MFE1032 — All backend communication should be centralized through API modules, query layers, or feature hooks.</summary>
public sealed class RouteBackendThroughApiLayerRule : IRule
{
    public string Id => "MFE1032";
    public string Name => "Route backend communication through dedicated API modules or hooks";
    public string Description => "All backend communication should be centralized through API modules, query layers, or feature hooks.";
    public string Type => "ARCH";
    public string Severity => "MAJOR";
    public IReadOnlySet<string> FileExtensions => FrontendRuleHelpers.ScriptExtensions;

    // PARTIALLY COVERED by MFE1031 (NoDirectApiInPresentationalRule), which detects
    // fetch/axios calls in files under /components/.
    // NOT POSSIBLE (full): enforcing that ALL backend calls go through a dedicated API layer
    // requires knowing which files are "outside the API layer" across the whole project.
    // Enforce via: ESLint no-restricted-imports, Nx module boundaries, or code review.
    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        yield break;
    }
}
