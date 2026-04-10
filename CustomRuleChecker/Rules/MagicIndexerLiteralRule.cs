using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CustomRuleChecker.Rules;

/// <summary>
/// MBA1007 — String literals used as dictionary indexer keys (ACTION-11).
/// </summary>
public class MagicIndexerLiteralRule : IRule
{
    private const string RuleId = "MBA1007";

    public string Id => RuleId;
    public string Name => "Magic string used as indexer key";
    public string Description =>
        "Replace string literals in dictionary/collection indexers with named constants (e.g. AppConstants) or configuration keys so business identifiers are not scattered.";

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

            if (!MagicStringRuleHelpers.IsIndexerKey(literal))
                continue;

            var loc = tree.GetLineSpan(literal.Span);
            yield return MagicStringRuleHelpers.CreateStringResult(RuleId, filePath, loc, value, "indexer key");
        }
    }
}
