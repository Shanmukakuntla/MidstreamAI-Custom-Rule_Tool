using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CustomRuleChecker.Rules;

/// <summary>
/// MBA1011 — <c>ExecuteAsync</c> on hosted workers should wrap work in try/catch.
/// </summary>
public class HostedServiceExecuteAsyncTryCatchRule : IRule
{
    private const string RuleId = "MBA1011";

    public string Id => RuleId;
    public string Name => "Hosted worker ExecuteAsync without try/catch";
    public string Description =>
        "BackgroundService/IHostedService.ExecuteAsync should wrap work in try-catch so unhandled exceptions do not tear down the host; log at LogCritical on failure when appropriate.";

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

            foreach (var result in CheckExecuteAsyncMissingTry(tree, filePath, classDecl))
                yield return result;
        }
    }

    private static IEnumerable<CheckResult> CheckExecuteAsyncMissingTry(
        SyntaxTree tree,
        string filePath,
        ClassDeclarationSyntax classDecl)
    {
        var execute = HostedServiceRuleHelpers.FindExecuteAsync(classDecl);
        if (execute?.Body == null)
            yield break;

        if (execute.Body.DescendantNodes().OfType<TryStatementSyntax>().Any())
            yield break;

        var loc = tree.GetLineSpan(execute.Identifier.Span);
        yield return new CheckResult(
            RuleId,
            "ExecuteAsync has no try-catch: wrap the worker body (e.g. pipeline call) in try-catch, log at LogCritical on failure, and set a non-zero exit code if the process should signal failure.",
            filePath,
            loc.StartLinePosition.Line + 1,
            loc.StartLinePosition.Line + 1,
            loc.StartLinePosition.Character,
            loc.StartLinePosition.Character + execute.Identifier.Text.Length);
    }
}
