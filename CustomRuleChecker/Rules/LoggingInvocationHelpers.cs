using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CustomRuleChecker.Rules;

/// <summary>
/// Shared heuristics for ILogger extension and Serilog <c>Log.*</c> invocations (message vs exception argument order).
/// </summary>
internal static class LoggingInvocationHelpers
{
    internal static readonly HashSet<string> ILoggerExtensionMethods = new(StringComparer.Ordinal)
    {
        "LogTrace", "LogDebug", "LogInformation", "LogWarning", "LogError", "LogCritical"
    };

    internal static readonly HashSet<string> SerilogStaticLogMethods = new(StringComparer.Ordinal)
    {
        "Verbose", "Debug", "Information", "Warning", "Error", "Fatal"
    };

    /// <summary>
    /// Gets the message template expression for Microsoft.Extensions.Logging ILogger extensions and Serilog's static <c>Log</c> API.
    /// </summary>
    internal static bool TryGetPrimaryMessageExpression(
        InvocationExpressionSyntax invocation,
        out ExpressionSyntax messageExpr)
    {
        messageExpr = null!;
        if (invocation.ArgumentList is null)
            return false;

        var args = invocation.ArgumentList.Arguments;
        if (args.Count == 0)
            return false;

        if (invocation.Expression is not MemberAccessExpressionSyntax ma)
            return false;

        var method = ma.Name.Identifier.Text;

        // Serilog: Log.Information("...") or Log.Error(ex, "...")
        if (ma.Expression is IdentifierNameSyntax { Identifier.Text: "Log" }
            && SerilogStaticLogMethods.Contains(method))
        {
            if (args.Count >= 2 && LooksLikeExceptionValue(args[0].Expression))
            {
                messageExpr = args[1].Expression;
                return true;
            }

            messageExpr = args[0].Expression;
            return true;
        }

        // ILogger extension: for _logger.LogX(...), the receiver is NOT listed in ArgumentList (Roslyn).
        // args[0] is the message template, or Exception for exception-first overloads.
        if (!ILoggerExtensionMethods.Contains(method))
            return false;

        if (args.Count >= 2 && LooksLikeExceptionValue(args[0].Expression))
        {
            messageExpr = args[1].Expression;
            return true;
        }

        messageExpr = args[0].Expression;
        return true;
    }

    internal static bool LooksLikeExceptionValue(ExpressionSyntax expr)
    {
        var t = expr.ToString();
        if (t.Equals("ex", StringComparison.OrdinalIgnoreCase)
            || t.Equals("exception", StringComparison.OrdinalIgnoreCase))
            return true;

        if (expr is IdentifierNameSyntax id
            && id.Identifier.Text.EndsWith("Exception", StringComparison.OrdinalIgnoreCase))
            return true;

        if (expr is ObjectCreationExpressionSyntax ocs)
        {
            if (ocs.Type is IdentifierNameSyntax typeId
                && typeId.Identifier.Text.EndsWith("Exception", StringComparison.OrdinalIgnoreCase))
                return true;
            if (ocs.Type is QualifiedNameSyntax qn
                && qn.Right is IdentifierNameSyntax qr
                && qr.Identifier.Text.EndsWith("Exception", StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    /// <summary>Best-effort text from a message template for keyword checks.</summary>
    internal static string GetMessageTemplateText(ExpressionSyntax expr)
    {
        return expr switch
        {
            LiteralExpressionSyntax lit when lit.Token.IsKind(SyntaxKind.StringLiteralToken) =>
                lit.Token.ValueText ?? "",
            InterpolatedStringExpressionSyntax interp => interp.ToString(),
            _ => ""
        };
    }
}
