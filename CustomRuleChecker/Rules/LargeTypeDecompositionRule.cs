using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CustomRuleChecker.Rules;

/// <summary>
/// MBA1015 — Types that are very large or declare many members ("god class" smell).
/// Heuristic only — suggests decomposition (handlers, builders, orchestrators), thinner DI surfaces, and tests per type.
/// </summary>
public class LargeTypeDecompositionRule : IRule
{
    private const string RuleId = "MBA1015";

    /// <summary>Flag when declared span is this many lines or more (inclusive).</summary>
    private const int LineThreshold = 500;

    /// <summary>Flag when member count is this high or more (types, methods, properties, fields, etc.).</summary>
    private const int MemberThreshold = 22;

    public string Id => RuleId;
    public string Name => "Large type — consider decomposition (god class smell)";
    public string Description =>
        "Very large types are harder to test and change. Prefer smaller types with one clear job, extract " +
        "command handlers / builders / resolvers, keep a thin orchestrator, and align DI + tests with new boundaries.";
    public string Type => "CODE_SMELL";
    public string Severity => "MAJOR";

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (IsTestLikeFile(filePath))
            yield break;

        var tree = CSharpSyntaxTree.ParseText(sourceCode);
        var root = tree.GetRoot();

        foreach (TypeDeclarationSyntax typeDecl in EnumerateNamedTypeDeclarations(root))
        {
            var lines = GetInclusiveLineCount(tree, typeDecl);
            var members = typeDecl.Members.Count;

            if (lines < LineThreshold && members < MemberThreshold)
                continue;

            var typeName = typeDecl.Identifier.Text;
            var loc = tree.GetLineSpan(typeDecl.Identifier.Span);
            var msg =
                $"Type '{typeName}' spans {lines} lines and declares {members} members (thresholds: {LineThreshold} lines or {MemberThreshold} members). " +
                "Consider splitting responsibilities into separate types (e.g. handlers, builders, resolvers), keeping a thin coordinator, and updating DI and tests.";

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

    private static IEnumerable<TypeDeclarationSyntax> EnumerateNamedTypeDeclarations(SyntaxNode root)
    {
        foreach (var c in root.DescendantNodes().OfType<ClassDeclarationSyntax>())
            yield return c;

        foreach (var s in root.DescendantNodes().OfType<StructDeclarationSyntax>())
            yield return s;

        foreach (var r in root.DescendantNodes().OfType<RecordDeclarationSyntax>())
            yield return r;
    }

    private static int GetInclusiveLineCount(SyntaxTree tree, TypeDeclarationSyntax node)
    {
        var span = tree.GetLineSpan(node.Span);
        return span.EndLinePosition.Line - span.StartLinePosition.Line + 1;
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
