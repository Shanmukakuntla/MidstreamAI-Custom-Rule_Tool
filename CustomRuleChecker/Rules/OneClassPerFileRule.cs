using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CustomRuleChecker.Rules;

/// <summary>
/// MBA1001 — One top-level type per file.
/// Flags every type declaration beyond the first in a single .cs file.
/// </summary>
public class OneClassPerFileRule : IRule
{
    public string Id => "MBA1001";
    public string Name => "One type per file";
    public string Description => "Do not define multiple top-level types (class, struct, interface, enum, record) in a single file.";
    public string Type => "CODE_SMELL";
    public string Severity => "MAJOR";

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        var tree = CSharpSyntaxTree.ParseText(sourceCode);
        var root = tree.GetRoot();

        var topLevelTypes = root.DescendantNodes()
            .Where(IsTopLevelType)
            .OrderBy(n => n.SpanStart)
            .ToList();

        if (topLevelTypes.Count <= 1)
            yield break;

        foreach (var node in topLevelTypes.Skip(1))
        {
            var name = GetTypeName(node);
            var loc = tree.GetLineSpan(node.Span);
            var line = loc.StartLinePosition.Line + 1;
            var col = loc.StartLinePosition.Character;

            var ordinal = Ordinal(topLevelTypes.IndexOf(node) + 1);
            yield return new CheckResult(
                Id,
                $"Type '{name}' is the {ordinal} type in this file. Keep one top-level type per file.",
                filePath,
                line, line,
                col, col + name.Length);
        }
    }

    private static bool IsTopLevelType(SyntaxNode node)
    {
        if (node is not (TypeDeclarationSyntax or EnumDeclarationSyntax))
            return false;

        return node.Parent is NamespaceDeclarationSyntax
            or FileScopedNamespaceDeclarationSyntax
            or CompilationUnitSyntax;
    }

    private static string Ordinal(int n) => (n % 10, n % 100) switch
    {
        (1, not 11) => $"{n}st",
        (2, not 12) => $"{n}nd",
        (3, not 13) => $"{n}rd",
        _ => $"{n}th"
    };

    private static string GetTypeName(SyntaxNode node) => node switch
    {
        TypeDeclarationSyntax t => t.Identifier.Text,
        EnumDeclarationSyntax e => e.Identifier.Text,
        _ => "Unknown"
    };
}
