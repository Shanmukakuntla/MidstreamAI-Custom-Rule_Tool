using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CustomRuleChecker.Rules;

/// <summary>
/// MBA1012 — <c>System.IO.File</c> I/O calls not protected by try/catch (generic; aligns with
/// transactional writes, path logging, UNC resilience — not tied to any one app).
/// </summary>
public class FileIoResilienceRule : IRule
{
    private const string RuleId = "MBA1012";

    public string Id => RuleId;
    public string Name => "File I/O without error handling";
    public string Description =>
        "Critical File.* read/write/copy/delete operations should be wrapped in try-catch (IOException, " +
        "UnauthorizedAccessException), log paths for diagnostics, use transactional writes (temp + replace) " +
        "when overwriting originals, and validate target directories before writes.";
    public string Type => "CODE_SMELL";
    public string Severity => "MAJOR";

    /// <summary>Static <see cref="File"/> methods that perform I/O and commonly throw.</summary>
    private static readonly HashSet<string> FileIoMethods = new(StringComparer.Ordinal)
    {
        "AppendAllLines", "AppendAllLinesAsync", "AppendAllText", "AppendAllTextAsync",
        "Copy", "Create", "CreateText", "Delete", "Move", "Open", "OpenRead", "OpenWrite", "Replace",
        "ReadAllBytes", "ReadAllBytesAsync", "ReadAllLines", "ReadAllLinesAsync", "ReadAllText", "ReadAllTextAsync",
        "WriteAllBytes", "WriteAllBytesAsync", "WriteAllLines", "WriteAllLinesAsync", "WriteAllText", "WriteAllTextAsync"
    };

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (IsTestLikeFile(filePath))
            yield break;

        var tree = CSharpSyntaxTree.ParseText(sourceCode);
        var root = tree.GetRoot();

        foreach (var invocation in root.DescendantNodes().OfType<InvocationExpressionSyntax>())
        {
            if (!TryGetFileIoMethodName(invocation, out var methodName))
                continue;

            if (IsInsideTry(invocation))
                continue;

            var loc = tree.GetLineSpan(invocation.Span);
            var msg = BuildMessage(methodName, invocation);
            yield return new CheckResult(
                RuleId,
                msg,
                filePath,
                loc.StartLinePosition.Line + 1,
                loc.StartLinePosition.Line + 1,
                loc.StartLinePosition.Character,
                loc.EndLinePosition.Character);
        }
    }

    private static bool TryGetFileIoMethodName(InvocationExpressionSyntax invocation, out string methodName)
    {
        methodName = "";
        if (invocation.Expression is not MemberAccessExpressionSyntax memberAccess)
            return false;

        methodName = memberAccess.Name.Identifier.Text;
        if (!FileIoMethods.Contains(methodName))
            return false;

        return IsSystemIoFile(memberAccess.Expression);
    }

    /// <summary>Matches <c>File</c>, <c>System.IO.File</c>, <c>global::System.IO.File</c>.</summary>
    private static bool IsSystemIoFile(ExpressionSyntax expr)
    {
        return expr switch
        {
            IdentifierNameSyntax id => id.Identifier.Text.Equals("File", StringComparison.Ordinal),
            QualifiedNameSyntax q => q.Right is IdentifierNameSyntax r && r.Identifier.Text.Equals("File", StringComparison.Ordinal),
            MemberAccessExpressionSyntax m => m.Name.Identifier.Text.Equals("File", StringComparison.Ordinal),
            AliasQualifiedNameSyntax a => a.Name.Identifier.Text.Equals("File", StringComparison.Ordinal),
            _ => false
        };
    }

    private static bool IsInsideTry(SyntaxNode node)
    {
        for (var p = node.Parent; p != null; p = p.Parent)
        {
            if (p is TryStatementSyntax)
                return true;
        }

        return false;
    }

    private static string BuildMessage(string methodName, InvocationExpressionSyntax invocation)
    {
        var baseMsg =
            $"File I/O '{methodName}' is not inside try/catch. Catch IOException/UnauthorizedAccessException " +
            "(and related), include the full path in logs, ensure target directories exist before writes, " +
            "and for destructive updates prefer writing to a temp file then File.Move to replace the original.";

        if (InvocationMayUseUncPath(invocation))
            return baseMsg + " UNC or long network paths can fail transiently — consider retries and clear error context.";

        return baseMsg;
    }

    private static bool InvocationMayUseUncPath(InvocationExpressionSyntax invocation)
    {
        var text = invocation.ArgumentList.ToFullString();
        return text.Contains("\\\\", StringComparison.Ordinal)
            || text.Contains("//", StringComparison.Ordinal);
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
