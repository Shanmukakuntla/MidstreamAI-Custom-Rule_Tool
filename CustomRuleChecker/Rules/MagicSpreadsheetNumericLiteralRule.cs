using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CustomRuleChecker.Rules;

/// <summary>
/// MBA1037 — Integer literals passed to Row/Column/Offset-style APIs (spreadsheet-style layout).
/// </summary>
public class MagicSpreadsheetNumericLiteralRule : IRule
{
    private const string RuleId = "MBA1037";

    public string Id => RuleId;
    public string Name => "Magic number in Row/Column/Offset-style API";
    public string Description =>
        "Replace integer literals passed to Excel/worksheet-style APIs (names containing Row, Column, or Offset) with named constants or configuration-driven layout rules.";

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
            if (literal.Kind() != SyntaxKind.NumericLiteralExpression)
                continue;

            if (MagicStringRuleHelpers.IsInsideConstDeclaration(literal))
                continue;

            if (!MagicStringRuleHelpers.TryGetIntValue(literal, out var intVal))
                continue;

            if (intVal is 0 or 1 or -1)
                continue;

            if (literal.Parent is not ArgumentSyntax arg)
                continue;

            if (arg.Parent is not ArgumentListSyntax argList)
                continue;

            if (argList.Parent is not InvocationExpressionSyntax invocation)
                continue;

            var methodName = MagicStringRuleHelpers.GetInvocationMethodName(invocation);
            if (methodName == null || MagicStringRuleHelpers.ExemptNumericInvocationMethods.Contains(methodName))
                continue;

            if (!MagicStringRuleHelpers.LooksLikeRowColumnOffsetApi(methodName))
                continue;

            var loc = tree.GetLineSpan(literal.Span);
            yield return MagicStringRuleHelpers.CreateNumericResult(RuleId, filePath, loc, intVal, methodName);
        }
    }
}
