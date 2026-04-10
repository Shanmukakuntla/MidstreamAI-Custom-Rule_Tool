using System.Text.RegularExpressions;

namespace CustomRuleChecker_Frontend.Rules;

/// <summary>MFE1009 — Split large components into smaller logical parts when responsibilities or size grow.</summary>
public sealed class LargeComponentDecompositionRule : IRule
{
    private const int MaxLines = 200;
    private static readonly Regex ComponentPattern = new(
        @"(?:export\s+)?(?:default\s+)?(?:function|const)\s+(\w+).*?=>\s*[\{\(]|class\s+(\w+)\s+extends",
        RegexOptions.Compiled);

    public string Id => "MFE1009";
    public string Name => "Large component should be decomposed";
    public string Description => "Split large components into smaller logical parts when responsibilities or size grow.";
    public string Type => "CODE_SMELL";
    public string Severity => "MAJOR";
    public IReadOnlySet<string> FileExtensions => FrontendRuleHelpers.ScriptExtensions;

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (FrontendRuleHelpers.IsTestLikeFile(filePath))
            yield break;

        var lines = sourceCode.Split('\n').Length;
        
        // Only flag component files that exceed line threshold
        if (lines > MaxLines && (filePath.Contains("Component", StringComparison.OrdinalIgnoreCase) ||
            filePath.EndsWith(".tsx", StringComparison.OrdinalIgnoreCase)))
        {
            yield return FrontendRuleHelpers.ResultAt(
                Id,
                $"Component file has {lines} lines - consider decomposing into smaller parts.",
                filePath,
                sourceCode,
                0,
                Math.Min(sourceCode.Length, 50));
        }
    }
}
