namespace CustomRuleChecker.Rules;

/// <summary>
/// MBA1029 — JSON with line comments (ACTION-18 / RFC 8259).
/// Strict JSON parsers reject // and /* */ comments. Many tools accept JSONC; flag lines that
/// look like comments so teams can choose strict RFC 8259 compliance or document JSONC usage.
/// </summary>
public class JsonLineCommentsRule : IRule
{
    private const string RuleId = "MBA1029";

    public string Id => RuleId;
    public string Name => "JSON file contains line or block comment syntax";
    public string Description =>
        "RFC 8259 JSON does not allow // or /* */ comments. If your stack requires strict JSON, remove comments " +
        "or use a JSONC-capable pipeline and document it. This rule only detects obvious comment lines at the start of a trimmed line.";

    public string Type => "CODE_SMELL";
    public string Severity => "INFO";

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (!filePath.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
            yield break;

        var lines = sourceCode.Replace("\r\n", "\n").Split('\n');
        for (var i = 0; i < lines.Length; i++)
        {
            var trim = lines[i].TrimStart();
            if (trim.Length == 0)
                continue;

            var lineNo = i + 1;
            if (trim.StartsWith("//", StringComparison.Ordinal))
            {
                yield return new CheckResult(
                    RuleId,
                    "Line starts with // — not valid in strict RFC 8259 JSON; use JSONC-aware tooling or remove the comment (ACTION-18).",
                    filePath,
                    lineNo,
                    lineNo,
                    0,
                    Math.Max(1, lines[i].Length));
                continue;
            }

            if (trim.StartsWith("/*", StringComparison.Ordinal))
            {
                yield return new CheckResult(
                    RuleId,
                    "Line starts with block comment /* — not valid in strict RFC 8259 JSON (ACTION-18).",
                    filePath,
                    lineNo,
                    lineNo,
                    0,
                    Math.Max(1, lines[i].Length));
            }
        }
    }
}
