using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CustomRuleChecker.Rules;

/// <summary>
/// MBA1030 — Redundant <c>await Task.CompletedTask</c>.
/// </summary>
public class RedundantAwaitTaskCompletedRule : IRule
{
    private const string RuleId = "MBA1030";

    public string Id => RuleId;
    public string Name => "Redundant await Task.CompletedTask";
    public string Description =>
        "await Task.CompletedTask adds no value; remove it or replace with meaningful async work. If the method must stay async, return without awaiting.";

    public string Type => "CODE_SMELL";
    public string Severity => "MINOR";

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        var tree = CSharpSyntaxTree.ParseText(sourceCode);
        var root = tree.GetRoot();

        foreach (var method in root.DescendantNodes().OfType<MethodDeclarationSyntax>())
        {
            foreach (var awaitExpr in method.DescendantNodes().OfType<AwaitExpressionSyntax>())
            {
                if (!HostedServiceRuleHelpers.IsAwaitTaskCompletedTask(awaitExpr.Expression))
                    continue;

                var loc = tree.GetLineSpan(awaitExpr.Span);
                yield return new CheckResult(
                    RuleId,
                    "await Task.CompletedTask is redundant; remove it or replace with meaningful async work. If the method must stay async, return without awaiting.",
                    filePath,
                    loc.StartLinePosition.Line + 1,
                    loc.StartLinePosition.Line + 1,
                    loc.StartLinePosition.Character,
                    loc.EndLinePosition.Character);
            }
        }
    }
}
