using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CustomRuleChecker.Rules;

/// <summary>
/// MBA1026 — Prefer dictionary TryGetValue over FirstOrDefault key scans (ACTION-17).
/// Heuristic: <c>collection.FirstOrDefault(x =&gt; x.Key == ...)</c> often maps to
/// <c>TryGetValue</c> for dictionary-style lookups.
/// </summary>
public class DictionaryFirstOrDefaultLookupRule : IRule
{
    private const string RuleId = "MBA1026";

    public string Id => RuleId;
    public string Name => "FirstOrDefault with Key equality may be TryGetValue";
    public string Description =>
        "When the collection is a dictionary or IDictionary, prefer TryGetValue(key, out value) for O(1) lookup instead of " +
        "FirstOrDefault(predicate on Key). This rule flags simple lambdas that compare .Key to another expression. " +
        "False positives: sequences of KeyValuePair that are not dictionary-backed.";

    public string Type => "CODE_SMELL";
    public string Severity => "MINOR";

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (IsTestLikeFile(filePath))
            yield break;

        var tree = CSharpSyntaxTree.ParseText(sourceCode);
        var root = tree.GetRoot();

        foreach (var invocation in root.DescendantNodes().OfType<InvocationExpressionSyntax>())
        {
            if (invocation.Expression is not MemberAccessExpressionSyntax member)
                continue;

            if (!member.Name.Identifier.Text.Equals("FirstOrDefault", StringComparison.Ordinal))
                continue;

            if (invocation.ArgumentList.Arguments.Count != 1)
                continue;

            var arg = invocation.ArgumentList.Arguments[0].Expression;
            if (!TryGetLambdaBodyExpression(arg, out var bodyExpr))
                continue;

            if (bodyExpr is not BinaryExpressionSyntax be || !be.IsKind(SyntaxKind.EqualsExpression))
                continue;

            if (!IsKeyPropertyAccess(be.Left) && !IsKeyPropertyAccess(be.Right))
                continue;

            var loc = tree.GetLineSpan(invocation.Span);
            yield return new CheckResult(
                RuleId,
                "FirstOrDefault with a .Key equality check — if the receiver is a dictionary, use TryGetValue(key, out var value) for O(1) lookup (ACTION-17).",
                filePath,
                loc.StartLinePosition.Line + 1,
                loc.StartLinePosition.Line + 1,
                loc.StartLinePosition.Character,
                loc.EndLinePosition.Character);
        }
    }

    private static bool TryGetLambdaBodyExpression(ExpressionSyntax arg, out ExpressionSyntax bodyExpr)
    {
        bodyExpr = null!;

        switch (arg)
        {
            case SimpleLambdaExpressionSyntax simple:
            {
                var u = Unwrap(simple.Body);
                if (u == null)
                    return false;
                bodyExpr = u;
                return true;
            }
            case ParenthesizedLambdaExpressionSyntax paren:
            {
                var u = Unwrap(paren.Body);
                if (u == null)
                    return false;
                bodyExpr = u;
                return true;
            }
            default:
                return false;
        }
    }

    private static ExpressionSyntax? Unwrap(CSharpSyntaxNode body)
    {
        return body switch
        {
            ExpressionSyntax expr => UnwrapParentheses(expr),
            BlockSyntax block when block.Statements.Count == 1
                && block.Statements[0] is ReturnStatementSyntax ret
                && ret.Expression != null => UnwrapParentheses(ret.Expression),
            _ => null
        };
    }

    private static ExpressionSyntax UnwrapParentheses(ExpressionSyntax expr)
    {
        while (expr is ParenthesizedExpressionSyntax p)
            expr = p.Expression;
        return expr;
    }

    private static bool IsKeyPropertyAccess(ExpressionSyntax expr)
    {
        return expr is MemberAccessExpressionSyntax ma
            && ma.Name.Identifier.Text.Equals("Key", StringComparison.Ordinal);
    }

    private static bool IsTestLikeFile(string filePath)
    {
        var name = Path.GetFileName(filePath);
        if (name.EndsWith("Tests.cs", StringComparison.OrdinalIgnoreCase))
            return true;

        var dir = filePath.Replace('\\', '/');
        return dir.Contains(".Tests/", StringComparison.OrdinalIgnoreCase)
            || dir.Contains("/Tests/", StringComparison.OrdinalIgnoreCase);
    }
}
