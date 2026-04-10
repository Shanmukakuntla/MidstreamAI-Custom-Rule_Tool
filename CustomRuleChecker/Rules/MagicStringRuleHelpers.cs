using System.Globalization;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CustomRuleChecker.Rules;

/// <summary>
/// Shared detection helpers for magic literal rules (MBA1007, MBA1035–MBA1037).
/// </summary>
internal static class MagicStringRuleHelpers
{
    internal static readonly HashSet<string> ConfigMethods = new(StringComparer.Ordinal)
    {
        "GetSection", "GetValue", "GetConnectionString", "GetRequiredSection"
    };

    internal static readonly HashSet<string> LogMethods = new(StringComparer.Ordinal)
    {
        "LogTrace", "LogDebug", "LogInformation", "LogWarning", "LogError", "LogCritical",
        "Trace", "Debug", "Information", "Warning", "Error", "Critical", "Fatal",
        "BeginScope"
    };

    internal static readonly HashSet<string> FileSystemFirstPathMethods = new(StringComparer.Ordinal)
    {
        "Exists", "Open", "OpenRead", "OpenWrite", "WriteAllText", "ReadAllText",
        "ReadAllBytes", "WriteAllBytes", "Copy", "Move", "Delete", "Create", "CreateDirectory"
    };

    internal static readonly HashSet<string> ExemptNumericInvocationMethods = new(StringComparer.Ordinal)
    {
        "Take", "Skip", "ElementAt", "ElementAtOrDefault", "ToString", "GetHashCode",
        "Substring", "PadLeft", "PadRight", "IndexOf", "LastIndexOf"
    };

    internal static bool IsTestFile(string filePath)
    {
        var name = Path.GetFileName(filePath);
        if (name.EndsWith("Tests.cs", StringComparison.OrdinalIgnoreCase))
            return true;

        var dir = filePath.Replace('\\', '/');
        return dir.Contains(".Tests/", StringComparison.OrdinalIgnoreCase)
            || dir.Contains("/Tests/", StringComparison.OrdinalIgnoreCase);
    }

    internal static bool IsInsideConstDeclaration(SyntaxNode node)
    {
        for (var n = node; n != null; n = n.Parent)
        {
            if (n is FieldDeclarationSyntax f && f.Modifiers.Any(SyntaxKind.ConstKeyword))
                return true;
            if (n is LocalDeclarationStatementSyntax l && l.Modifiers.Any(SyntaxKind.ConstKeyword))
                return true;
        }

        return false;
    }

    internal static bool IsPathCombineOrJoinFileSegment(LiteralExpressionSyntax literal)
    {
        if (!LooksLikeFileNameOrPathWithExtension(literal.Token.ValueText))
            return false;

        if (literal.Parent is not ArgumentSyntax arg)
            return false;

        if (arg.Parent is not ArgumentListSyntax argList)
            return false;

        if (argList.Parent is not InvocationExpressionSyntax invocation)
            return false;

        var methodName = GetInvocationMethodName(invocation);
        if (methodName is not ("Combine" or "Join"))
            return false;

        if (invocation.Expression is not MemberAccessExpressionSyntax member)
            return false;

        return IsPathStaticReceiver(member.Expression);
    }

    internal static bool IsFileOrDirectoryFirstPathLiteral(LiteralExpressionSyntax literal)
    {
        if (!LooksLikeFileNameOrPathWithExtension(literal.Token.ValueText))
            return false;

        if (literal.Parent is not ArgumentSyntax arg)
            return false;

        if (arg.Parent is not ArgumentListSyntax argList)
            return false;

        if (argList.Arguments.Count == 0 || argList.Arguments[0] != arg)
            return false;

        if (argList.Parent is not InvocationExpressionSyntax invocation)
            return false;

        var methodName = GetInvocationMethodName(invocation);
        if (methodName == null || !FileSystemFirstPathMethods.Contains(methodName))
            return false;

        if (invocation.Expression is not MemberAccessExpressionSyntax member)
            return false;

        return IsFileOrDirectoryStaticReceiver(member.Expression);
    }

    internal static bool LooksLikeFileNameOrPathWithExtension(string value)
    {
        if (string.IsNullOrEmpty(value) || value.Length < 4)
            return false;

        var segment = value.Replace('\\', '/').Split('/').Last();
        var dot = segment.LastIndexOf('.');
        if (dot <= 0 || dot >= segment.Length - 1)
            return false;

        return segment.Length - dot <= 8;
    }

    internal static bool IsPathStaticReceiver(ExpressionSyntax expr)
    {
        var t = expr.ToString();
        if (t.Equals("Path", StringComparison.Ordinal))
            return true;
        if (t.Equals("System.IO.Path", StringComparison.Ordinal))
            return true;
        return t.EndsWith(".Path", StringComparison.Ordinal) || t.EndsWith("::Path", StringComparison.Ordinal);
    }

    internal static bool IsFileOrDirectoryStaticReceiver(ExpressionSyntax expr)
    {
        var t = expr.ToString();
        return t is "File" or "Directory" or "System.IO.File" or "System.IO.Directory"
            || t.EndsWith(".File", StringComparison.Ordinal)
            || t.EndsWith(".Directory", StringComparison.Ordinal);
    }

    internal static string? GetInvocationMethodName(InvocationExpressionSyntax invocation)
    {
        return invocation.Expression switch
        {
            MemberAccessExpressionSyntax m => m.Name.Identifier.Text,
            IdentifierNameSyntax i => i.Identifier.Text,
            _ => null
        };
    }

    internal static bool IsIndexerKey(LiteralExpressionSyntax literal)
    {
        return literal.Parent is BracketedArgumentListSyntax
            or ArgumentSyntax { Parent: BracketedArgumentListSyntax };
    }

    internal static bool IsConfigMethodArg(LiteralExpressionSyntax literal)
    {
        if (literal.Parent is not ArgumentSyntax argNode)
            return false;

        if (argNode.Parent is not ArgumentListSyntax argList)
            return false;

        if (argList.Parent is not InvocationExpressionSyntax invocation)
            return false;

        if (argList.Arguments.FirstOrDefault() != argNode)
            return false;

        var methodName = GetInvocationMethodName(invocation);
        return methodName != null && ConfigMethods.Contains(methodName);
    }

    internal static bool IsInsideLogCall(SyntaxNode node)
    {
        var ancestor = node.Parent;
        while (ancestor != null)
        {
            if (ancestor is InvocationExpressionSyntax invocation)
            {
                var methodName = GetInvocationMethodName(invocation);
                if (methodName != null && LogMethods.Contains(methodName))
                    return true;
            }

            if (ancestor is StatementSyntax)
                break;

            ancestor = ancestor.Parent;
        }

        return false;
    }

    internal static bool IsInsideAttribute(SyntaxNode node)
    {
        var ancestor = node.Parent;
        while (ancestor != null)
        {
            if (ancestor is AttributeSyntax)
                return true;

            if (ancestor is StatementSyntax)
                break;

            ancestor = ancestor.Parent;
        }

        return false;
    }

    internal static bool IsInsideNameOf(SyntaxNode node)
    {
        var ancestor = node.Parent;
        while (ancestor != null)
        {
            if (ancestor is InvocationExpressionSyntax { Expression: IdentifierNameSyntax { Identifier.Text: "nameof" } })
                return true;

            if (ancestor is StatementSyntax)
                break;

            ancestor = ancestor.Parent;
        }

        return false;
    }

    internal static CheckResult CreateStringResult(string ruleId, string filePath, FileLinePositionSpan loc, string value, string context)
    {
        var line = loc.StartLinePosition.Line + 1;
        var col = loc.StartLinePosition.Character;
        return new CheckResult(
            ruleId,
            $"Magic string \"{value}\" used as {context}. Define a constant (e.g. in AppConstants) or configuration and reference it here.",
            filePath,
            line, line,
            col, col + value.Length + 2);
    }

    internal static CheckResult CreatePathSegmentResult(string ruleId, string filePath, FileLinePositionSpan loc, string value)
    {
        var line = loc.StartLinePosition.Line + 1;
        var col = loc.StartLinePosition.Character;
        return new CheckResult(
            ruleId,
            $"Path or filename literal \"{value}\" — centralize in AppConstants.FileNames / path helpers (or configuration) instead of inline strings.",
            filePath,
            line, line,
            col, col + value.Length + 2);
    }

    internal static bool TryGetIntValue(LiteralExpressionSyntax literal, out int value)
    {
        value = 0;
        if (literal.Kind() != SyntaxKind.NumericLiteralExpression)
            return false;

        switch (literal.Token.Value)
        {
            case int i:
                value = i;
                return true;
            case uint ui:
                if (ui > int.MaxValue)
                    return false;
                value = (int)ui;
                return true;
            case long l:
                if (l < int.MinValue || l > int.MaxValue)
                    return false;
                value = (int)l;
                return true;
            case byte b:
                value = b;
                return true;
            case short s:
                value = s;
                return true;
            default:
                return false;
        }
    }

    internal static bool LooksLikeRowColumnOffsetApi(string methodName)
    {
        return methodName.Contains("Row", StringComparison.OrdinalIgnoreCase)
            || methodName.Contains("Column", StringComparison.OrdinalIgnoreCase)
            || methodName.Contains("Offset", StringComparison.OrdinalIgnoreCase);
    }

    internal static CheckResult CreateNumericResult(string ruleId, string filePath, FileLinePositionSpan loc, int value, string methodName)
    {
        var line = loc.StartLinePosition.Line + 1;
        var col = loc.StartLinePosition.Character;
        var text = value.ToString(CultureInfo.InvariantCulture);
        var endCol = col + text.Length;
        return new CheckResult(
            ruleId,
            $"Magic number {value} passed to '{methodName}(...)'. Use a named constant (e.g. Excel data start row, business code) or configuration-driven rules.",
            filePath,
            line, line,
            col, endCol);
    }
}
