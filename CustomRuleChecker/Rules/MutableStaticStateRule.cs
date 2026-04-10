using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CustomRuleChecker.Rules;

/// <summary>
/// MBA1018 — Mutable static state and SetCurrent* instance methods (hidden coupling / thread-safety smell).
/// Generic; suggests DI-scoped options, parameters instead of ambient "current" path, and readonly/static init where possible.
/// </summary>
public class MutableStaticStateRule : IRule
{
    private const string RuleId = "MBA1018";

    public string Id => RuleId;
    public string Name => "Mutable static state or SetCurrent* ambient state";
    public string Description =>
        "Mutable static fields and settable static properties hide coupling and complicate tests and threading. " +
        "Prefer injected options / scoped services. Methods named SetCurrent* often store ambient context — pass values as parameters instead.";
    public string Type => "CODE_SMELL";
    public string Severity => "MAJOR";

    private static readonly HashSet<string> IgnoredSetCurrentMethodNames = new(StringComparer.Ordinal)
    {
        // Framework-style names; apps may still need review — keep list small.
        "SetCurrentUICulture",
        "SetCurrentCulture",
        "SetCurrentPrincipal"
    };

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (IsTestLikeFile(filePath))
            yield break;

        var tree = CSharpSyntaxTree.ParseText(sourceCode);
        var root = tree.GetRoot();

        foreach (var field in root.DescendantNodes().OfType<FieldDeclarationSyntax>())
        {
            if (!field.Modifiers.Any(SyntaxKind.StaticKeyword))
                continue;
            if (field.Modifiers.Any(SyntaxKind.ConstKeyword))
                continue;
            if (field.Modifiers.Any(SyntaxKind.ReadOnlyKeyword))
                continue;

            foreach (var v in field.Declaration.Variables)
            {
                var loc = tree.GetLineSpan(v.Span);
                yield return new CheckResult(
                    RuleId,
                    $"Mutable static field '{v.Identifier.Text}': prefer static readonly, const, or move state into DI-scoped / injected types to avoid hidden global coupling.",
                    filePath,
                    loc.StartLinePosition.Line + 1,
                    loc.StartLinePosition.Line + 1,
                    loc.StartLinePosition.Character,
                    loc.EndLinePosition.Character);
            }
        }

        foreach (var prop in root.DescendantNodes().OfType<PropertyDeclarationSyntax>())
        {
            if (!prop.Modifiers.Any(SyntaxKind.StaticKeyword))
                continue;
            if (prop.AccessorList == null)
                continue;
            if (!prop.AccessorList.Accessors.Any(a => a.IsKind(SyntaxKind.SetAccessorDeclaration)))
                continue;

            var loc = tree.GetLineSpan(prop.Span);
            yield return new CheckResult(
                RuleId,
                $"Static property '{prop.Identifier.Text}' has a setter — avoid mutable static singleton state; use instance + DI or readonly configuration.",
                filePath,
                loc.StartLinePosition.Line + 1,
                loc.EndLinePosition.Line + 1,
                loc.StartLinePosition.Character,
                loc.EndLinePosition.Character);
        }

        foreach (var evt in root.DescendantNodes().OfType<EventDeclarationSyntax>())
        {
            if (!evt.Modifiers.Any(SyntaxKind.StaticKeyword))
                continue;

            var loc = tree.GetLineSpan(evt.Span);
            yield return new CheckResult(
                RuleId,
                $"Static event '{evt.Identifier.Text}' is global subscription state — prefer instance events or messaging with explicit lifetime.",
                filePath,
                loc.StartLinePosition.Line + 1,
                loc.EndLinePosition.Line + 1,
                loc.StartLinePosition.Character,
                loc.EndLinePosition.Character);
        }

        foreach (var method in root.DescendantNodes().OfType<MethodDeclarationSyntax>())
        {
            var name = method.Identifier.Text;
            if (!name.StartsWith("SetCurrent", StringComparison.Ordinal))
                continue;
            if (IgnoredSetCurrentMethodNames.Contains(name))
                continue;
            if (method.Modifiers.Any(SyntaxKind.StaticKeyword))
                continue;

            var loc = tree.GetLineSpan(method.Identifier.Span);
            yield return new CheckResult(
                RuleId,
                $"Method '{name}' looks like ambient 'current' state — prefer passing the value as a parameter (or scoped context) instead of storing it on a long-lived service.",
                filePath,
                loc.StartLinePosition.Line + 1,
                loc.StartLinePosition.Line + 1,
                loc.StartLinePosition.Character,
                loc.EndLinePosition.Character);
        }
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
