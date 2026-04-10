using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CustomRuleChecker.Rules;

/// <summary>
/// MBA1020 — Correlation IDs and logging context (ACTION-12).
/// Flags infrastructure-style paths (UNC, absolute drive paths, or structured templates that expose
/// BaseDir/FilePath/OutputPath, etc.) at Information/Warning so teams adopt LogContext and Debug for full paths.
/// </summary>
public class CorrelationLoggingContextRule : IRule
{
    private const string RuleId = "MBA1020";

    /// <summary>
    /// Named placeholders that usually carry paths, deployment topology, or machine-specific locations.
    /// </summary>
    private static readonly Regex PathLikePlaceholderRegex = new(
        @"\{[^}]*(?:Path|File|Directory|Folder|Dir|BaseDir|Deployment|ConfigFile|Output|Backup|ErrorFile|LdModel|ManualCfg|Unc|CfgPath|FilePath)[^}]*\}",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public string Id => RuleId;
    public string Name => "Infrastructure path or path-like template at Information or Warning level";
    public string Description =>
        "Pipeline logs should be correlatable: use a processing context (OperationId, Model, Config) and " +
        "Serilog LogContext.PushProperty (or scoped enrichers) so messages are not interleaved without context. " +
        "Avoid logging full UNC or absolute paths at Information/Warning — prefer file names or paths relative to a root; " +
        "log full paths at Debug (or Trace) only.";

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
            if (!IsVerboseLogInvocation(invocation))
                continue;

            if (!LoggingInvocationHelpers.TryGetPrimaryMessageExpression(invocation, out var messageExpr))
                continue;

            if (!InvocationSuggestsInfrastructurePath(invocation, messageExpr))
                continue;

            var loc = tree.GetLineSpan(invocation.Span);
            yield return new CheckResult(
                RuleId,
                "Logging content suggests paths or deployment topology at Information/Warning — hard to correlate across runs and may expose infrastructure. " +
                "Add correlation via LogContext.PushProperty (OperationId, Model, Config); log relative paths or file names here; use LogDebug for full paths.",
                filePath,
                loc.StartLinePosition.Line + 1,
                loc.StartLinePosition.Line + 1,
                loc.StartLinePosition.Character,
                loc.EndLinePosition.Character);
        }
    }

    private static bool IsVerboseLogInvocation(InvocationExpressionSyntax invocation)
    {
        if (invocation.Expression is not MemberAccessExpressionSyntax member)
            return false;

        var name = member.Name.Identifier.Text;
        if (name is "LogInformation" or "LogWarning")
            return true;

        if (name is "Information" or "Warning"
            && member.Expression is IdentifierNameSyntax { Identifier.Text: "Log" })
            return true;

        return false;
    }

    private static bool InvocationSuggestsInfrastructurePath(
        InvocationExpressionSyntax invocation,
        ExpressionSyntax messageExpr)
    {
        // 1) Message template names path-like placeholders: {BaseDir}, {ConfigFilePath}, …
        var templateText = LoggingInvocationHelpers.GetMessageTemplateText(messageExpr);
        if (!string.IsNullOrEmpty(templateText) && PathLikePlaceholderRegex.IsMatch(templateText))
            return true;

        // 2) String literal in message is UNC or absolute drive path
        if (messageExpr is LiteralExpressionSyntax lit
            && lit.IsKind(SyntaxKind.StringLiteralExpression)
            && LooksLikeUncOrAbsolutePathLiteral(lit.Token.ValueText))
            return true;

        // 3) Interpolated message: literal segments that look like UNC / C:\
        if (messageExpr is InterpolatedStringExpressionSyntax interp && InterpolatedStringLooksLikePath(interp))
            return true;

        // 4) Any argument after the message template that is a literal UNC / absolute path
        if (invocation.ArgumentList is null)
            return false;

        foreach (var arg in invocation.ArgumentList.Arguments)
        {
            if (arg.Expression is LiteralExpressionSyntax l
                && l.IsKind(SyntaxKind.StringLiteralExpression)
                && LooksLikeUncOrAbsolutePathLiteral(l.Token.ValueText))
                return true;
        }

        return false;
    }

    private static bool InterpolatedStringLooksLikePath(InterpolatedStringExpressionSyntax expr)
    {
        foreach (var content in expr.Contents)
        {
            if (content is InterpolatedStringTextSyntax text
                && LooksLikeUncOrAbsolutePathLiteral(text.TextToken.ValueText))
                return true;
        }

        return false;
    }

    private static bool LooksLikeUncOrAbsolutePathLiteral(string value)
    {
        if (string.IsNullOrEmpty(value) || value.Length < 4)
            return false;

        if (value.StartsWith("\\\\", StringComparison.Ordinal) || value.StartsWith("//", StringComparison.Ordinal))
            return true;

        return value.Length >= 3
            && char.IsLetter(value[0])
            && value[1] == ':'
            && (value[2] == '\\' || value[2] == '/');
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
