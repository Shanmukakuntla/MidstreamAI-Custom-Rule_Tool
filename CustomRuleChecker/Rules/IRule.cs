namespace CustomRuleChecker.Rules;

/// <summary>Contract for a single custom code rule.</summary>
public interface IRule
{
    string Id { get; }
    string Name { get; }
    string Description { get; }

    /// <summary>CODE_SMELL | BUG | VULNERABILITY | SECURITY_HOTSPOT</summary>
    string Type { get; }

    /// <summary>BLOCKER | CRITICAL | MAJOR | MINOR | INFO</summary>
    string Severity { get; }

    IEnumerable<CheckResult> Check(string filePath, string sourceCode);
}
