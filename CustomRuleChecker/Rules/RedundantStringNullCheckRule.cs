using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CustomRuleChecker.Rules;

/// <summary>
/// MBA1025 — Redundant string null checks (ACTION-17).
/// <c>string.IsNullOrEmpty(x) || string.IsNullOrWhiteSpace(x)</c> is redundant:
/// <c>IsNullOrWhiteSpace</c> already implies empty and null checks.
/// </summary>
public class RedundantStringNullCheckRule : IRule
{
    private const string RuleId = "MBA1025";

    public string Id => RuleId;
    public string Name => "Redundant IsNullOrEmpty combined with IsNullOrWhiteSpace";
    public string Description =>
        "Prefer string.IsNullOrWhiteSpace(value) alone when both IsNullOrEmpty and IsNullOrWhiteSpace are OR'd for the same expression — " +
        "IsNullOrWhiteSpace covers null, empty, and whitespace-only. Other ACTION-17 cleanup (indentation, naming, redundant usings) is manual or IDE-driven.";

    public string Type => "CODE_SMELL";
    public string Severity => "MINOR";

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (IsTestLikeFile(filePath))
            yield break;

        var tree = CSharpSyntaxTree.ParseText(sourceCode);
        var root = tree.GetRoot();

        foreach (var binary in root.DescendantNodes().OfType<BinaryExpressionSyntax>())
        {
            if (!binary.IsKind(SyntaxKind.LogicalOrExpression))
                continue;

            if (!TryGetStringNullCheck(binary.Left, out var m1, out var arg1))
                continue;

            if (!TryGetStringNullCheck(binary.Right, out var m2, out var arg2))
                continue;

            if (arg1.ToString() != arg2.ToString())
                continue;

            var isRedundantPair = (m1 == "IsNullOrEmpty" && m2 == "IsNullOrWhiteSpace")
                || (m1 == "IsNullOrWhiteSpace" && m2 == "IsNullOrEmpty");
            if (!isRedundantPair)
                continue;

            var loc = tree.GetLineSpan(binary.Span);
            yield return new CheckResult(
                RuleId,
                "Redundant: IsNullOrEmpty and IsNullOrWhiteSpace for the same expression — use string.IsNullOrWhiteSpace(...) only (ACTION-17).",
                filePath,
                loc.StartLinePosition.Line + 1,
                loc.StartLinePosition.Line + 1,
                loc.StartLinePosition.Character,
                loc.EndLinePosition.Character);
        }
    }

    private static bool TryGetStringNullCheck(ExpressionSyntax expr, out string methodName, out ExpressionSyntax arg)
    {
        methodName = "";
        arg = null!;

        expr = UnwrapParentheses(expr);
        if (expr is not InvocationExpressionSyntax inv)
            return false;

        if (inv.Expression is not MemberAccessExpressionSyntax member)
            return false;

        methodName = member.Name.Identifier.Text;
        if (methodName is not ("IsNullOrEmpty" or "IsNullOrWhiteSpace"))
            return false;

        if (!LooksLikeStringType(member.Expression))
            return false;

        if (inv.ArgumentList.Arguments.Count != 1)
            return false;

        arg = inv.ArgumentList.Arguments[0].Expression;
        return true;
    }

    private static bool LooksLikeStringType(ExpressionSyntax expr)
    {
        var t = expr.ToString();
        return t is "string" or "String" or "System.String" or "global::System.String"
            || t.EndsWith(".String", StringComparison.Ordinal)
            || t.EndsWith("::String", StringComparison.Ordinal);
    }

    private static ExpressionSyntax UnwrapParentheses(ExpressionSyntax expr)
    {
        while (expr is ParenthesizedExpressionSyntax p)
            expr = p.Expression;
        return expr;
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
