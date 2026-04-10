using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CustomRuleChecker.Rules;

/// <summary>
/// MBA1008 — Service locator anti-pattern.
/// Flags constructor parameters typed as IServiceProvider, and direct calls to
/// GetService&lt;T&gt;() / GetRequiredService&lt;T&gt;() on an injected provider.
/// Exception: Program.cs bootstrap code is exempt.
/// </summary>
public class ServiceLocatorRule : IRule
{
    public string Id => "MBA1008";
    public string Name => "Service locator anti-pattern detected";
    public string Description => "Injecting IServiceProvider and calling GetService<T>() hides dependencies. Use constructor injection instead.";
    public string Type => "CODE_SMELL";
    public string Severity => "MAJOR";

    private static readonly HashSet<string> ServiceLocatorMethods = new(StringComparer.Ordinal)
    {
        "GetService", "GetRequiredService", "GetServices"
    };

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        // Program.cs bootstrap wiring is expected to use IServiceProvider
        if (Path.GetFileName(filePath).Equals("Program.cs", StringComparison.OrdinalIgnoreCase))
            yield break;

        var tree = CSharpSyntaxTree.ParseText(sourceCode);
        var root = tree.GetRoot();

        foreach (var result in CheckConstructorParameters(filePath, tree, root))
            yield return result;

        foreach (var result in CheckServiceLocatorCalls(filePath, tree, root))
            yield return result;
    }

    private static IEnumerable<CheckResult> CheckConstructorParameters(
        string filePath, SyntaxTree tree, SyntaxNode root)
    {
        var constructors = root.DescendantNodes().OfType<ConstructorDeclarationSyntax>();

        foreach (var ctor in constructors)
        {
            foreach (var param in ctor.ParameterList.Parameters)
            {
                var typeName = param.Type?.ToString() ?? string.Empty;
                if (typeName is not ("IServiceProvider" or "System.IServiceProvider"))
                    continue;

                var loc = tree.GetLineSpan(param.Span);
                yield return new CheckResult(
                    "MBA1008",
                    $"Constructor parameter '{param.Identifier.Text}' has type IServiceProvider (service locator anti-pattern). Inject the specific dependency instead.",
                    filePath,
                    loc.StartLinePosition.Line + 1,
                    loc.StartLinePosition.Line + 1,
                    loc.StartLinePosition.Character,
                    loc.EndLinePosition.Character);
            }
        }
    }

    private static IEnumerable<CheckResult> CheckServiceLocatorCalls(
        string filePath, SyntaxTree tree, SyntaxNode root)
    {
        var invocations = root.DescendantNodes().OfType<InvocationExpressionSyntax>();

        foreach (var invocation in invocations)
        {
            var methodName = invocation.Expression switch
            {
                MemberAccessExpressionSyntax m => m.Name.Identifier.Text,
                _ => null
            };

            if (methodName == null || !ServiceLocatorMethods.Contains(methodName))
                continue;

            var loc = tree.GetLineSpan(invocation.Span);
            yield return new CheckResult(
                "MBA1008",
                $"Call to {methodName}<T>() is a service locator pattern. Inject the dependency directly via the constructor.",
                filePath,
                loc.StartLinePosition.Line + 1,
                loc.StartLinePosition.Line + 1,
                loc.StartLinePosition.Character,
                loc.EndLinePosition.Character);
        }
    }
}
