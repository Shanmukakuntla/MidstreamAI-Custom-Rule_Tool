using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CustomRuleChecker.Rules;

/// <summary>
/// Shared path diagnostics for MBA1017, MBA1033, MBA1034.
/// </summary>
internal static class PathRuleHelpers
{
    internal static readonly HashSet<string> FilePathMethods = new(StringComparer.Ordinal)
    {
        "ReadAllBytes", "ReadAllBytesAsync", "ReadAllLines", "ReadAllLinesAsync", "ReadAllText", "ReadAllTextAsync",
        "WriteAllBytes", "WriteAllBytesAsync", "WriteAllLines", "WriteAllLinesAsync", "WriteAllText", "WriteAllTextAsync",
        "AppendAllLines", "AppendAllLinesAsync", "AppendAllText", "AppendAllTextAsync",
        "Open", "OpenRead", "OpenWrite", "Create", "Delete", "Copy", "Move", "Replace", "Exists",
        "GetAttributes", "SetAttributes", "SetLastWriteTime", "SetLastWriteTimeUtc"
    };

    internal static readonly HashSet<string> DirectoryPathMethods = new(StringComparer.Ordinal)
    {
        "CreateDirectory", "Delete", "Exists", "GetFiles", "EnumerateFiles", "EnumerateDirectories",
        "GetDirectories", "GetFileSystemEntries", "Move"
    };

    internal static bool IsTestLikeFile(string filePath)
    {
        var name = Path.GetFileName(filePath);
        if (name.EndsWith("Tests.cs", StringComparison.OrdinalIgnoreCase))
            return true;

        var dir = filePath.Replace('\\', '/');
        return dir.Contains(".Tests/", StringComparison.OrdinalIgnoreCase)
            || dir.Contains("/Tests/", StringComparison.OrdinalIgnoreCase);
    }

    internal static CheckResult CreateResult(string ruleId, string filePath, FileLinePositionSpan loc, string message)
    {
        return new CheckResult(
            ruleId,
            message,
            filePath,
            loc.StartLinePosition.Line + 1,
            loc.EndLinePosition.Line + 1,
            loc.StartLinePosition.Character,
            loc.EndLinePosition.Character);
    }

    internal static bool LeadingLiteralPrefixLooksLikeUnc(InterpolatedStringExpressionSyntax interpolated)
    {
        var prefix = string.Empty;
        foreach (var part in interpolated.Contents)
        {
            if (part is InterpolatedStringTextSyntax txt)
                prefix += txt.TextToken.ValueText;
            else
                break;
        }

        return prefix.Length >= 2 && prefix[0] == '\\' && prefix[1] == '\\';
    }

    internal static bool IsDynamicPathCombine(InvocationExpressionSyntax invocation)
    {
        if (invocation.Expression is not MemberAccessExpressionSyntax ma)
            return false;

        if (!ma.Name.Identifier.Text.Equals("Combine", StringComparison.Ordinal))
            return false;

        if (!IsPathClassReceiver(ma.Expression))
            return false;

        if (invocation.ArgumentList.Arguments.Count == 0)
            return false;

        return invocation.ArgumentList.Arguments.Any(a => !IsStaticPathSegmentExpression(a.Expression));
    }

    private static bool IsStaticPathSegmentExpression(ExpressionSyntax expr) =>
        expr is LiteralExpressionSyntax;

    internal static bool IsPathClassReceiver(ExpressionSyntax expr)
    {
        return expr switch
        {
            IdentifierNameSyntax id => id.Identifier.Text.Equals("Path", StringComparison.Ordinal),
            QualifiedNameSyntax q =>
                q.Right is IdentifierNameSyntax r && r.Identifier.Text.Equals("Path", StringComparison.Ordinal),
            AliasQualifiedNameSyntax a => a.Name.Identifier.Text.Equals("Path", StringComparison.Ordinal),
            _ => false
        };
    }

    internal static bool TryGetFileOrDirectoryPathArgument(InvocationExpressionSyntax invocation, out ExpressionSyntax? pathArg)
    {
        pathArg = null;
        if (invocation.Expression is not MemberAccessExpressionSyntax ma)
            return false;

        var method = ma.Name.Identifier.Text;
        if (!IsFileOrDirectoryReceiver(ma.Expression, out var isFile))
            return false;

        var set = isFile ? FilePathMethods : DirectoryPathMethods;
        if (!set.Contains(method))
            return false;

        if (invocation.ArgumentList.Arguments.Count == 0)
            return false;

        pathArg = invocation.ArgumentList.Arguments[0].Expression;
        return true;
    }

    private static bool IsFileOrDirectoryReceiver(ExpressionSyntax expr, out bool isFile)
    {
        isFile = false;
        switch (expr)
        {
            case IdentifierNameSyntax id:
                if (id.Identifier.Text.Equals("File", StringComparison.Ordinal)) { isFile = true; return true; }
                if (id.Identifier.Text.Equals("Directory", StringComparison.Ordinal)) { isFile = false; return true; }
                return false;
            case QualifiedNameSyntax q when q.Right is IdentifierNameSyntax r:
                if (r.Identifier.Text.Equals("File", StringComparison.Ordinal)) { isFile = true; return true; }
                if (r.Identifier.Text.Equals("Directory", StringComparison.Ordinal)) { isFile = false; return true; }
                return false;
            default:
                return false;
        }
    }
}
