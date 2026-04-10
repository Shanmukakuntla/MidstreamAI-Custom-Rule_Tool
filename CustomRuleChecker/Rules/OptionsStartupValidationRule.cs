using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CustomRuleChecker.Rules;

/// <summary>
/// MBA1021 — Configuration validation at startup (ACTION-13).
/// When options are bound with <c>BindConfiguration</c>, the fluent chain should include
/// <c>ValidateDataAnnotations</c> and <c>ValidateOnStart</c> so invalid configuration fails fast.
/// Strongly-typed options with [Required] / [RegularExpression] live in the bound class — enforce via annotations + this pattern.
/// Interface segregation for large services is architectural guidance (see rule description); not detected here.
/// </summary>
public class OptionsStartupValidationRule : IRule
{
    private const string RuleId = "MBA1021";

    public string Id => RuleId;
    public string Name => "Options BindConfiguration without ValidateDataAnnotations / ValidateOnStart";
    public string Description =>
        "Register strongly-typed options with services.AddOptions<T>().BindConfiguration(\"Section\").ValidateDataAnnotations().ValidateOnStart() " +
        "so misconfiguration is caught at startup. Use data annotations ([Required], [RegularExpression], range, etc.) on the options class. " +
        "Split oversized service interfaces into focused abstractions (interface segregation) when a type does too much — review manually.";

    public string Type => "CODE_SMELL";
    public string Severity => "MAJOR";

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (IsTestLikeFile(filePath))
            yield break;

        var tree = CSharpSyntaxTree.ParseText(sourceCode);
        var root = tree.GetRoot();

        var reportedRoots = new HashSet<SyntaxNode>(SyntaxNodeComparer.Instance);

        foreach (var invocation in root.DescendantNodes().OfType<InvocationExpressionSyntax>())
        {
            if (!IsBindConfigurationInvocation(invocation))
                continue;

            var fullExpr = GetContainingFullExpression(invocation);
            if (fullExpr == null)
                continue;

            if (!reportedRoots.Add(fullExpr))
                continue;

            var names = CollectMemberInvocationNames(fullExpr);
            if (!names.Contains("BindConfiguration"))
                continue;

            var hasValidateAnnotations = names.Contains("ValidateDataAnnotations");
            var hasValidateOnStart = names.Contains("ValidateOnStart");

            if (hasValidateAnnotations && hasValidateOnStart)
                continue;

            var loc = tree.GetLineSpan(invocation.Span);
            var missing = new List<string>();
            if (!hasValidateAnnotations)
                missing.Add("ValidateDataAnnotations()");
            if (!hasValidateOnStart)
                missing.Add("ValidateOnStart()");

            yield return new CheckResult(
                RuleId,
                $"BindConfiguration is used without {string.Join(" and ", missing)} on the same expression chain — invalid config may only fail at runtime. " +
                "Add both after BindConfiguration; use data annotations on the options class. " +
                "(Split-chains across statements are not matched; prefer one fluent chain.)",
                filePath,
                loc.StartLinePosition.Line + 1,
                loc.StartLinePosition.Line + 1,
                loc.StartLinePosition.Character,
                loc.EndLinePosition.Character);
        }

        // IConfiguration.GetSection(...).Bind(instance) — manual bind without Options validation pipeline (common when not using AddOptions).
        foreach (var invocation in root.DescendantNodes().OfType<InvocationExpressionSyntax>())
        {
            if (!IsGetSectionBindInvocation(invocation))
                continue;

            var loc = tree.GetLineSpan(invocation.Span);
            yield return new CheckResult(
                RuleId,
                "GetSection(...).Bind(...) loads configuration into an object without ValidateDataAnnotations/ValidateOnStart. Prefer services.AddOptions<T>().BindConfiguration(section).ValidateDataAnnotations().ValidateOnStart() (or validate after Bind) so bad config fails at startup (ACTION-13).",
                filePath,
                loc.StartLinePosition.Line + 1,
                loc.StartLinePosition.Line + 1,
                loc.StartLinePosition.Character,
                loc.EndLinePosition.Character);
        }
    }

    /// <summary>Matches <c>configuration.GetSection(...).Bind(...)</c> (including IConfiguration extension methods).</summary>
    private static bool IsGetSectionBindInvocation(InvocationExpressionSyntax invocation)
    {
        if (invocation.Expression is not MemberAccessExpressionSyntax { Name.Identifier.Text: "Bind" } bindAccess)
            return false;

        if (bindAccess.Expression is not InvocationExpressionSyntax getSectionCall)
            return false;

        if (getSectionCall.Expression is not MemberAccessExpressionSyntax getAccess)
            return false;

        return getAccess.Name.Identifier.Text.Equals("GetSection", StringComparison.Ordinal);
    }

    private static bool IsBindConfigurationInvocation(InvocationExpressionSyntax invocation)
    {
        return invocation.Expression is MemberAccessExpressionSyntax m
            && m.Name.Identifier.Text.Equals("BindConfiguration", StringComparison.Ordinal);
    }

    /// <summary>Statement / return / initializer / expression-bodied root that contains the full fluent chain.</summary>
    private static ExpressionSyntax? GetContainingFullExpression(InvocationExpressionSyntax invocation)
    {
        var ret = invocation.Ancestors().OfType<ReturnStatementSyntax>().FirstOrDefault()?.Expression;
        if (ret != null)
            return ret;

        var stmt = invocation.Ancestors().OfType<ExpressionStatementSyntax>().FirstOrDefault()?.Expression;
        if (stmt != null)
            return stmt;

        return invocation.Ancestors().OfType<EqualsValueClauseSyntax>().FirstOrDefault()?.Value
            ?? invocation.Ancestors().OfType<ArrowExpressionClauseSyntax>().FirstOrDefault()?.Expression;
    }

    private static HashSet<string> CollectMemberInvocationNames(ExpressionSyntax root)
    {
        var set = new HashSet<string>(StringComparer.Ordinal);
        foreach (var node in root.DescendantNodesAndSelf())
        {
            if (node is not InvocationExpressionSyntax call)
                continue;

            if (call.Expression is MemberAccessExpressionSyntax m)
                set.Add(m.Name.Identifier.Text);
        }

        return set;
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

    /// <summary>Avoid reporting the same fluent chain twice when multiple BindConfiguration nodes exist (should not happen).</summary>
    private sealed class SyntaxNodeComparer : IEqualityComparer<SyntaxNode>
    {
        public static readonly SyntaxNodeComparer Instance = new();

        public bool Equals(SyntaxNode? x, SyntaxNode? y)
        {
            if (ReferenceEquals(x, y))
                return true;
            if (x is null || y is null)
                return false;
            return x.FullSpan.Equals(y.FullSpan);
        }

        public int GetHashCode(SyntaxNode obj) => obj.FullSpan.GetHashCode();
    }
}
