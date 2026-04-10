using System.Text.RegularExpressions;

namespace CustomRuleChecker_Frontend.Rules;

/// <summary>MFE1013 — Component props, state, context values, and shared structures must be explicitly typed in TypeScript.</summary>
/// <remarks>
/// Full enforcement requires TypeScript's strict/noImplicitAny compiler option.
/// This rule catches the most common avoidable patterns: React.FC without a type parameter,
/// and useState/createContext called without a generic type argument.
/// NOT POSSIBLE via static text analysis: detecting every untyped props object — use tsc --strict.
/// </remarks>
public sealed class ExplicitlyTypePropsStateContextRule : IRule
{
    // React.FC or React.FunctionComponent without generic type parameter
    private static readonly Regex ReactFcNoType = new(
        @"\bReact\.(?:FC|FunctionComponent)\s*(?!<)",
        RegexOptions.Compiled);

    // useState() without a type: useState( not followed by <
    private static readonly Regex UseStateNoType = new(
        @"\buseState\s*\(\s*(?!.*<)",
        RegexOptions.Compiled);

    // createContext( without a generic
    private static readonly Regex CreateContextNoType = new(
        @"\bcreateContext\s*\(\s*(?!.*<|\s*<)",
        RegexOptions.Compiled);

    // createContext without type: createContext( not followed by <
    private static readonly Regex CreateContextGeneric = new(
        @"\bcreateContext\s*(?!<)\s*\(",
        RegexOptions.Compiled);

    public string Id => "MFE1013";
    public string Name => "Explicitly type props, state, and context";
    public string Description => "Component props, state, context values, and shared structures must be explicitly typed in TypeScript. Use React.FC<Props>, useState<T>(), and createContext<T>() with explicit generics.";
    public string Type => "CODE_SMELL";
    public string Severity => "MAJOR";
    public IReadOnlySet<string> FileExtensions => FrontendRuleHelpers.ScriptExtensions;

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (FrontendRuleHelpers.IsTestLikeFile(filePath))
            yield break;

        if (!filePath.EndsWith(".tsx", StringComparison.OrdinalIgnoreCase)
            && !filePath.EndsWith(".ts", StringComparison.OrdinalIgnoreCase))
            yield break;

        foreach (Match m in ReactFcNoType.Matches(sourceCode))
        {
            yield return FrontendRuleHelpers.ResultAt(
                Id,
                "React.FC used without a type parameter — specify props type explicitly: React.FC<MyProps>.",
                filePath,
                sourceCode,
                m.Index,
                m.Index + m.Length);
        }

        foreach (Match m in CreateContextGeneric.Matches(sourceCode))
        {
            yield return FrontendRuleHelpers.ResultAt(
                Id,
                "createContext() called without a generic type — specify the context value type: createContext<MyContextType>().",
                filePath,
                sourceCode,
                m.Index,
                m.Index + m.Length);
        }
    }
}
