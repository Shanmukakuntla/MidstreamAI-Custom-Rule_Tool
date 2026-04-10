using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CustomRuleChecker.Rules;

/// <summary>
/// MBA1016 — Same method name and arity appears on multiple types (likely copy-pasted helpers).
/// Cross-file analysis; suggests extracting shared utilities / facades to fix bugs once.
/// Per-file <see cref="IRule.Check"/> returns nothing — use <see cref="AnalyzeGlobal"/> from the host.
/// </summary>
public class DuplicateMethodAcrossTypesRule : IRule
{
    private const string RuleId = "MBA1016";

    /// <summary>Ignore very short names that collide often (Get, Run, etc.).</summary>
    private const int MinMethodNameLength = 6;

    public string Id => RuleId;
    public string Name => "Duplicate method signature across types (DRY)";
    public string Description =>
        "The same method name and parameter count in multiple types often means duplicated logic. " +
        "Extract shared helpers, consolidate formatters, and centralize layout/constants so fixes apply in one place.";
    public string Type => "CODE_SMELL";
    public string Severity => "MAJOR";

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode) =>
        Array.Empty<CheckResult>();

    /// <summary>Analyze the whole scan set; call once after loading all sources.</summary>
    public static IEnumerable<CheckResult> AnalyzeGlobal(IReadOnlyList<(string FilePath, string SourceCode)> files)
    {
        var methods = new List<MethodSig>();

        foreach (var (filePath, sourceCode) in files)
        {
            if (IsTestLikeFile(filePath))
                continue;

            SyntaxTree tree;
            try
            {
                tree = CSharpSyntaxTree.ParseText(sourceCode);
            }
            catch
            {
                continue;
            }

            var root = tree.GetRoot();
            foreach (var method in root.DescendantNodes().OfType<MethodDeclarationSyntax>())
            {
                if (!ShouldConsiderMethod(method))
                    continue;

                var name = method.Identifier.Text;
                if (name.Length < MinMethodNameLength || IgnoredMethodNames.Contains(name))
                    continue;

                var arity = method.ParameterList.Parameters.Count;
                var typeDisplay = GetContainingTypeDisplayName(method);
                var loc = tree.GetLineSpan(method.Identifier.Span);

                methods.Add(new MethodSig(
                    Key: (name, arity),
                    FilePath: filePath,
                    TypeDisplay: typeDisplay,
                    Line: loc.StartLinePosition.Line + 1,
                    StartCol: loc.StartLinePosition.Character,
                    EndCol: loc.EndLinePosition.Character));
            }
        }

        var groups = methods.GroupBy(m => m.Key).Where(g => g.Select(x => (x.FilePath, x.TypeDisplay)).Distinct().Count() >= 2);

        foreach (var group in groups)
        {
            var (methodName, arity) = group.Key;
            foreach (var m in group)
            {
                yield return new CheckResult(
                    RuleId,
                    $"Method '{methodName}' with {arity} parameter(s) appears on multiple types (e.g. '{m.TypeDisplay}') — consider extracting a shared helper or delegating to one implementation to avoid duplicate fixes.",
                    m.FilePath,
                    m.Line,
                    m.Line,
                    m.StartCol,
                    m.EndCol);
            }
        }
    }

    private static bool ShouldConsiderMethod(MethodDeclarationSyntax method)
    {
        if (method.Parent is not TypeDeclarationSyntax)
            return false;

        if (method.Modifiers.Any(SyntaxKind.OverrideKeyword) || method.Modifiers.Any(SyntaxKind.ExternKeyword))
            return false;

        // Private / internal / protected helpers are the usual copy-paste duplicates; public surface is noisier.
        return method.Modifiers.Any(SyntaxKind.PrivateKeyword)
            || method.Modifiers.Any(SyntaxKind.InternalKeyword)
            || method.Modifiers.Any(SyntaxKind.ProtectedKeyword);
    }

    private static string GetContainingTypeDisplayName(MethodDeclarationSyntax method)
    {
        var parts = new List<string>();
        for (var n = method.Parent; n != null; n = n.Parent)
        {
            switch (n)
            {
                case ClassDeclarationSyntax c:
                    parts.Insert(0, c.Identifier.Text);
                    break;
                case StructDeclarationSyntax s:
                    parts.Insert(0, s.Identifier.Text);
                    break;
                case RecordDeclarationSyntax r:
                    parts.Insert(0, r.Identifier.Text);
                    break;
            }
        }

        return parts.Count > 0 ? string.Join(".", parts) : "?";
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

    private static readonly HashSet<string> IgnoredMethodNames = new(StringComparer.OrdinalIgnoreCase)
    {
        "Dispose", "DisposeAsync", "Equals", "GetHashCode", "ToString", "GetType", "Finalize",
        "MemberwiseClone", "CompareTo", "Compare", "Main", "Configure", "Invoke", "ExecuteAsync",
        "GetEnumerator", "MoveNext", "Deconstruct", "Clone", "DeepClone"
    };

    private readonly record struct MethodSig(
        (string Name, int Arity) Key,
        string FilePath,
        string TypeDisplay,
        int Line,
        int StartCol,
        int EndCol);
}
