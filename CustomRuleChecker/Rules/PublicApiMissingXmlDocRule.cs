using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CustomRuleChecker.Rules;

/// <summary>
/// MBA1040 — Backend Rule 12: XML documentation on public API surface.
/// </summary>
public class PublicApiMissingXmlDocRule : IRule
{
    private const string RuleId = "MBA1040";

    public string Id => RuleId;
    public string Name => "Public member missing XML documentation";
    public string Description =>
        "Public types and members should have /// summary documentation (backend Rule 12).";
    public string Type => "CODE_SMELL";
    public string Severity => "MINOR";

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (PathRuleHelpers.IsTestLikeFile(filePath))
            yield break;

        var fileName = Path.GetFileName(filePath);
        if (fileName.Equals("Program.cs", StringComparison.OrdinalIgnoreCase)
            || fileName.Equals("GlobalUsings.cs", StringComparison.OrdinalIgnoreCase)
            || fileName.EndsWith(".g.cs", StringComparison.OrdinalIgnoreCase))
            yield break;

        var tree = CSharpSyntaxTree.ParseText(sourceCode);
        var root = tree.GetRoot();

        foreach (var typeDecl in root.DescendantNodes().OfType<BaseTypeDeclarationSyntax>())
        {
            if (!ShouldDocumentType(typeDecl))
                continue;
            if (HasXmlSummary(typeDecl))
                continue;

            var loc = tree.GetLineSpan(typeDecl.Identifier.Span);
            yield return Create(filePath, loc,
                $"Public type '{typeDecl.Identifier.Text}' is missing an XML /// <summary> documentation comment.");
        }

        foreach (var method in root.DescendantNodes().OfType<MethodDeclarationSyntax>())
        {
            if (!ShouldDocumentMethod(method))
                continue;
            if (HasXmlSummary(method))
                continue;

            var loc = tree.GetLineSpan(method.Identifier.Span);
            yield return Create(filePath, loc,
                $"Public method '{method.Identifier.Text}' is missing an XML /// <summary> documentation comment.");
        }

        foreach (var prop in root.DescendantNodes().OfType<PropertyDeclarationSyntax>())
        {
            if (!ShouldDocumentProperty(prop))
                continue;
            if (HasXmlSummary(prop))
                continue;

            var loc = tree.GetLineSpan(prop.Identifier.Span);
            yield return Create(filePath, loc,
                $"Public property '{prop.Identifier.Text}' is missing an XML /// <summary> documentation comment.");
        }
    }

    private static CheckResult Create(string filePath, FileLinePositionSpan loc, string message)
    {
        return new CheckResult(
            RuleId,
            message,
            filePath,
            loc.StartLinePosition.Line + 1,
            loc.StartLinePosition.Line + 1,
            loc.StartLinePosition.Character,
            loc.EndLinePosition.Character);
    }

    private static bool ShouldDocumentType(BaseTypeDeclarationSyntax typeDecl)
    {
        if (!typeDecl.Modifiers.Any(SyntaxKind.PublicKeyword))
            return false;
        if (typeDecl.Modifiers.Any(SyntaxKind.PartialKeyword))
            return false;
        return true;
    }

    private static bool ShouldDocumentMethod(MethodDeclarationSyntax method)
    {
        if (method.Modifiers.Any(SyntaxKind.PartialKeyword))
            return false;
        if (method.ExplicitInterfaceSpecifier != null)
            return false;

        if (method.Parent is InterfaceDeclarationSyntax iface)
            return iface.Modifiers.Any(SyntaxKind.PublicKeyword);

        if (!method.Modifiers.Any(SyntaxKind.PublicKeyword))
            return false;
        return !method.Modifiers.Any(SyntaxKind.OverrideKeyword);
    }

    private static bool ShouldDocumentProperty(PropertyDeclarationSyntax prop)
    {
        if (!prop.Modifiers.Any(SyntaxKind.PublicKeyword))
            return false;
        if (prop.Modifiers.Any(SyntaxKind.OverrideKeyword))
            return false;
        return prop.ExplicitInterfaceSpecifier == null;
    }

    private static bool HasXmlSummary(SyntaxNode node)
    {
        foreach (var trivia in node.GetLeadingTrivia())
        {
            if (trivia.GetStructure() is not DocumentationCommentTriviaSyntax doc)
                continue;
            if (doc.ToFullString().Contains("<summary", StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }
}
