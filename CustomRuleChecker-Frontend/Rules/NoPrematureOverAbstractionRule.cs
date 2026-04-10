namespace CustomRuleChecker_Frontend.Rules;

/// <summary>MFE1077 — Avoid generic abstractions before there is proven repeated need.</summary>
public sealed class NoPrematureOverAbstractionRule : IRule
{
    public string Id => "MFE1077";
    public string Name => "Do not over-abstract prematurely";
    public string Description => "Avoid generic abstractions before there is proven repeated need.";
    public string Type => "CODE_SMELL";
    public string Severity => "MINOR";
    public IReadOnlySet<string> FileExtensions => FrontendRuleHelpers.ScriptExtensions;

    // NOT POSSIBLE via static text analysis.
    // Reason: "premature over-abstraction" is a semantic judgment about whether an abstraction
    // has been created before there is proven repeated need. This requires knowing the history of
    // the codebase and how many callers actually use the abstraction — not inferable from source text.
    // The opposite concern (insufficient abstraction / repetition) is covered by MFE1074 and MFE1075.
    // Enforce via: design review, "rule of three" convention (abstract after 3+ real uses).
    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        yield break;
    }
}
