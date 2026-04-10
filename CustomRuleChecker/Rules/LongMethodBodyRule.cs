using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CustomRuleChecker.Rules;

/// <summary>
/// MBA1039 — Backend Rule 9: keep methods small (aim under 30 lines); split into private helpers.
/// </summary>
public class LongMethodBodyRule : IRule
{
    private const string RuleId = "MBA1039";
    private const int MaxLinesInclusive = 30;

    public string Id => RuleId;
    public string Name => "Method body exceeds line guideline";
    public string Description =>
        $"Method bodies should stay focused; aim for fewer than {MaxLinesInclusive + 1} lines (backend Rule 9).";
    public string Type => "CODE_SMELL";
    public string Severity => "MINOR";

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (PathRuleHelpers.IsTestLikeFile(filePath))
            yield break;

        if (filePath.EndsWith(".g.cs", StringComparison.OrdinalIgnoreCase))
            yield break;

        var tree = CSharpSyntaxTree.ParseText(sourceCode);
        var root = tree.GetRoot();

        foreach (var method in root.DescendantNodes().OfType<MethodDeclarationSyntax>())
        {
            if (method.Parent is InterfaceDeclarationSyntax)
                continue;

            if (method.Modifiers.Any(SyntaxKind.ExternKeyword)
                || method.Modifiers.Any(SyntaxKind.AbstractKeyword)
                || method.Modifiers.Any(SyntaxKind.PartialKeyword))
                continue;

            var lineCount = CountBodyLines(tree, method);
            if (lineCount <= MaxLinesInclusive)
                continue;

            var loc = tree.GetLineSpan(method.Identifier.Span);
            yield return new CheckResult(
                RuleId,
                $"Method '{method.Identifier.Text}' spans about {lineCount} lines. Extract private helpers to stay under ~{MaxLinesInclusive} lines per method.",
                filePath,
                loc.StartLinePosition.Line + 1,
                loc.StartLinePosition.Line + 1,
                loc.StartLinePosition.Character,
                loc.EndLinePosition.Character);
        }
    }

    private static int CountBodyLines(SyntaxTree tree, MethodDeclarationSyntax method)
    {
        if (method.Body != null)
        {
            var span = tree.GetLineSpan(method.Body.Span);
            return span.EndLinePosition.Line - span.StartLinePosition.Line + 1;
        }

        if (method.ExpressionBody != null)
        {
            var span = tree.GetLineSpan(method.ExpressionBody.Span);
            return span.EndLinePosition.Line - span.StartLinePosition.Line + 1;
        }

        return 0;
    }
}
