using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CustomRuleChecker.Rules;

/// <summary>
/// MBA1019 — Parameters that are never read (semantic analysis). Generic; remove dead parameters,
/// refactor callers, or use discard '_' where the signature is fixed by an interface.
/// </summary>
public class UnusedParameterRule : IRule
{
    private const string RuleId = "MBA1019";

    public string Id => RuleId;
    public string Name => "Unused parameter";
    public string Description =>
        "Unused parameters add noise and may indicate dead API surface. Remove them, use discard '_' where required, or pass values through explicitly.";
    public string Type => "CODE_SMELL";
    public string Severity => "MINOR";

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (IsTestLikeFile(filePath))
            yield break;

        var tree = CSharpSyntaxTree.ParseText(sourceCode);
        var model = TryCreateSemanticModel(tree);
        if (model == null)
            yield break;

        var root = tree.GetRoot();

        foreach (var method in root.DescendantNodes().OfType<MethodDeclarationSyntax>())
        {
            if (method.Parent is InterfaceDeclarationSyntax)
                continue;
            if (method.Modifiers.Any(SyntaxKind.PartialKeyword) && method.Body == null && method.ExpressionBody == null)
                continue;
            if (method.Modifiers.Any(SyntaxKind.ExternKeyword))
                continue;

            foreach (var r in CheckParameters(filePath, method.ParameterList, method.Body as SyntaxNode ?? method.ExpressionBody, model))
                yield return r;
        }

        foreach (var ctor in root.DescendantNodes().OfType<ConstructorDeclarationSyntax>())
        {
            foreach (var r in CheckParameters(filePath, ctor.ParameterList, ctor.Body, model))
                yield return r;
        }

        foreach (var localFn in root.DescendantNodes().OfType<LocalFunctionStatementSyntax>())
        {
            foreach (var r in CheckParameters(filePath, localFn.ParameterList, localFn.Body as SyntaxNode ?? localFn.ExpressionBody, model))
                yield return r;
        }

        foreach (var classDecl in root.DescendantNodes().OfType<ClassDeclarationSyntax>())
        {
            if (classDecl.ParameterList == null)
                continue;

            foreach (var r in CheckParameters(filePath, classDecl.ParameterList, classDecl, model))
                yield return r;
        }

        foreach (var recordDecl in root.DescendantNodes().OfType<RecordDeclarationSyntax>())
        {
            if (recordDecl.ParameterList == null)
                continue;

            foreach (var r in CheckParameters(filePath, recordDecl.ParameterList, recordDecl, model))
                yield return r;
        }
    }

    private static IEnumerable<CheckResult> CheckParameters(
        string filePath,
        ParameterListSyntax parameterList,
        SyntaxNode? body,
        SemanticModel model)
    {
        if (body == null)
            yield break;

        foreach (var param in parameterList.Parameters)
        {
            foreach (var r in AnalyzeParameter(filePath, param, body, model))
                yield return r;
        }
    }

    private static IEnumerable<CheckResult> AnalyzeParameter(
        string filePath,
        ParameterSyntax param,
        SyntaxNode searchRoot,
        SemanticModel model)
    {
        if (param.Identifier.Text == "_")
            yield break;

        var symbol = model.GetDeclaredSymbol(param) as IParameterSymbol;
        if (symbol == null)
            yield break;

        if (symbol.IsDiscard)
            yield break;

        if (IsParameterSymbolUsed(symbol, param, searchRoot, model))
            yield break;

        var tree = searchRoot.SyntaxTree;
        var loc = tree.GetLineSpan(param.Identifier.Span);
        yield return new CheckResult(
            RuleId,
            $"Parameter '{param.Identifier.Text}' is never used — remove it and update callers, or use discard '_' if the signature must be kept.",
            filePath,
            loc.StartLinePosition.Line + 1,
            loc.StartLinePosition.Line + 1,
            loc.StartLinePosition.Character,
            loc.EndLinePosition.Character);
    }

    private static bool IsParameterSymbolUsed(
        IParameterSymbol paramSymbol,
        ParameterSyntax paramSyntax,
        SyntaxNode searchRoot,
        SemanticModel model)
    {
        var declSpan = paramSyntax.Identifier.Span;

        foreach (var node in searchRoot.DescendantNodes())
        {
            if (node is not IdentifierNameSyntax id)
                continue;

            if (id.Span == declSpan)
                continue;

            var sym = model.GetSymbolInfo(id).Symbol;
            if (sym != null && SymbolEqualityComparer.Default.Equals(sym, paramSymbol))
                return true;
        }

        return false;
    }

    private static SemanticModel? TryCreateSemanticModel(SyntaxTree tree)
    {
        var refs = new List<MetadataReference>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            if (assembly.IsDynamic)
                continue;
            var loc = assembly.Location;
            if (string.IsNullOrEmpty(loc) || !seen.Add(loc))
                continue;
            try
            {
                refs.Add(MetadataReference.CreateFromFile(loc));
            }
            catch
            {
                // skip
            }
        }

        var compilation = CSharpCompilation.Create(
            "UnusedParameterCheck",
            new[] { tree },
            refs,
            new CSharpCompilationOptions(
                OutputKind.DynamicallyLinkedLibrary,
                nullableContextOptions: NullableContextOptions.Enable,
                allowUnsafe: true));

        return compilation.GetSemanticModel(tree);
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
