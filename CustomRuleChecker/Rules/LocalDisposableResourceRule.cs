using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CustomRuleChecker.Rules;

/// <summary>
/// MBA1041 — Backend Rule 19: dispose <see cref="IDisposable"/> resources promptly; flag common locals created outside <c>using</c>.
/// </summary>
public class LocalDisposableResourceRule : IRule
{
    private const string RuleId = "MBA1041";

    private static readonly HashSet<string> DisposableCreations = new(StringComparer.Ordinal)
    {
        "HttpClient", "FileStream", "StreamReader", "StreamWriter", "CryptoStream",
        "NetworkStream", "SqlConnection", "SqlCommand", "SqlDataReader", "ZipArchive"
    };

    public string Id => RuleId;
    public string Name => "Disposable created outside using scope";
    public string Description =>
        "Wrap IDisposable instances (streams, HttpClient, SQL types) in using / await using so they are disposed promptly (backend Rule 19).";
    public string Type => "BUG";
    public string Severity => "MAJOR";

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (PathRuleHelpers.IsTestLikeFile(filePath))
            yield break;

        var tree = CSharpSyntaxTree.ParseText(sourceCode);
        var root = tree.GetRoot();

        foreach (var creation in root.DescendantNodes().OfType<ObjectCreationExpressionSyntax>())
        {
            var typeName = GetCreatedTypeName(creation.Type);
            if (typeName == null || !DisposableCreations.Contains(typeName))
                continue;

            if (IsDisposedViaUsing(creation))
                continue;

            var loc = tree.GetLineSpan(creation.Span);
            yield return new CheckResult(
                RuleId,
                $"'new {typeName}(...)' should be wrapped in a using or await using declaration so the resource is disposed.",
                filePath,
                loc.StartLinePosition.Line + 1,
                loc.EndLinePosition.Line + 1,
                loc.StartLinePosition.Character,
                loc.EndLinePosition.Character);
        }
    }

    private static string? GetCreatedTypeName(TypeSyntax typeSyntax)
    {
        return typeSyntax switch
        {
            IdentifierNameSyntax id => id.Identifier.Text,
            QualifiedNameSyntax q => q.Right.Identifier.Text,
            GenericNameSyntax g => g.Identifier.Text,
            _ => null
        };
    }

    private static bool IsDisposedViaUsing(ObjectCreationExpressionSyntax creation)
    {
        for (var node = creation.Parent; node != null; node = node.Parent)
        {
            if (node is UsingStatementSyntax us)
            {
                if (us.Declaration != null && us.Declaration.Span.Contains(creation.Span))
                    return true;
                if (us.Expression != null && us.Expression.Span.Contains(creation.Span))
                    return true;
            }

            if (node is LocalDeclarationStatementSyntax lds && !lds.UsingKeyword.IsKind(SyntaxKind.None)
                && lds.Span.Contains(creation.Span))
                return true;
        }

        return false;
    }
}
