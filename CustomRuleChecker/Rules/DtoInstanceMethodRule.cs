using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CustomRuleChecker.Rules;

/// <summary>
/// MBA1043 — Backend Rules 4 &amp; 11: DTO types should be data-only (no instance methods with behavior).
/// </summary>
public class DtoInstanceMethodRule : IRule
{
    private const string RuleId = "MBA1043";

    public string Id => RuleId;
    public string Name => "DTO declares instance methods";
    public string Description =>
        "Request/response DTOs should be data-only with no instance methods; use separate validators or services (backend Rules 4 & 11).";
    public string Type => "CODE_SMELL";
    public string Severity => "MAJOR";

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (PathRuleHelpers.IsTestLikeFile(filePath))
            yield break;

        var tree = CSharpSyntaxTree.ParseText(sourceCode);
        var root = tree.GetRoot();

        foreach (var typeDecl in root.DescendantNodes().OfType<TypeDeclarationSyntax>())
        {
            if (typeDecl is InterfaceDeclarationSyntax)
                continue;
            if (!LooksLikeDtoType(typeDecl, filePath))
                continue;

            foreach (var method in typeDecl.Members.OfType<MethodDeclarationSyntax>())
            {
                if (method.Modifiers.Any(SyntaxKind.StaticKeyword))
                    continue;

                var loc = tree.GetLineSpan(method.Identifier.Span);
                yield return new CheckResult(
                    RuleId,
                    $"DTO '{typeDecl.Identifier.Text}' declares instance method '{method.Identifier.Text}'. Keep DTOs as plain data carriers.",
                    filePath,
                    loc.StartLinePosition.Line + 1,
                    loc.StartLinePosition.Line + 1,
                    loc.StartLinePosition.Character,
                    loc.EndLinePosition.Character);
            }
        }

        foreach (var recordDecl in root.DescendantNodes().OfType<RecordDeclarationSyntax>())
        {
            if (!LooksLikeDtoRecord(recordDecl, filePath))
                continue;

            foreach (var method in recordDecl.Members.OfType<MethodDeclarationSyntax>())
            {
                if (method.Modifiers.Any(SyntaxKind.StaticKeyword))
                    continue;

                var loc = tree.GetLineSpan(method.Identifier.Span);
                yield return new CheckResult(
                    RuleId,
                    $"DTO record '{recordDecl.Identifier.Text}' declares instance method '{method.Identifier.Text}'. Keep DTOs as plain data carriers.",
                    filePath,
                    loc.StartLinePosition.Line + 1,
                    loc.StartLinePosition.Line + 1,
                    loc.StartLinePosition.Character,
                    loc.EndLinePosition.Character);
            }
        }
    }

    private static bool LooksLikeDtoType(TypeDeclarationSyntax typeDecl, string filePath)
    {
        var id = typeDecl.Identifier.Text;
        if (id.EndsWith("Dto", StringComparison.Ordinal) || id.EndsWith("DTO", StringComparison.Ordinal))
            return true;
        return PathHintsDtoFolder(filePath);
    }

    private static bool LooksLikeDtoRecord(RecordDeclarationSyntax recordDecl, string filePath)
    {
        var id = recordDecl.Identifier.Text;
        if (id.EndsWith("Dto", StringComparison.Ordinal) || id.EndsWith("DTO", StringComparison.Ordinal))
            return true;
        return PathHintsDtoFolder(filePath);
    }

    private static bool PathHintsDtoFolder(string filePath)
    {
        var rel = filePath.Replace('\\', '/');
        return rel.Contains("/DTOs/", StringComparison.OrdinalIgnoreCase)
            || rel.Contains("/Dtos/", StringComparison.OrdinalIgnoreCase)
            || rel.Contains("/DTO/", StringComparison.OrdinalIgnoreCase)
            || rel.Contains("/Models/Dto", StringComparison.OrdinalIgnoreCase);
    }
}
