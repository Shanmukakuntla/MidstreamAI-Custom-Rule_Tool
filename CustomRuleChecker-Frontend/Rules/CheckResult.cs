namespace CustomRuleChecker_Frontend.Rules;

/// <summary>Represents a single rule violation found in a source file.</summary>
public sealed record CheckResult(
    string RuleId,
    string Message,
    string FilePath,
    int StartLine,
    int EndLine,
    int StartColumn,
    int EndColumn);
