using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CustomRuleChecker.Rules;

/// <summary>
/// MBA1038 — Backend Rule 6: controller actions should not take multiple primitive binding parameters; use a DTO.
/// </summary>
public class ControllerMultiplePrimitivesRule : IRule
{
    private const string RuleId = "MBA1038";

    private static readonly HashSet<string> HttpVerbAttributes = new(StringComparer.Ordinal)
    {
        "HttpGet", "HttpPost", "HttpPut", "HttpDelete", "HttpPatch"
    };

    private static readonly HashSet<string> SimpleTypeIdentifiers = new(StringComparer.Ordinal)
    {
        "Guid", "DateTime", "DateOnly", "TimeOnly", "TimeSpan", "Uri", "DateTimeOffset"
    };

    public string Id => RuleId;
    public string Name => "Multiple primitive controller parameters";
    public string Description =>
        "API actions should not declare multiple primitive/query parameters — use a single request DTO (backend Rule 6).";
    public string Type => "CODE_SMELL";
    public string Severity => "MAJOR";

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (PathRuleHelpers.IsTestLikeFile(filePath))
            yield break;

        var tree = CSharpSyntaxTree.ParseText(sourceCode);
        var root = tree.GetRoot();

        foreach (var cls in root.DescendantNodes().OfType<ClassDeclarationSyntax>())
        {
            if (!IsApiControllerClass(cls))
                continue;

            foreach (var method in cls.DescendantNodes().OfType<MethodDeclarationSyntax>())
            {
                if (!method.Modifiers.Any(SyntaxKind.PublicKeyword))
                    continue;
                if (!LooksLikeHttpAction(method))
                    continue;

                var simpleParamCount = method.ParameterList.Parameters
                    .Count(p => !IsCancellationToken(p) && IsPrimitiveLikeParameterType(p.Type));

                if (simpleParamCount >= 2)
                {
                    var loc = tree.GetLineSpan(method.Identifier.Span);
                    yield return new CheckResult(
                        RuleId,
                        $"Action '{method.Identifier.Text}' has {simpleParamCount} primitive-style parameters. Use one DTO for the request body or query model.",
                        filePath,
                        loc.StartLinePosition.Line + 1,
                        loc.StartLinePosition.Line + 1,
                        loc.StartLinePosition.Character,
                        loc.EndLinePosition.Character);
                }
            }
        }
    }

    private static bool IsApiControllerClass(ClassDeclarationSyntax cls)
    {
        if (!cls.Modifiers.Any(SyntaxKind.PublicKeyword))
            return false;

        foreach (var attrList in cls.AttributeLists)
        {
            foreach (var attr in attrList.Attributes)
            {
                var name = attr.Name.ToString();
                if (name.Contains("ApiController", StringComparison.Ordinal))
                    return true;
            }
        }

        foreach (var bt in cls.BaseList?.Types ?? default)
        {
            var t = bt.Type.ToString();
            if (t.Contains("ControllerBase", StringComparison.Ordinal)
                || t.EndsWith("Controller", StringComparison.Ordinal))
                return true;
        }

        return false;
    }

    private static bool LooksLikeHttpAction(MethodDeclarationSyntax method)
    {
        foreach (var attrList in method.AttributeLists)
        {
            foreach (var attr in attrList.Attributes)
            {
                var name = attr.Name switch
                {
                    IdentifierNameSyntax id => id.Identifier.Text,
                    QualifiedNameSyntax q => q.Right.Identifier.Text,
                    _ => attr.Name.ToString()
                };

                if (HttpVerbAttributes.Contains(name))
                    return true;
            }
        }

        return false;
    }

    private static bool IsCancellationToken(ParameterSyntax p)
    {
        var t = p.Type?.ToString().Trim() ?? string.Empty;
        return t is "CancellationToken" or "System.Threading.CancellationToken";
    }

    private static bool IsPrimitiveLikeParameterType(TypeSyntax? type)
    {
        if (type == null)
            return false;

        type = UnwrapNullable(type);

        if (type is PredefinedTypeSyntax)
            return true;

        if (type is IdentifierNameSyntax id)
            return SimpleTypeIdentifiers.Contains(id.Identifier.Text);

        return false;
    }

    private static TypeSyntax UnwrapNullable(TypeSyntax type)
    {
        if (type is NullableTypeSyntax n)
            return n.ElementType;
        return type;
    }
}
