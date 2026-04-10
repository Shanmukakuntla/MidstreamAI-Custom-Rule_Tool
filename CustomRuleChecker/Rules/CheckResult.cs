namespace CustomRuleChecker.Rules;

/// <summary>Represents a single rule violation found in a source file.</summary>
public record CheckResult(
    string RuleId,
    string Message,
    string FilePath,
    int StartLine,
    int EndLine,
    int StartColumn,
    int EndColumn);
