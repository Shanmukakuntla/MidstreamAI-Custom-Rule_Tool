using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CustomRuleChecker.Rules;

/// <summary>
/// MBA1042 — Backend Rule 8 (heuristic): persistence / EF save operations should not live in MVC controllers — delegate to a service.
/// </summary>
public class ControllerPersistenceRule : IRule
{
    private const string RuleId = "MBA1042";

    private static readonly HashSet<string> PersistenceCalls = new(StringComparer.Ordinal)
    {
        "SaveChanges", "SaveChangesAsync", "ExecuteSqlRaw", "ExecuteSqlRawAsync",
        "ExecuteSqlInterpolated", "ExecuteSqlInterpolatedAsync", "BulkInsert", "BulkUpdate", "BulkDelete"
    };

    public string Id => RuleId;
    public string Name => "Persistence logic in API controller";
    public string Description =>
        "Controllers should delegate data access to services; avoid SaveChanges / raw SQL on DbContext inside controller actions (backend Rule 8).";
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
            if (!IsMvcControllerClass(cls))
                continue;

            foreach (var invocation in cls.DescendantNodes().OfType<InvocationExpressionSyntax>())
            {
                if (invocation.Expression is not MemberAccessExpressionSyntax ma)
                    continue;
                if (!PersistenceCalls.Contains(ma.Name.Identifier.Text))
                    continue;

                var containingMethod = invocation.Ancestors().OfType<MethodDeclarationSyntax>().FirstOrDefault();
                if (containingMethod == null || !containingMethod.Modifiers.Any(SyntaxKind.PublicKeyword))
                    continue;

                var loc = tree.GetLineSpan(invocation.Span);
                yield return new CheckResult(
                    RuleId,
                    $"Persistence call '{ma.Name.Identifier.Text}' appears inside controller '{cls.Identifier.Text}'. Move data access into an injected service.",
                    filePath,
                    loc.StartLinePosition.Line + 1,
                    loc.StartLinePosition.Line + 1,
                    loc.StartLinePosition.Character,
                    loc.EndLinePosition.Character);
            }
        }
    }

    private static bool IsMvcControllerClass(ClassDeclarationSyntax cls)
    {
        if (!cls.Modifiers.Any(SyntaxKind.PublicKeyword))
            return false;

        foreach (var bt in cls.BaseList?.Types ?? default)
        {
            var t = bt.Type.ToString();
            if (t.Contains("ControllerBase", StringComparison.Ordinal)
                || t.EndsWith("Controller", StringComparison.Ordinal))
                return true;
        }

        return false;
    }
}
