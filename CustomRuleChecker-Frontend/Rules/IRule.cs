namespace CustomRuleChecker_Frontend.Rules;

/// <summary>Contract for a single custom frontend rule (TS/JS/HTML).</summary>
public interface IRule
{
    string Id { get; }
    string Name { get; }
    string Description { get; }

    /// <summary>CODE_SMELL | BUG | VULNERABILITY | SECURITY_HOTSPOT</summary>
    string Type { get; }

    /// <summary>BLOCKER | CRITICAL | MAJOR | MINOR | INFO</summary>
    string Severity { get; }

    /// <summary>Extensions this rule considers (e.g. ".ts"), or empty = any.</summary>
    IReadOnlySet<string> FileExtensions { get; }

    IEnumerable<CheckResult> Check(string filePath, string sourceCode);
}
