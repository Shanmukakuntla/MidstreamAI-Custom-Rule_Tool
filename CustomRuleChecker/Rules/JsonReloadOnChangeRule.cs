using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CustomRuleChecker.Rules;

/// <summary>
/// MBA1027 — AddJsonFile reloadOnChange for batch / fixed-config workloads (ACTION-18).
/// Flags explicit reloadOnChange: true (or the 3-arg overload with true) so teams can set false
/// when configuration is not expected to change during a single process run.
/// </summary>
public class JsonReloadOnChangeRule : IRule
{
    private const string RuleId = "MBA1027";

    public string Id => RuleId;
    public string Name => "AddJsonFile with reloadOnChange enabled";
    public string Description =>
        "For batch jobs or services that read config once per run, set reloadOnChange: false on AddJsonFile " +
        "to avoid unnecessary file watchers. Keep reloadOnChange: true only when hot-reload is required.";

    public string Type => "CODE_SMELL";
    public string Severity => "MINOR";

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (IsTestLikeFile(filePath))
            yield break;

        var tree = CSharpSyntaxTree.ParseText(sourceCode);
        var root = tree.GetRoot();

        foreach (var invocation in root.DescendantNodes().OfType<InvocationExpressionSyntax>())
        {
            if (invocation.Expression is not MemberAccessExpressionSyntax member)
                continue;

            if (!member.Name.Identifier.Text.Equals("AddJsonFile", StringComparison.Ordinal))
                continue;

            if (!HasExplicitReloadOnChangeTrue(invocation))
                continue;

            var loc = tree.GetLineSpan(invocation.Span);
            yield return new CheckResult(
                RuleId,
                "AddJsonFile explicitly sets reloadOnChange to true — for batch or one-shot configuration, consider reloadOnChange: false (ACTION-18).",
                filePath,
                loc.StartLinePosition.Line + 1,
                loc.StartLinePosition.Line + 1,
                loc.StartLinePosition.Character,
                loc.EndLinePosition.Character);
        }
    }

    private static bool HasExplicitReloadOnChangeTrue(InvocationExpressionSyntax invocation)
    {
        if (invocation.ArgumentList == null)
            return false;

        foreach (var arg in invocation.ArgumentList.Arguments)
        {
            if (arg.NameColon?.Name.Identifier.Text.Equals("reloadOnChange", StringComparison.Ordinal) == true)
            {
                if (arg.Expression is LiteralExpressionSyntax lit && lit.Token.IsKind(SyntaxKind.TrueKeyword))
                    return true;
            }
        }

        var args = invocation.ArgumentList.Arguments;
        if (args.Count >= 3
            && args[2].Expression is LiteralExpressionSyntax third
            && third.Token.IsKind(SyntaxKind.TrueKeyword))
            return true;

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
