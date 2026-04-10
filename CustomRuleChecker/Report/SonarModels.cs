using System.Text.Json.Serialization;

namespace CustomRuleChecker.Report;

/// <summary>Root document written to the sonar-external.json file.</summary>
public record SonarReport(
    [property: JsonPropertyName("rules")] List<SonarRuleDefinition> Rules,
    [property: JsonPropertyName("issues")] List<SonarIssue> Issues);

public record SonarRuleDefinition(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("engineId")] string EngineId,
    [property: JsonPropertyName("description")] string Description,
    [property: JsonPropertyName("cleanCodeAttribute")] string CleanCodeAttribute,
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("severity")] string Severity,
    /// <summary>Required for SonarQube 10.8+ MQR mode — without this, BUG-type external rules may not be imported.</summary>
    [property: JsonPropertyName("impacts")] IReadOnlyList<SonarImpact> Impacts);

public record SonarImpact(
    [property: JsonPropertyName("softwareQuality")] string SoftwareQuality,
    [property: JsonPropertyName("severity")] string Severity);

public record SonarIssue(
    [property: JsonPropertyName("ruleId")] string RuleId,
    [property: JsonPropertyName("effortMinutes")] int EffortMinutes,
    [property: JsonPropertyName("primaryLocation")] SonarLocation PrimaryLocation);

public record SonarLocation(
    [property: JsonPropertyName("message")] string Message,
    [property: JsonPropertyName("filePath")] string FilePath,
    [property: JsonPropertyName("textRange")] SonarTextRange TextRange);

public record SonarTextRange(
    [property: JsonPropertyName("startLine")] int StartLine,
    [property: JsonPropertyName("endLine")] int EndLine,
    [property: JsonPropertyName("startColumn")] int StartColumn,
    [property: JsonPropertyName("endColumn")] int EndColumn);
