using System.Text.RegularExpressions;

namespace CustomRuleChecker_Frontend.Rules;

/// <summary>MFE1010 — Reusable UI components should not own domain logic, orchestration, or backend interaction logic.</summary>
public sealed class PresentationalNoBusinessLogicRule : IRule
{
    private static readonly Regex BusinessLogicPatterns = new(
        @"\b(fetch|axios)\s*\(|useSelector|useDispatch|useStore|useContext\s*\(|\b(dispatch|store)\s*\.\b",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public string Id => "MFE1010";
    public string Name => "Presentational components must not contain business logic";
    public string Description => "Reusable UI components should not own domain logic, orchestration, or backend interaction logic.";
    public string Type => "CODE_SMELL";
    public string Severity => "MAJOR";
    public IReadOnlySet<string> FileExtensions => FrontendRuleHelpers.ScriptExtensions;

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (FrontendRuleHelpers.IsTestLikeFile(filePath))
            yield break;

        // Only check files in /components/ folder
        if (!filePath.Replace('\\', '/').Contains("/components/", StringComparison.OrdinalIgnoreCase))
            yield break;

        foreach (Match m in BusinessLogicPatterns.Matches(sourceCode))
        {
            yield return FrontendRuleHelpers.ResultAt(
                Id,
                "Presentational component contains business logic (data fetching, state management) - move to container/hook.",
                filePath,
                sourceCode,
                m.Index,
                m.Index + m.Length);
        }
    }
}
