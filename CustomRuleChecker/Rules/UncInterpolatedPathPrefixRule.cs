using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CustomRuleChecker.Rules;

/// <summary>
/// MBA1017 — Interpolated strings that begin with a UNC-style prefix (\\...).
/// </summary>
public class UncInterpolatedPathPrefixRule : IRule
{
    private const string RuleId = "MBA1017";

    public string Id => RuleId;
    public string Name => "Interpolated path uses UNC prefix";
    public string Description =>
        "Interpolated paths with leading \\\\server\\... segments should be built with a single path API, canonicalized with Path.GetFullPath where appropriate, and verified under an allowed root.";

    public string Type => "CODE_SMELL";
    public string Severity => "MAJOR";

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (PathRuleHelpers.IsTestLikeFile(filePath))
            yield break;

        var tree = CSharpSyntaxTree.ParseText(sourceCode);
        var root = tree.GetRoot();

        foreach (var interpolated in root.DescendantNodes().OfType<InterpolatedStringExpressionSyntax>())
        {
            if (!PathRuleHelpers.LeadingLiteralPrefixLooksLikeUnc(interpolated))
                continue;

            var loc = tree.GetLineSpan(interpolated.Span);
            yield return PathRuleHelpers.CreateResult(
                RuleId,
                filePath,
                loc,
                "Interpolated path begins with a UNC-style prefix (\\\\...). Resolve with a single path API, canonicalize with Path.GetFullPath where appropriate, and verify the result stays under an allowed root.");
        }
    }
}
