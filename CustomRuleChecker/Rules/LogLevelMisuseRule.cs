using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CustomRuleChecker.Rules;

/// <summary>
/// MBA1022 — Log level misuse and structured logging (ACTION-14).
/// 1) Exception after message in ILogger / Serilog overloads that expect exception-first.
/// 2) LogError / LogCritical used for data-quality style messages (redundant, duplicate property, …) where Warning is usually appropriate.
/// </summary>
public class LogLevelMisuseRule : IRule
{
    private const string RuleId = "MBA1022";

    private static readonly Regex DataQualityAsErrorRegex = new(
        @"(?i)(\bredundant\b|\bduplicate\s+property\b|all\s+commands\s+failed)");

    public string Id => RuleId;
    public string Name => "Log level / structured logging misuse";
    public string Description =>
        "Use ILogger/Serilog overloads where Exception is passed before the message template when logging errors with exceptions. " +
        "Reserve LogError/LogCritical for genuine failures; use LogWarning for data-quality issues (redundant rows, duplicate properties, all commands failed).";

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
            if (!IsInvocationOfInterest(invocation))
                continue;

            if (HasMessageBeforeException(invocation))
            {
                var loc = tree.GetLineSpan(invocation.Span);
                yield return new CheckResult(
                    RuleId,
                    "Logging call passes the message before the exception. Use overloads where Exception is the first argument after ILogger (or Serilog Log.Error(ex, ...)), " +
                    "so structured logging and sinks capture the exception correctly.",
                    filePath,
                    loc.StartLinePosition.Line + 1,
                    loc.StartLinePosition.Line + 1,
                    loc.StartLinePosition.Character,
                    loc.EndLinePosition.Character);
                continue;
            }

            if (LooksLikeErrorUsedForDataQuality(invocation))
            {
                var loc = tree.GetLineSpan(invocation.Span);
                yield return new CheckResult(
                    RuleId,
                    "LogError/LogCritical may be used for a data-quality or batch outcome (not a system failure). Prefer LogWarning for redundant/duplicate/batch-failure scenarios so operational error dashboards stay clean (ACTION-14).",
                    filePath,
                    loc.StartLinePosition.Line + 1,
                    loc.StartLinePosition.Line + 1,
                    loc.StartLinePosition.Character,
                    loc.EndLinePosition.Character);
            }
        }
    }

    private static bool IsInvocationOfInterest(InvocationExpressionSyntax invocation)
    {
        if (invocation.Expression is not MemberAccessExpressionSyntax member)
            return false;

        var name = member.Name.Identifier.Text;
        if (LoggingInvocationHelpers.ILoggerExtensionMethods.Contains(name))
            return true;

        if (LoggingInvocationHelpers.SerilogStaticLogMethods.Contains(name)
            && member.Expression is IdentifierNameSyntax { Identifier.Text: "Log" })
            return true;

        return false;
    }

    /// <summary>
    /// Wrong argument order: message template before exception where exception-first overload exists.
    /// </summary>
    private static bool HasMessageBeforeException(InvocationExpressionSyntax invocation)
    {
        if (invocation.ArgumentList is null)
            return false;

        var args = invocation.ArgumentList.Arguments;
        if (args.Count < 2)
            return false;

        // Serilog static: Log.Error("msg", ex) — wrong order (exception should be first in typical overloads)
        if (invocation.Expression is MemberAccessExpressionSyntax ma
            && ma.Expression is IdentifierNameSyntax { Identifier.Text: "Log" }
            && LoggingInvocationHelpers.SerilogStaticLogMethods.Contains(ma.Name.Identifier.Text)
            && args.Count >= 2)
        {
            if (LooksLikeMessageTemplate(args[0].Expression)
                && LoggingInvocationHelpers.LooksLikeExceptionValue(args[1].Expression))
                return true;
        }

        // ILogger extension: ArgumentList does not include `this`; args[0] is message or exception.
        if (args.Count >= 2
            && LooksLikeMessageTemplate(args[0].Expression)
            && LoggingInvocationHelpers.LooksLikeExceptionValue(args[1].Expression))
            return true;

        return false;
    }

    private static bool LooksLikeErrorUsedForDataQuality(InvocationExpressionSyntax invocation)
    {
        if (invocation.Expression is not MemberAccessExpressionSyntax ma)
            return false;

        var name = ma.Name.Identifier.Text;
        if (name is not ("LogError" or "LogCritical" or "Error" or "Fatal"))
            return false;

        if (!LoggingInvocationHelpers.TryGetPrimaryMessageExpression(invocation, out var msgExpr))
            return false;

        var text = LoggingInvocationHelpers.GetMessageTemplateText(msgExpr);
        if (string.IsNullOrEmpty(text))
            return false;

        return DataQualityAsErrorRegex.IsMatch(text);
    }

    private static bool LooksLikeMessageTemplate(ExpressionSyntax expr)
    {
        return expr switch
        {
            LiteralExpressionSyntax lit when lit.IsKind(SyntaxKind.StringLiteralExpression) => true,
            InterpolatedStringExpressionSyntax => true,
            _ => false
        };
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
