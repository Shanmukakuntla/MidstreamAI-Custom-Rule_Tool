using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CustomRuleChecker.Rules;

/// <summary>
/// Shared helpers for hosted-worker rules (MBA1011, MBA1030–MBA1032).
/// </summary>
internal static class HostedServiceRuleHelpers
{
    internal static bool IsHostedWorkerLike(ClassDeclarationSyntax classDecl)
    {
        if (classDecl.BaseList == null)
            return false;

        foreach (var t in classDecl.BaseList.Types)
        {
            var s = t.Type.ToString();
            if (s.Contains("BackgroundService", StringComparison.Ordinal)
                || s.Contains("IHostedService", StringComparison.Ordinal))
                return true;
        }

        return false;
    }

    internal static MethodDeclarationSyntax? FindExecuteAsync(ClassDeclarationSyntax classDecl)
    {
        return classDecl.Members.OfType<MethodDeclarationSyntax>()
            .FirstOrDefault(m =>
                m.Identifier.Text.Equals("ExecuteAsync", StringComparison.Ordinal)
                && m.ParameterList.Parameters.Count >= 1
                && m.ParameterList.Parameters[0].Type?.ToString().Contains("CancellationToken", StringComparison.Ordinal) == true);
    }

    internal static bool LooksLikePipelineEntryMethod(string name) =>
        name.Equals("ProcessAsync", StringComparison.Ordinal)
        || name.Equals("RunAsync", StringComparison.Ordinal)
        || name.EndsWith("PipelineAsync", StringComparison.Ordinal);

    internal static bool MethodAcceptsCancellationToken(MethodDeclarationSyntax method) =>
        method.ParameterList.Parameters.Any(p =>
            p.Type?.ToString().Contains("CancellationToken", StringComparison.Ordinal) == true);

    internal static int CountTopLevelAwaitExpressionStatements(BlockSyntax block)
    {
        var count = 0;
        foreach (var stmt in block.Statements)
        {
            if (stmt is ExpressionStatementSyntax { Expression: AwaitExpressionSyntax })
                count++;
        }

        return count;
    }

    internal static bool LooksLikePipelineMethodName(string name) =>
        name.Contains("Process", StringComparison.Ordinal)
        || name.Contains("Pipeline", StringComparison.Ordinal)
        || name.Equals("RunAsync", StringComparison.Ordinal);

    internal static bool IsAwaitTaskCompletedTask(ExpressionSyntax expr)
    {
        var s = expr.ToString().Replace(" ", "");
        return s.EndsWith("Task.CompletedTask", StringComparison.Ordinal);
    }
}
