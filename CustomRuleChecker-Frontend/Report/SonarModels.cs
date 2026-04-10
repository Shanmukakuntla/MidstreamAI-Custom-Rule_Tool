using System.Text.Json.Serialization;

namespace CustomRuleChecker_Frontend.Report;

public sealed record SonarReport(
    [property: JsonPropertyName("rules")] List<SonarRuleDefinition> Rules,
    [property: JsonPropertyName("issues")] List<SonarIssue> Issues);

public sealed record SonarRuleDefinition(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("engineId")] string EngineId,
    [property: JsonPropertyName("description")] string Description,
    [property: JsonPropertyName("cleanCodeAttribute")] string CleanCodeAttribute,
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("severity")] string Severity,
    [property: JsonPropertyName("impacts")] IReadOnlyList<SonarImpact> Impacts);

public sealed record SonarImpact(
    [property: JsonPropertyName("softwareQuality")] string SoftwareQuality,
    [property: JsonPropertyName("severity")] string Severity);

public sealed record SonarIssue(
    [property: JsonPropertyName("ruleId")] string RuleId,
    [property: JsonPropertyName("effortMinutes")] int EffortMinutes,
    [property: JsonPropertyName("primaryLocation")] SonarLocation PrimaryLocation);

public sealed record SonarLocation(
    [property: JsonPropertyName("message")] string Message,
    [property: JsonPropertyName("filePath")] string FilePath,
    [property: JsonPropertyName("textRange")] SonarTextRange TextRange);

public sealed record SonarTextRange(
    [property: JsonPropertyName("startLine")] int StartLine,
    [property: JsonPropertyName("endLine")] int EndLine,
    [property: JsonPropertyName("startColumn"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    int? StartColumn,
    [property: JsonPropertyName("endColumn"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    int? EndColumn);
