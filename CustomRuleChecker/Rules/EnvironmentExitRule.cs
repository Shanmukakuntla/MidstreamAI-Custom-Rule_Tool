using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CustomRuleChecker.Rules;

/// <summary>
/// MBA1010 — Graceful shutdown (ACTION-09): <c>Environment.Exit</c> bypasses host disposal,
/// <c>using</c> scopes, Serilog/async sinks, and background-service shutdown. Prefer
/// <see cref="Microsoft.Extensions.Hosting.IHostApplicationLifetime.StopApplication"/> from hosted code;
/// for startup validation before the host exists, throw (e.g. <see cref="InvalidOperationException"/>)
/// so the caller can exit with a non-zero code after <c>Log.CloseAndFlush()</c>; use
/// <see cref="Environment.ExitCode"/> when the process must report a code without calling <c>Exit</c>.
/// </summary>
public class EnvironmentExitRule : IRule
{
    public string Id => "MBA1010";
    public string Name => "Environment.Exit() bypasses graceful shutdown";
    public string Description =>
        "Do not call Environment.Exit(): it skips IHost teardown, IDisposable/using disposal, Serilog CloseAndFlush, and BackgroundService shutdown. " +
        "In hosted services use IHostApplicationLifetime.StopApplication(). For configuration errors before Build(), throw and exit from Main with a non-zero code after flushing logs. " +
        "Prefer Environment.ExitCode for process exit code without forcing immediate termination.";

    public string Type => "BUG";
    public string Severity => "CRITICAL";

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        var tree = CSharpSyntaxTree.ParseText(sourceCode);
        var root = tree.GetRoot();

        foreach (var invocation in root.DescendantNodes().OfType<InvocationExpressionSyntax>())
        {
            if (!IsEnvironmentExit(invocation))
                continue;

            var loc = tree.GetLineSpan(invocation.Span);
            yield return new CheckResult(
                Id,
                "Environment.Exit() terminates the process immediately — IHost/IHostedService disposal, using blocks, and Serilog CloseAndFlush may not run; exit code may not reflect partial failures. " +
                "Use IHostApplicationLifetime.StopApplication() in hosted code; throw from startup validation before Run; set Environment.ExitCode if you must set the process code without Exit.",
                filePath,
                loc.StartLinePosition.Line + 1,
                loc.StartLinePosition.Line + 1,
                loc.StartLinePosition.Character,
                loc.EndLinePosition.Character);
        }
    }

    private static bool IsEnvironmentExit(InvocationExpressionSyntax invocation)
    {
        if (invocation.Expression is not MemberAccessExpressionSyntax memberAccess)
            return false;

        if (!memberAccess.Name.Identifier.Text.Equals("Exit", StringComparison.Ordinal))
            return false;

        return IsEnvironmentTypeExpression(memberAccess.Expression);
    }

    /// <summary>Matches <c>Environment</c>, <c>System.Environment</c>, <c>global::System.Environment</c>, etc.</summary>
    private static bool IsEnvironmentTypeExpression(ExpressionSyntax expression)
    {
        var text = expression.ToString();
        if (text.Equals("Environment", StringComparison.Ordinal))
            return true;
        if (text.EndsWith(".Environment", StringComparison.Ordinal))
            return true;
        if (text.EndsWith("::Environment", StringComparison.Ordinal))
            return true;
        return false;
    }
}
