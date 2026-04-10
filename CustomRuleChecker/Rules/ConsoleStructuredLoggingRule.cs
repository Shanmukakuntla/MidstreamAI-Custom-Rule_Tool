using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CustomRuleChecker.Rules;

/// <summary>
/// MBA1014 — <c>Console.Write</c> / <c>Console.WriteLine</c> instead of structured logging (Serilog, ILogger).
/// Generic; discourages leaking paths/secrets to stdout and losing logs for Windows Services.
/// </summary>
public class ConsoleStructuredLoggingRule : IRule
{
    private const string RuleId = "MBA1014";

    public string Id => RuleId;
    public string Name => "Console output instead of structured logging";
    public string Description =>
        "Console.Write/WriteLine is unstructured, not level-filtered, and often lost for services. " +
        "Prefer ILogger or Serilog with message templates. Gate bootstrap-only traces with #if DEBUG or a bootstrap logger.";
    public string Type => "CODE_SMELL";
    public string Severity => "MAJOR";

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (IsTestLikeFile(filePath))
            yield break;

        var tree = CSharpSyntaxTree.ParseText(sourceCode);
        var root = tree.GetRoot();

        foreach (var invocation in root.DescendantNodes().OfType<InvocationExpressionSyntax>())
        {
            if (!TryGetConsoleWriteMethod(invocation, out var methodName))
                continue;

            var loc = tree.GetLineSpan(invocation.Span);
            var msg = BuildMessage(methodName, invocation);
            yield return new CheckResult(
                RuleId,
                msg,
                filePath,
                loc.StartLinePosition.Line + 1,
                loc.EndLinePosition.Line + 1,
                loc.StartLinePosition.Character,
                loc.EndLinePosition.Character);
        }
    }

    private static bool TryGetConsoleWriteMethod(InvocationExpressionSyntax invocation, out string methodName)
    {
        methodName = "";
        if (invocation.Expression is not MemberAccessExpressionSyntax memberAccess)
            return false;

        methodName = memberAccess.Name.Identifier.Text;
        if (methodName is not ("Write" or "WriteLine"))
            return false;

        return IsConsoleWriteReceiver(memberAccess.Expression);
    }

    /// <summary>Matches <c>Console.WriteLine</c>, <c>System.Console.WriteLine</c>, <c>Console.Error.WriteLine</c>, <c>Console.Out.Write</c>.</summary>
    private static bool IsConsoleWriteReceiver(ExpressionSyntax expr)
    {
        return expr switch
        {
            IdentifierNameSyntax id => id.Identifier.Text.Equals("Console", StringComparison.Ordinal),
            QualifiedNameSyntax q =>
                q.Right is IdentifierNameSyntax r && r.Identifier.Text.Equals("Console", StringComparison.Ordinal),
            AliasQualifiedNameSyntax a => a.Name.Identifier.Text.Equals("Console", StringComparison.Ordinal),
            MemberAccessExpressionSyntax { Expression: IdentifierNameSyntax { Identifier.Text: "Console" }, Name: { Identifier.Text: "Error" or "Out" } } =>
                true,
            _ => false
        };
    }

    private static string BuildMessage(string methodName, InvocationExpressionSyntax invocation)
    {
        var baseMsg =
            $"Console.{methodName} is not level-filtered and may expose paths or configuration in production. " +
            "Replace with Serilog or Microsoft.Extensions.Logging using structured templates " +
            "(e.g. Log.Debug(\"BaseDirectory: {BaseDir}\", AppContext.BaseDirectory)) instead of string concatenation. " +
            "For pre-host diagnostics only, gate with #if DEBUG or use a bootstrap logger.";

        if (InvocationLooksLikeDebugTrace(invocation))
            return baseMsg + " Prefer Log.Debug(...) for debug-only detail.";

        if (InvocationUsesStringConcatenation(invocation))
            return baseMsg + " Avoid '+' concatenation in log messages when using structured logging.";

        return baseMsg;
    }

    private static bool InvocationLooksLikeDebugTrace(InvocationExpressionSyntax invocation)
    {
        foreach (var arg in invocation.ArgumentList.Arguments)
        {
            var t = arg.Expression.ToString();
            if (t.Contains("[DEBUG]", StringComparison.OrdinalIgnoreCase)
                || t.Contains("\"DEBUG", StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    private static bool InvocationUsesStringConcatenation(InvocationExpressionSyntax invocation)
    {
        foreach (var arg in invocation.ArgumentList.Arguments)
        {
            if (arg.Expression.DescendantNodesAndSelf().OfType<BinaryExpressionSyntax>()
                    .Any(b => b.IsKind(SyntaxKind.AddExpression)))
                return true;
        }

        return false;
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
