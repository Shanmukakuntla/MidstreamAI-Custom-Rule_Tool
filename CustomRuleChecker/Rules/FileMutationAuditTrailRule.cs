using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CustomRuleChecker.Rules;

/// <summary>
/// MBA1023 — Audit trail for file mutations (ACTION-15).
/// Callables that perform static File/Directory mutations should include structured audit logging
/// (e.g. message templates mentioning Audit/AuditTrail with Operation, file, old/new values) or a
/// dedicated Serilog audit sink. Heuristic: same method/local function/accessor body must reference
/// audit in an Information/Warning log; does not track mutations in called helpers.
/// </summary>
public class FileMutationAuditTrailRule : IRule
{
    private const string RuleId = "MBA1023";

    public string Id => RuleId;
    public string Name => "File mutation without audit-style structured log in the same callable";
    public string Description =>
        "When files or directories are created, overwritten, moved, or deleted, emit a structured audit record: " +
        "who/what, operation, path or file name, object/property, old and new values. " +
        "Use ILogger.LogInformation with a stable template (e.g. AuditTrail: {Operation} {File} …) and/or a Serilog sub-logger/file sink for compliance. " +
        "This rule checks for an Information/Warning log whose message text includes \"audit\" in the same method, local function, or property accessor.";

    public string Type => "CODE_SMELL";
    public string Severity => "MAJOR";

    private static readonly HashSet<string> FileStaticMutations = new(StringComparer.Ordinal)
    {
        "WriteAllText", "WriteAllBytes", "WriteAllLines", "AppendAllText", "AppendAllLines",
        "Copy", "Move", "Delete", "Replace", "Create"
    };

    private static readonly HashSet<string> DirectoryStaticMutations = new(StringComparer.Ordinal)
    {
        "Delete", "CreateDirectory", "Move"
    };

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (IsTestLikeFile(filePath))
            yield break;

        var tree = CSharpSyntaxTree.ParseText(sourceCode);
        var root = tree.GetRoot();

        var reportedCallableKeys = new HashSet<string>();

        foreach (var invocation in root.DescendantNodes().OfType<InvocationExpressionSyntax>())
        {
            if (!IsStaticFileOrDirectoryMutation(invocation))
                continue;

            var callable = GetContainingCallable(invocation);
            if (callable == null)
                continue;

            var body = GetCallableBody(callable);
            if (body == null)
                continue;

            if (CallableContainsAuditStyleLog(body))
                continue;

            var key = $"{callable.FullSpan.Start}:{callable.FullSpan.Length}";
            if (!reportedCallableKeys.Add(key))
                continue;

            var loc = tree.GetLineSpan(invocation.Span);
            yield return new CheckResult(
                RuleId,
                "File or directory mutation with no audit-style Information/Warning log in this callable. " +
                "Add structured logging (e.g. AuditTrail: {Operation} {File} {Object} {Property} OldValue={OldValue} NewValue={NewValue}) and/or a dedicated Serilog audit sink. " +
                "Include the word \"audit\" in the message template so this check passes; split helpers may need a shared audit helper (ACTION-15).",
                filePath,
                loc.StartLinePosition.Line + 1,
                loc.StartLinePosition.Line + 1,
                loc.StartLinePosition.Character,
                loc.EndLinePosition.Character);
        }
    }

    private static bool IsStaticFileOrDirectoryMutation(InvocationExpressionSyntax invocation)
    {
        if (invocation.Expression is not MemberAccessExpressionSyntax member)
            return false;

        var methodName = member.Name.Identifier.Text;
        if (FileStaticMutations.Contains(methodName) && IsFileStaticReceiver(member.Expression))
            return true;

        return DirectoryStaticMutations.Contains(methodName) && IsDirectoryStaticReceiver(member.Expression);
    }

    private static bool IsFileStaticReceiver(ExpressionSyntax expr)
    {
        var t = expr.ToString();
        return t.Equals("File", StringComparison.Ordinal)
            || t.Equals("System.IO.File", StringComparison.Ordinal)
            || t.EndsWith(".File", StringComparison.Ordinal)
            || t.EndsWith("::File", StringComparison.Ordinal);
    }

    private static bool IsDirectoryStaticReceiver(ExpressionSyntax expr)
    {
        var t = expr.ToString();
        return t.Equals("Directory", StringComparison.Ordinal)
            || t.Equals("System.IO.Directory", StringComparison.Ordinal)
            || t.EndsWith(".Directory", StringComparison.Ordinal)
            || t.EndsWith("::Directory", StringComparison.Ordinal);
    }

    private static SyntaxNode? GetContainingCallable(SyntaxNode node)
    {
        return node.Ancestors().FirstOrDefault(static a =>
            a is MethodDeclarationSyntax
                or LocalFunctionStatementSyntax
                or AccessorDeclarationSyntax);
    }

    private static SyntaxNode? GetCallableBody(SyntaxNode callable)
    {
        return callable switch
        {
            MethodDeclarationSyntax m => (SyntaxNode?)m.Body ?? m.ExpressionBody?.Expression,
            LocalFunctionStatementSyntax l => (SyntaxNode?)l.Body ?? l.ExpressionBody?.Expression,
            AccessorDeclarationSyntax a => (SyntaxNode?)a.Body ?? a.ExpressionBody?.Expression,
            _ => null
        };
    }

    private static bool CallableContainsAuditStyleLog(SyntaxNode body)
    {
        foreach (var inv in body.DescendantNodes().OfType<InvocationExpressionSyntax>())
        {
            if (!IsInformationOrWarningLogInvocation(inv))
                continue;

            if (inv.ArgumentList == null)
                continue;

            foreach (var arg in inv.ArgumentList.Arguments)
            {
                var text = ExtractStringLikeContent(arg.Expression);
                if (text.Contains("audit", StringComparison.OrdinalIgnoreCase))
                    return true;
            }
        }

        return false;
    }

    private static bool IsInformationOrWarningLogInvocation(InvocationExpressionSyntax inv)
    {
        if (inv.Expression is not MemberAccessExpressionSyntax member)
            return false;

        var name = member.Name.Identifier.Text;
        if (name is "LogInformation" or "LogWarning")
            return true;

        return name is "Information" or "Warning" && IsSerilogLogReceiver(member.Expression);
    }

    private static bool IsSerilogLogReceiver(ExpressionSyntax expr)
    {
        return expr switch
        {
            IdentifierNameSyntax { Identifier.Text: "Log" } => true,
            MemberAccessExpressionSyntax m => IsSerilogLogReceiver(m.Expression),
            _ => false
        };
    }

    private static string ExtractStringLikeContent(ExpressionSyntax expr)
    {
        return expr switch
        {
            LiteralExpressionSyntax lit when lit.IsKind(SyntaxKind.StringLiteralExpression) => lit.Token.ValueText,
            InterpolatedStringExpressionSyntax interp => string.Concat(
                interp.Contents.OfType<InterpolatedStringTextSyntax>().Select(t => t.TextToken.Text)),
            _ => ""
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
