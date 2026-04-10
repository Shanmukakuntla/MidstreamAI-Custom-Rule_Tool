using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CustomRuleChecker.Rules;

/// <summary>
/// MBA1031 — Pipeline entry methods invoked from ExecuteAsync should accept/pass <see cref="CancellationToken"/>.
/// </summary>
public class PipelineCancellationTokenPropagationRule : IRule
{
    private const string RuleId = "MBA1031";

    public string Id => RuleId;
    public string Name => "Pipeline call without CancellationToken propagation";
    public string Description =>
        "When ExecuteAsync invokes ProcessAsync/RunAsync/*PipelineAsync, pass the cancellation token through so async I/O and the host can shut down cooperatively.";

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

            foreach (var result in CheckPipelineProcessMissingCancellationToken(tree, filePath, classDecl))
                yield return result;
        }
    }

    private static IEnumerable<CheckResult> CheckPipelineProcessMissingCancellationToken(
        SyntaxTree tree,
        string filePath,
        ClassDeclarationSyntax classDecl)
    {
        var execute = HostedServiceRuleHelpers.FindExecuteAsync(classDecl);
        if (execute?.Body == null)
            yield break;

        var ctParamName = execute.ParameterList.Parameters[0].Identifier.Text;

        foreach (var invocation in execute.Body.DescendantNodes().OfType<InvocationExpressionSyntax>())
        {
            if (invocation.Expression is not IdentifierNameSyntax idName)
                continue;

            var calleeName = idName.Identifier.Text;
            if (!HostedServiceRuleHelpers.LooksLikePipelineEntryMethod(calleeName))
                continue;

            var callee = classDecl.Members.OfType<MethodDeclarationSyntax>()
                .FirstOrDefault(m => m.Identifier.Text.Equals(calleeName, StringComparison.Ordinal));
            if (callee == null)
                continue;

            if (HostedServiceRuleHelpers.MethodAcceptsCancellationToken(callee))
                continue;

            if (invocation.ArgumentList.Arguments.Any(a => a.ToString().Contains("CancellationToken", StringComparison.Ordinal)))
                continue;

            if (invocation.ArgumentList.Arguments.Any(a =>
                    a.Expression is IdentifierNameSyntax id && id.Identifier.Text == ctParamName))
                continue;

            var loc = tree.GetLineSpan(invocation.Span);
            yield return new CheckResult(
                RuleId,
                $"Pass '{ctParamName}' (or CancellationToken) into '{calleeName}' and thread it through async I/O so the host can shut down cooperatively.",
                filePath,
                loc.StartLinePosition.Line + 1,
                loc.StartLinePosition.Line + 1,
                loc.StartLinePosition.Character,
                loc.EndLinePosition.Character);
        }
    }
}
