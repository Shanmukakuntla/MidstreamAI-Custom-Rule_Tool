namespace CustomRuleChecker_Frontend.Rules;

/// <summary>MFE1075 — Duplicated implementations often indicate missing abstractions or poor ownership boundaries.</summary>
public sealed class AvoidCopyPasteImplementationsRule : IRule
{
    public string Id => "MFE1075";
    public string Name => "Avoid copy-paste implementations across features";
    public string Description => "Duplicated implementations often indicate missing abstractions or poor ownership boundaries.";
    public string Type => "CODE_SMELL";
    public string Severity => "MAJOR";
    public IReadOnlySet<string> FileExtensions => FrontendRuleHelpers.ScriptExtensions;

    // NOT POSSIBLE via single-file static analysis.
    // Reason: detecting copy-paste across features requires semantic similarity analysis between
    // multiple files — comparing ASTs, token sequences, or textual blocks across the entire project.
    // Enforce via: SonarQube (duplication threshold), jscpd CLI tool in CI, or ESLint plugins.
    // Within-file string literal repetition is covered by MFE1076 (CentralizeReusedLiteralsRule).
    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        yield break;
    }
}
