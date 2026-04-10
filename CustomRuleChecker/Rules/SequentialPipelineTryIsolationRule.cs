using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CustomRuleChecker.Rules;

/// <summary>
/// MBA1032 — Sequential async pipeline stages without try isolation.
/// </summary>
public class SequentialPipelineTryIsolationRule : IRule
{
    private const string RuleId = "MBA1032";

    public string Id => RuleId;
    public string Name => "Sequential pipeline without per-stage try/catch";
    public string Description =>
        "Many sequential awaits in one async pipeline method without try isolation: one failure can block later stages; wrap independent stages in try-catch (or try-finally) per policy.";

    public string Type => "CODE_SMELL";
    public string Severity => "MAJOR";

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        var tree = CSharpSyntaxTree.ParseText(sourceCode);
        var root = tree.GetRoot();

        foreach (var classDecl in root.DescendantNodes().OfType<ClassDeclarationSyntax>())
        {
            if (!HostedServiceRuleHelpers.IsHostedWorkerLike(classDecl))
                continue;

            foreach (var result in CheckSequentialPipelineWithoutTryIsolation(tree, filePath, classDecl))
                yield return result;
        }
    }

    private static IEnumerable<CheckResult> CheckSequentialPipelineWithoutTryIsolation(
        SyntaxTree tree,
        string filePath,
        ClassDeclarationSyntax classDecl)
    {
        const int MinSequentialAwaits = 3;

        foreach (var method in classDecl.Members.OfType<MethodDeclarationSyntax>())
        {
            if (method.Body == null)
                continue;

            if (!method.Modifiers.Any(m => m.IsKind(SyntaxKind.AsyncKeyword)))
                continue;

            if (method.Body.DescendantNodes().OfType<TryStatementSyntax>().Any())
                continue;

            var awaitCount = HostedServiceRuleHelpers.CountTopLevelAwaitExpressionStatements(method.Body);
            if (awaitCount < MinSequentialAwaits)
                continue;

            if (!HostedServiceRuleHelpers.LooksLikePipelineMethodName(method.Identifier.Text))
                continue;

            var loc = tree.GetLineSpan(method.Identifier.Span);
            yield return new CheckResult(
                RuleId,
                "Sequential pipeline: wrap each independent stage in its own try-catch (or try-finally) so one failure does not prevent later stages from running; log and continue or rethrow by policy.",
                filePath,
                loc.StartLinePosition.Line + 1,
                loc.StartLinePosition.Line + 1,
                loc.StartLinePosition.Character,
                loc.StartLinePosition.Character + method.Identifier.Text.Length);
        }
    }
}
