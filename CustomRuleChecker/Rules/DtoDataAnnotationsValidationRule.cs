using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CustomRuleChecker.Rules;

/// <summary>
/// MBA1044 — Backend Rule 5: validation should use validator classes (e.g. FluentValidation), not DataAnnotations on DTOs.
/// </summary>
public class DtoDataAnnotationsValidationRule : IRule
{
    private const string RuleId = "MBA1044";

    private static readonly HashSet<string> ValidationAttributeSuffixes = new(StringComparer.Ordinal)
    {
        "Required", "Range", "StringLength", "MaxLength", "MinLength", "EmailAddress", "Compare",
        "Url", "Phone", "CreditCard", "RegularExpression"
    };

    public string Id => RuleId;
    public string Name => "DataAnnotations validation on DTO";
    public string Description =>
        "Do not put validation attributes on DTO properties; use dedicated validator classes (backend Rule 5).";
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
            if (!LooksLikeDtoModel(typeDecl.Identifier.Text, filePath))
                continue;

            foreach (var prop in typeDecl.Members.OfType<PropertyDeclarationSyntax>())
            {
                foreach (var result in CheckPropertyAttributes(tree, filePath, typeDecl.Identifier.Text, prop))
                    yield return result;
            }
        }

        foreach (var recordDecl in root.DescendantNodes().OfType<RecordDeclarationSyntax>())
        {
            if (!LooksLikeDtoModel(recordDecl.Identifier.Text, filePath))
                continue;

            foreach (var param in recordDecl.ParameterList?.Parameters ?? [])
            {
                foreach (var result in CheckParameterAttributes(tree, filePath, recordDecl.Identifier.Text, param))
                    yield return result;
            }

            foreach (var prop in recordDecl.Members.OfType<PropertyDeclarationSyntax>())
            {
                foreach (var result in CheckPropertyAttributes(tree, filePath, recordDecl.Identifier.Text, prop))
                    yield return result;
            }
        }
    }

    private static bool LooksLikeDtoModel(string typeName, string filePath)
    {
        if (typeName.EndsWith("Dto", StringComparison.Ordinal) || typeName.EndsWith("DTO", StringComparison.Ordinal))
            return true;
        var rel = filePath.Replace('\\', '/');
        return rel.Contains("/DTOs/", StringComparison.OrdinalIgnoreCase)
            || rel.Contains("/Dtos/", StringComparison.OrdinalIgnoreCase)
            || rel.Contains("/DTO/", StringComparison.OrdinalIgnoreCase)
            || rel.Contains("/Models/Dto", StringComparison.OrdinalIgnoreCase);
    }

    private static IEnumerable<CheckResult> CheckPropertyAttributes(
        SyntaxTree tree,
        string filePath,
        string typeName,
        PropertyDeclarationSyntax prop)
    {
        foreach (var attrList in prop.AttributeLists)
        {
            foreach (var attr in attrList.Attributes)
            {
                foreach (var r in YieldValidationAttr(tree, filePath, typeName, prop.Identifier.Text, attr))
                    yield return r;
            }
        }
    }

    private static IEnumerable<CheckResult> CheckParameterAttributes(
        SyntaxTree tree,
        string filePath,
        string typeName,
        ParameterSyntax param)
    {
        foreach (var attrList in param.AttributeLists)
        {
            foreach (var attr in attrList.Attributes)
            {
                foreach (var r in YieldValidationAttr(tree, filePath, typeName, param.Identifier.Text, attr))
                    yield return r;
            }
        }
    }

    private static IEnumerable<CheckResult> YieldValidationAttr(
        SyntaxTree tree,
        string filePath,
        string typeName,
        string memberName,
        AttributeSyntax attr)
    {
        var name = GetAttributeName(attr);
        if (!LooksLikeValidationAttribute(name))
            yield break;

        var loc = tree.GetLineSpan(attr.Span);
        yield return new CheckResult(
            RuleId,
            $"DTO '{typeName}' member '{memberName}' uses [{name}]. Prefer FluentValidation (or similar) in a separate validator class.",
            filePath,
            loc.StartLinePosition.Line + 1,
            loc.StartLinePosition.Line + 1,
            loc.StartLinePosition.Character,
            loc.EndLinePosition.Character);
    }

    private static string GetAttributeName(AttributeSyntax attr)
    {
        return attr.Name switch
        {
            IdentifierNameSyntax id => id.Identifier.Text,
            QualifiedNameSyntax q => q.Right.Identifier.Text,
            _ => attr.Name.ToString()
        };
    }

    private static bool LooksLikeValidationAttribute(string name)
    {
        var shortName = name.EndsWith("Attribute", StringComparison.Ordinal)
            ? name[..^"Attribute".Length]
            : name;
        return ValidationAttributeSuffixes.Contains(shortName);
    }
}
