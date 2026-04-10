namespace CustomRuleChecker_Frontend.Rules;

internal static class FrontendRuleHelpers
{
    internal static readonly HashSet<string> ScriptExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".ts", ".tsx", ".js", ".jsx", ".mjs", ".cjs"
    };

    /// <summary>Script plus HTML for inline client rules.</summary>
    internal static readonly HashSet<string> ScriptAndMarkupExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".ts", ".tsx", ".js", ".jsx", ".mjs", ".cjs", ".html", ".htm"
    };

    internal static bool IsTestLikeFile(string filePath)
    {
        var name = Path.GetFileName(filePath);
        if (name.Contains(".test.", StringComparison.OrdinalIgnoreCase)
            || name.Contains(".spec.", StringComparison.OrdinalIgnoreCase)
            || name.Contains(".mock.", StringComparison.OrdinalIgnoreCase)
            || name.Contains(".stories.", StringComparison.OrdinalIgnoreCase))
            return true;

        foreach (var suf in new[] { "-test.ts", "-test.tsx", "-test.js", "-test.jsx", "-test.mjs", "-test.cjs" })
        {
            if (name.EndsWith(suf, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        var dir = filePath.Replace('\\', '/');
        return dir.Contains("/__tests__/", StringComparison.OrdinalIgnoreCase)
            || dir.Contains("/__mocks__/", StringComparison.OrdinalIgnoreCase)
            || dir.Contains("/tests/", StringComparison.OrdinalIgnoreCase)
            || dir.Contains("/e2e/", StringComparison.OrdinalIgnoreCase)
            || dir.Contains("/cypress/", StringComparison.OrdinalIgnoreCase)
            || dir.Contains("/playwright/", StringComparison.OrdinalIgnoreCase)
            || dir.Contains(".Tests/", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Script/markup files: skip tests and Storybook stories (business / production sources only).</summary>
    internal static bool ShouldScanScriptOrMarkupFile(string filePath) => !IsTestLikeFile(filePath);

    /// <summary>JSON files: always skip <c>package.json</c> (manifest, not app code) and test fixtures.</summary>
    internal static bool ShouldScanJsonFile(string filePath)
    {
        if (IsTestLikeFile(filePath))
            return false;
        if (Path.GetFileName(filePath).Equals("package.json", StringComparison.OrdinalIgnoreCase))
            return false;
        return true;
    }

    internal static (int Line, int Column) GetLineAndColumn(string text, int index)
    {
        if (index <= 0)
            return (1, 0);

        var line = 1;
        var lineStart = 0;
        for (var i = 0; i < index && i < text.Length; i++)
        {
            if (text[i] == '\n')
            {
                line++;
                lineStart = i + 1;
            }
        }

        return (line, index - lineStart);
    }

    internal static (int EndLine, int EndColumn) GetEndLineColumn(string text, int endIndex)
    {
        var (l, c) = GetLineAndColumn(text, endIndex);
        return (l, c);
    }

    internal static CheckResult ResultAt(string ruleId, string message, string filePath, string text, int startIndex, int endIndex)
    {
        var (sl, sc) = GetLineAndColumn(text, startIndex);
        var (el, ec) = GetLineAndColumn(text, endIndex);
        return new CheckResult(ruleId, message, filePath, sl, el, sc, ec);
    }

    /// <summary>File name segment with short extension (e.g. foo.json), similar to C# magic path heuristic.</summary>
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

    internal static bool ContainsLoggingToken(ReadOnlySpan<char> span)
    {
        var s = span.ToString();
        return s.Contains("console.error", StringComparison.Ordinal)
            || s.Contains("console.warn", StringComparison.Ordinal)
            || s.Contains("logger.", StringComparison.Ordinal)
            || s.Contains("logError", StringComparison.Ordinal)
            || s.Contains("log.error", StringComparison.Ordinal)
            || s.Contains("log.warn", StringComparison.Ordinal)
            || s.Contains("LogError", StringComparison.Ordinal)
            || s.Contains("LogWarning", StringComparison.Ordinal)
            || s.Contains(".fatal(", StringComparison.Ordinal)
            || s.Contains(".Fatal(", StringComparison.Ordinal);
    }

    /// <summary>Optional binding: <c>catch { ... }</c> starting at catch keyword.</summary>
    internal static string? TryGetOptionalCatchBlockBody(string source, int catchIndex)
    {
        var len = source.Length;
        var i = catchIndex;
        while (i < len && source[i] != '{')
        {
            if (source[i] == '(') return null; // declaration form
            i++;
        }
        if (i >= len || source[i] != '{') return null;
        var bodyStart = i + 1;
        var depth = 1;
        i++;
        while (i < len && depth > 0)
        {
            if (source[i] == '{') depth++;
            else if (source[i] == '}') depth--;
            i++;
        }
        if (depth != 0) return null;
        return source.Substring(bodyStart, i - 1 - bodyStart);
    }

    /// <summary>Extract catch ( ...) { body } starting at catch keyword index; returns null if not matched.</summary>
    internal static string? TryGetCatchBlockBody(string source, int catchIndex)
    {
        var len = source.Length;
        var i = catchIndex;
        while (i < len && source[i] != '(')
            i++;
        if (i >= len) return null;
        var depth = 1;
        i++;
        while (i < len && depth > 0)
        {
            if (source[i] == '(') depth++;
            else if (source[i] == ')') depth--;
            i++;
        }
        while (i < len && char.IsWhiteSpace(source[i]))
            i++;
        if (i >= len || source[i] != '{') return null;
        var bodyStart = i + 1;
        depth = 1;
        i++;
        while (i < len && depth > 0)
        {
            if (source[i] == '{') depth++;
            else if (source[i] == '}') depth--;
            i++;
        }
        if (depth != 0) return null;
        return source.Substring(bodyStart, i - 1 - bodyStart);
    }

}
