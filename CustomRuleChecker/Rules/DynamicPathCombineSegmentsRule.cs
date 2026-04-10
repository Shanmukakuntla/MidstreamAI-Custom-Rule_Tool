using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CustomRuleChecker.Rules;

/// <summary>
/// MBA1033 — <c>Path.Combine</c> with non-literal path segments.
/// </summary>
public class DynamicPathCombineSegmentsRule : IRule
{
    private const string RuleId = "MBA1033";

    public string Id => RuleId;
    public string Name => "Path.Combine with dynamic segments";
    public string Description =>
        "When Path.Combine includes non-literal components, validate each segment, reject '..', and after combine use Path.GetFullPath and verify under an expected base directory.";

    public string Type => "CODE_SMELL";
    public string Severity => "MAJOR";

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (PathRuleHelpers.IsTestLikeFile(filePath))
            yield break;

        var tree = CSharpSyntaxTree.ParseText(sourceCode);
        var root = tree.GetRoot();

        foreach (var invocation in root.DescendantNodes().OfType<InvocationExpressionSyntax>())
        {
            if (!PathRuleHelpers.IsDynamicPathCombine(invocation))
                continue;

            var loc = tree.GetLineSpan(invocation.Span);
            yield return PathRuleHelpers.CreateResult(
                RuleId,
                filePath,
                loc,
                "Path.Combine includes non-literal segments — validate components, reject '..', and after combine use Path.GetFullPath and verify under an expected base directory.");
        }
    }
}
