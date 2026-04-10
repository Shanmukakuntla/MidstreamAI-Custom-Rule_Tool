using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CustomRuleChecker.Rules;

/// <summary>
/// MBA1034 — String literals containing '.. ' passed as File/Directory path arguments.
/// </summary>
public class PathDoubleDotLiteralRule : IRule
{
    private const string RuleId = "MBA1034";

    public string Id => RuleId;
    public string Name => "Path literal contains parent traversal (..)";
    public string Description =>
        "Path literals containing '..' may traverse outside an intended base; ensure traversal is intentional and prefer validated, canonical paths under a known root.";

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
            if (!PathRuleHelpers.TryGetFileOrDirectoryPathArgument(invocation, out var pathArg))
                continue;

            if (pathArg is LiteralExpressionSyntax lit
                && lit.Token.IsKind(SyntaxKind.StringLiteralToken)
                && lit.Token.Value is string s
                && s.Contains("..", StringComparison.Ordinal))
            {
                var loc = tree.GetLineSpan(pathArg.Span);
                yield return PathRuleHelpers.CreateResult(
                    RuleId,
                    filePath,
                    loc,
                    "Path literal contains '..' — ensure traversal is intentional; prefer validated, canonical paths under a known base.");
            }
        }
    }
}
