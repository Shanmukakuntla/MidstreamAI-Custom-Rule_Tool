using System.Text.RegularExpressions;

namespace CustomRuleChecker_Frontend.Rules;

/// <summary>MFE1078 — Exported components, hooks, and utility functions should have a corresponding test file.</summary>
/// <remarks>
/// Coverage percentage and test quality require a test runner and are NOT POSSIBLE via static analysis.
/// This rule checks for the structural gap: a non-test source file that exports a component,
/// hook, or utility function has no corresponding .test.* or .spec.* file alongside it.
/// </remarks>
public sealed class WriteUnitTestsComponentsHooksUtilsRule : IRule
{
    private static readonly Regex ExportedUnit = new(
        @"(?:^|\n)\s*export\s+(?:default\s+)?(?:function\s+\w+|const\s+(?:use[A-Z]\w*|[A-Z]\w*)\s*=)",
        RegexOptions.Compiled | RegexOptions.Multiline);

    public string Id => "MFE1078";
    public string Name => "Write unit tests for components, hooks, and utilities";
    public string Description => "Exported components, hooks, and utilities should have a corresponding .test.ts(x) or .spec.ts(x) file.";
    public string Type => "CODE_SMELL";
    public string Severity => "MAJOR";
    public IReadOnlySet<string> FileExtensions => FrontendRuleHelpers.ScriptExtensions;

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        // Skip files that are themselves tests, mocks, stories, or type declarations
        if (FrontendRuleHelpers.IsTestLikeFile(filePath)) yield break;
        if (filePath.EndsWith(".d.ts", StringComparison.OrdinalIgnoreCase)) yield break;
        if (filePath.EndsWith(".stories.tsx", StringComparison.OrdinalIgnoreCase)
            || filePath.EndsWith(".stories.ts", StringComparison.OrdinalIgnoreCase)) yield break;

        if (!ExportedUnit.IsMatch(sourceCode))
            yield break;

        // Check if a sibling test file exists
        var dir = Path.GetDirectoryName(filePath) ?? string.Empty;
        var nameWithoutExt = Path.GetFileNameWithoutExtension(filePath);
        // Handle double extensions like .tsx
        nameWithoutExt = Path.GetFileNameWithoutExtension(nameWithoutExt) is { Length: > 0 } inner
            && (filePath.EndsWith(".tsx", StringComparison.OrdinalIgnoreCase) || filePath.EndsWith(".jsx", StringComparison.OrdinalIgnoreCase))
            ? Path.GetFileNameWithoutExtension(filePath)
            : nameWithoutExt;

        var testPatterns = new[]
        {
            Path.Combine(dir, $"{nameWithoutExt}.test.ts"),
            Path.Combine(dir, $"{nameWithoutExt}.test.tsx"),
            Path.Combine(dir, $"{nameWithoutExt}.spec.ts"),
            Path.Combine(dir, $"{nameWithoutExt}.spec.tsx"),
            Path.Combine(dir, "__tests__", $"{nameWithoutExt}.test.ts"),
            Path.Combine(dir, "__tests__", $"{nameWithoutExt}.test.tsx"),
            Path.Combine(dir, "__tests__", $"{nameWithoutExt}.spec.ts"),
            Path.Combine(dir, "__tests__", $"{nameWithoutExt}.spec.tsx"),
        };

        var hasTestFile = testPatterns.Any(File.Exists);
        if (hasTestFile) yield break;

        yield return FrontendRuleHelpers.ResultAt(
            Id,
            $"No test file found for '{Path.GetFileName(filePath)}' — add a .test.ts(x) or .spec.ts(x) alongside this file or in __tests__/.",
            filePath,
            sourceCode,
            0,
            Math.Min(sourceCode.Length, 50));
    }
}
