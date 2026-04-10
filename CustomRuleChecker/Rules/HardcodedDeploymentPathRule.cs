using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CustomRuleChecker.Rules;

/// <summary>
/// MBA1028 — Hardcoded deployment / config directory paths (ACTION-18).
/// Flags string literals that look like fixed machine paths. Prefer configuration,
/// environment variables, or deployment-specific settings. ACLs on deployment folders
/// (service account only) must be enforced outside the analyzer — verify in deployment docs.
/// </summary>
public class HardcodedDeploymentPathRule : IRule
{
    private const string RuleId = "MBA1028";

    private static readonly string[] PathFragments =
    [
        @"C:\PipelineManager",
        @"PipelineManager\ManualConfigProcessor",
        @"PipelineManager/ManualConfigProcessor",
    ];

    public string Id => RuleId;
    public string Name => "Hardcoded deployment or pipeline manager path";
    public string Description =>
        "Avoid embedding fixed deployment paths in source; bind from configuration or environment. " +
        "Ensure deployment directories use restrictive ACLs (e.g. service account only) as part of deployment — not verifiable by static analysis.";

    public string Type => "CODE_SMELL";
    public string Severity => "MINOR";

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (IsTestLikeFile(filePath))
            yield break;

        var tree = CSharpSyntaxTree.ParseText(sourceCode);
        var root = tree.GetRoot();

        foreach (var literal in root.DescendantNodes().OfType<LiteralExpressionSyntax>())
        {
            if (!literal.IsKind(SyntaxKind.StringLiteralExpression))
                continue;

            var text = literal.Token.ValueText;
            if (text.Length < 12)
                continue;

            if (!MatchesDeploymentFragment(text))
                continue;

            var loc = tree.GetLineSpan(literal.Span);
            yield return new CheckResult(
                RuleId,
                "String literal looks like a fixed deployment path — move to configuration or environment settings (ACTION-18).",
                filePath,
                loc.StartLinePosition.Line + 1,
                loc.StartLinePosition.Line + 1,
                loc.StartLinePosition.Character,
                loc.EndLinePosition.Character);
        }
    }

    private static bool MatchesDeploymentFragment(string text)
    {
        foreach (var fragment in PathFragments)
        {
            if (text.Contains(fragment, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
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
