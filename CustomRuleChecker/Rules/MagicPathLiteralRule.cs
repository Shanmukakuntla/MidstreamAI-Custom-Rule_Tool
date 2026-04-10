using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CustomRuleChecker.Rules;

/// <summary>
/// MBA1036 — Path/filename string literals in Path.Combine/Join and File/Directory entry points.
/// </summary>
public class MagicPathLiteralRule : IRule
{
    private const string RuleId = "MBA1036";

    public string Id => RuleId;
    public string Name => "Magic string used as path or filename segment";
    public string Description =>
        "Centralize path and filename literals in AppConstants.FileNames / path helpers (or configuration) instead of inline strings for Path.Combine, File.*, and Directory.* entry points.";

    public string Type => "CODE_SMELL";
    public string Severity => "MAJOR";

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (MagicStringRuleHelpers.IsTestFile(filePath))
            yield break;

        var tree = CSharpSyntaxTree.ParseText(sourceCode);
        var root = tree.GetRoot();

        foreach (var literal in root.DescendantNodes().OfType<LiteralExpressionSyntax>())
        {
            if (literal.Kind() != SyntaxKind.StringLiteralExpression)
                continue;

            if (MagicStringRuleHelpers.IsInsideConstDeclaration(literal))
                continue;

            var value = literal.Token.ValueText;
            if (value.Length <= 2)
                continue;

            if (MagicStringRuleHelpers.IsInsideLogCall(literal))
                continue;

            if (MagicStringRuleHelpers.IsInsideAttribute(literal))
                continue;

            if (MagicStringRuleHelpers.IsInsideNameOf(literal))
                continue;

            if (MagicStringRuleHelpers.IsIndexerKey(literal))
                continue;

            if (MagicStringRuleHelpers.IsConfigMethodArg(literal))
                continue;

            var loc = tree.GetLineSpan(literal.Span);

            if (MagicStringRuleHelpers.IsPathCombineOrJoinFileSegment(literal))
            {
                yield return MagicStringRuleHelpers.CreatePathSegmentResult(RuleId, filePath, loc, value);
                continue;
            }

            if (MagicStringRuleHelpers.IsFileOrDirectoryFirstPathLiteral(literal))
                yield return MagicStringRuleHelpers.CreatePathSegmentResult(RuleId, filePath, loc, value);
        }
    }
}
