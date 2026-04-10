using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CustomRuleChecker.Rules;

/// <summary>
/// MBA1003 — Catch blocks that hide failures: bare <c>catch { }</c> (no variable) or
/// <c>catch (Exception)</c> / <c>catch (System.Exception)</c> whose body has no logging.
/// Prefer typed catches (IOException, UnauthorizedAccessException, SecurityException) when behavior differs,
/// log at Warning+, and use nested try-catch for cleanup so cleanup errors do not mask the original.
/// </summary>
public class BroadCatchRule : IRule
{
    public string Id => "MBA1003";
    public string Name => "Broad or bare catch swallows exceptions";
    public string Description =>
        "Bare catch { } or catch (Exception) without logging hides failures including IOException, " +
        "UnauthorizedAccessException, and SecurityException. Log the exception, use specific types where appropriate, " +
        "and isolate cleanup in nested try-catch.";
    public string Type => "BUG";
    public string Severity => "CRITICAL";

    private static readonly string[] LogTokens =
    [
        "_logger", "logger", "LogError", "LogWarning", "LogCritical",
        ".Error(", ".Fatal(", ".Warn("
    ];

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        var tree = CSharpSyntaxTree.ParseText(sourceCode);
        var root = tree.GetRoot();

        foreach (var catchClause in root.DescendantNodes().OfType<CatchClauseSyntax>())
        {
            if (!IsBroadOrBareCatch(catchClause))
                continue;

            if (HasLoggingCall(catchClause.Block))
                continue;

            var loc = tree.GetLineSpan(catchClause.Span);
            yield return new CheckResult(
                Id,
                BuildMessage(catchClause),
                filePath,
                loc.StartLinePosition.Line + 1,
                loc.EndLinePosition.Line + 1,
                loc.StartLinePosition.Character,
                loc.EndLinePosition.Character);
        }
    }

    private static bool IsBroadOrBareCatch(CatchClauseSyntax catchClause)
    {
        if (catchClause.Declaration == null)
            return true;

        var typeName = catchClause.Declaration.Type.ToString();
        return typeName is "Exception" or "System.Exception";
    }

    private static bool HasLoggingCall(BlockSyntax? block)
    {
        if (block == null)
            return false;

        var blockText = block.ToString();
        return LogTokens.Any(token => blockText.Contains(token, StringComparison.Ordinal));
    }

    private static string BuildMessage(CatchClauseSyntax catchClause)
    {
        if (catchClause.Declaration == null)
        {
            return "Bare catch { } has no exception to log or inspect — replace with catch (Exception ex) (or more specific types: IOException, UnauthorizedAccessException, SecurityException) and log at Warning+. " +
                   "If this block runs cleanup (e.g. File.Delete), wrap cleanup in a nested try-catch so it does not mask the original error.";
        }

        return $"catch ({catchClause.Declaration.Type}) without logging hides failures — log the exception at Warning+ or catch more specific types when behavior should differ.";
    }
}
