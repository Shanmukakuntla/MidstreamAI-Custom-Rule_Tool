using System.Xml;
using System.Xml.Linq;

namespace CustomRuleChecker.Rules;

/// <summary>
/// MBA1024 — Outdated NuGet dependencies (ACTION-16).
/// Compares PackageReference Version attributes in SDK-style projects against a maintained
/// minimum recommended version map (security fixes, patch releases). Extend the map as new
/// floors are agreed. Central Package Management (Directory.Packages.props) without per-item
/// Version is not evaluated here. Plan target-framework upgrades separately (.NET 8 EOL Nov 2026).
/// </summary>
public class OutdatedPackageReferenceRule : IRule
{
    private const string RuleId = "MBA1024";

    public string Id => RuleId;
    public string Name => "NuGet package version below recommended minimum";
    public string Description =>
        "Keep dependencies current for security and compatibility. Maintain minimum versions in this rule " +
        "or use dotnet list package --outdated / Dependabot. Consider consolidating overlapping Excel libraries " +
        "where it reduces attack surface and maintenance. Plan .NET runtime upgrades before support ends " +
        "(e.g. .NET 8 EOL November 2026). Directory.Packages.props central versions are not analyzed unless " +
        "declared on the PackageReference element.";

    public string Type => "CODE_SMELL";
    public string Severity => "MAJOR";

    /// <summary>Package id → minimum recommended version (extend when policy updates).</summary>
    private static readonly IReadOnlyDictionary<string, (string MinVersion, string Note)> MinimumVersions =
        new Dictionary<string, (string, string)>(StringComparer.OrdinalIgnoreCase)
        {
            ["ExcelDataReader"] = ("3.8.0", "Upgrade from 3.7.x; review security advisories."),
            ["ClosedXML"] = ("0.105.0", "Upgrade from 0.104.x."),
            ["coverlet.collector"] = ("6.0.4", "Upgrade from 6.0.2."),
        };

    public IEnumerable<CheckResult> Check(string filePath, string sourceCode)
    {
        if (!filePath.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase))
            yield break;

        XDocument doc;
        try
        {
            doc = XDocument.Parse(sourceCode, LoadOptions.PreserveWhitespace | LoadOptions.SetLineInfo);
        }
        catch
        {
            yield break;
        }

        foreach (var element in doc.Descendants())
        {
            if (element.Name.LocalName != "PackageReference")
                continue;

            var include = element.Attribute("Include")?.Value;
            if (string.IsNullOrEmpty(include))
                continue;

            if (!MinimumVersions.TryGetValue(include, out var policy))
                continue;

            var versionAttr = element.Attribute("Version") ?? element.Attribute("version");
            if (versionAttr == null || string.IsNullOrWhiteSpace(versionAttr.Value))
                continue;

            var current = versionAttr.Value.Trim();
            if (!TryParseComparableVersion(current, out var currentV))
                continue;

            if (!TryParseComparableVersion(policy.MinVersion, out var minV))
                continue;

            if (CompareVersions(currentV, minV) >= 0)
                continue;

            var line = 1;
            var col = 0;
            if (versionAttr is IXmlLineInfo li && li.HasLineInfo())
            {
                line = li.LineNumber;
                col = Math.Max(0, li.LinePosition - 1);
            }

            var endCol = col + current.Length;

            yield return new CheckResult(
                RuleId,
                $"Package '{include}' is {current}; recommended minimum is {policy.MinVersion}. {policy.Note} (ACTION-16)",
                filePath,
                line,
                line,
                col,
                endCol);
        }
    }

    private static bool TryParseComparableVersion(string s, out int[] parts)
    {
        parts = new int[4];
        if (string.IsNullOrWhiteSpace(s))
            return false;

        s = s.Trim();
        if (s.Contains('*', StringComparison.Ordinal))
            return false;

        var dash = s.IndexOf('-', StringComparison.Ordinal);
        if (dash >= 0)
            s = s[..dash];

        var segments = s.Split('.', StringSplitOptions.RemoveEmptyEntries);
        if (segments.Length == 0)
            return false;

        for (var i = 0; i < 4; i++)
        {
            if (i < segments.Length)
            {
                if (!int.TryParse(segments[i], out var n))
                    return false;
                parts[i] = n;
            }
            else
            {
                parts[i] = 0;
            }
        }

        return true;
    }

    private static int CompareVersions(int[] a, int[] b)
    {
        for (var i = 0; i < 4; i++)
        {
            var c = a[i].CompareTo(b[i]);
            if (c != 0)
                return c;
        }

        return 0;
    }
}
