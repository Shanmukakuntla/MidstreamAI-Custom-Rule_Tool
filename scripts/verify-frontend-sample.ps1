# Runs CustomRuleChecker-Frontend on FrontendSampleViolations (or -ScanDir), then:
#   1) Ensures every registered MBA rule appears (from sample-mba-expected.json when present).
#   2) Ensures each rule has at least the minimum issue count (guards missing / broken rules).
#   3) Ensures every MBA issue lands only on allowed sample files (no stray / false-positive paths).
#   4) Ensures configured "clean" files (e.g. tsconfig.json) have zero MBA issues.
#
# Optional: -IncludeEslint (requires npm install under the sample). ESLint findings are not checked against the manifest.
#
param(
    [switch]$IncludeEslint,
    [string]$ScanDir = "FrontendSampleViolations",
    [string]$OutputPath
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

$ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$RepoRoot = Split-Path -Parent $ScriptDir

if ([string]::IsNullOrWhiteSpace($OutputPath)) {
    $OutputPath = Join-Path $RepoRoot "reports\frontend-sample-verify.json"
}
$OutputPath = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutputPath)

$ScanTarget = if ([System.IO.Path]::IsPathRooted($ScanDir)) { $ScanDir } else { Join-Path $RepoRoot $ScanDir }
$ScanTarget = [System.IO.Path]::GetFullPath($ScanTarget)
if (-not (Test-Path -LiteralPath $ScanTarget)) {
    Write-Error "Scan directory not found: $ScanTarget"
    exit 1
}

$ManifestPath = Join-Path $ScanTarget "sample-mba-expected.json"
$Manifest = $null
$ExpectedMba = @()
$MinimumIssuesPerRule = @{}
$AllowedRel = [System.Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
$CleanRel = @()

if (Test-Path -LiteralPath $ManifestPath) {
    $Manifest = Get-Content -LiteralPath $ManifestPath -Raw -Encoding UTF8 | ConvertFrom-Json
    foreach ($p in $Manifest.minimumIssuesPerRule.PSObject.Properties) {
        $MinimumIssuesPerRule[$p.Name] = [int]$p.Value
    }
    foreach ($p in $Manifest.allowedRelativePaths) {
        [void]$AllowedRel.Add(($p -replace '\\', '/').TrimStart('/'))
    }
    foreach ($p in $Manifest.cleanRelativePathsMustHaveZeroMba) {
        $CleanRel += ($p -replace '\\', '/').TrimStart('/')
    }
    $ExpectedMba = @($MinimumIssuesPerRule.Keys | Sort-Object)
    Write-Host "[verify] Using manifest: $ManifestPath ($($ExpectedMba.Count) MBA rules, $($AllowedRel.Count) allowed paths)"
} else {
    Write-Warning '[verify] No sample-mba-expected.json under scan dir; using built-in MBA id list only (no path / count checks).'
    $ExpectedMba = @(
        "MBA1001", "MBA1003", "MBA1007", "MBA1011", "MBA1014", "MBA1015", "MBA1016", "MBA1018", "MBA1019", "MBA1020",
        "MBA1021", "MBA1022", "MBA1025", "MBA1026", "MBA1029", "MBA1030", "MBA1031", "MBA1033", "MBA1034", "MBA1035",
        "MBA1036", "MBA1037", "MBA1038", "MBA1039", "MBA1040", "MBA1042", "MBA1043", "MBA1044", "MBA1045", "MBA1046",
        "MBA1047", "MBA1048", "MBA1049", "MBA1050"
    ) | Sort-Object -Unique
}

function Get-RelativePathFromScan {
    param([string]$AbsoluteFilePath, [string]$ScanRoot)
    $root = [System.IO.Path]::GetFullPath($ScanRoot.TrimEnd('\', '/'))
    $file = [System.IO.Path]::GetFullPath(($AbsoluteFilePath -replace '/', [System.IO.Path]::DirectorySeparatorChar))
    if ($file.Length -lt $root.Length) { return $null }
    if (-not $file.StartsWith($root, [StringComparison]::OrdinalIgnoreCase)) { return $null }
    if ($file.Length -gt $root.Length) {
        $sep = $file[$root.Length]
        if ($sep -ne [char][System.IO.Path]::DirectorySeparatorChar -and $sep -ne [char]'/') { return $null }
    }
    $tail = $file.Substring($root.Length).TrimStart('\', '/')
    return ($tail -replace '\\', '/')
}

if ($IncludeEslint) {
    Remove-Item Env:\SKIP_ESLINT -ErrorAction SilentlyContinue
} else {
    $env:SKIP_ESLINT = "1"
}

& (Join-Path $ScriptDir "run-custom-rules-frontend.ps1") -ScanDir $ScanTarget -OutputPath $OutputPath
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

$doc = Get-Content -LiteralPath $OutputPath -Raw -Encoding UTF8 | ConvertFrom-Json

$mbaIssues = [System.Collections.ArrayList]::new()
foreach ($issue in $doc.issues) {
    $rid = [string]$issue.ruleId
    if ($rid -like "MBA*") {
        [void]$mbaIssues.Add($issue)
    }
}

$mbaFound = [System.Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
$countByRule = @{}
foreach ($issue in $mbaIssues) {
    $rid = [string]$issue.ruleId
    [void]$mbaFound.Add($rid)
    if ($null -eq $countByRule[$rid]) { $countByRule[$rid] = 0 }
    $countByRule[$rid]++
}

$missingRules = @()
foreach ($id in $ExpectedMba) {
    if (-not $mbaFound.Contains($id)) {
        $missingRules += $id
    }
}

$belowMinimum = @()
foreach ($id in $ExpectedMba) {
    if ($MinimumIssuesPerRule.Count -eq 0) { continue }
    $min = $MinimumIssuesPerRule[$id]
    $got = if ($null -eq $countByRule[$id]) { 0 } else { [int]$countByRule[$id] }
    if ($got -lt $min) {
        $belowMinimum += "${id}: got $got, minimum $min"
    }
}

$unknownRules = @()
$disallowedPaths = @()
foreach ($issue in $mbaIssues) {
    $rid = [string]$issue.ruleId
    if ($MinimumIssuesPerRule.Count -gt 0 -and -not $MinimumIssuesPerRule.ContainsKey($rid)) {
        $unknownRules += $rid
    }
    if ($AllowedRel.Count -gt 0) {
        $fp = [string]$issue.primaryLocation.filePath
        $rel = Get-RelativePathFromScan -AbsoluteFilePath $fp -ScanRoot $ScanTarget
        if ($null -eq $rel) {
            $disallowedPaths += 'outside scan: ' + $fp
        } elseif (-not $AllowedRel.Contains($rel)) {
            $disallowedPaths += ($rid + ' on ' + $rel)
        }
    }
}

$unknownRules = @($unknownRules | Sort-Object -Unique)
$disallowedPaths = @($disallowedPaths | Sort-Object -Unique)

$cleanViolations = @()
if ($CleanRel.Count -gt 0) {
    foreach ($c in $CleanRel) {
        foreach ($issue in $mbaIssues) {
            $rel = Get-RelativePathFromScan -AbsoluteFilePath $issue.primaryLocation.filePath -ScanRoot $ScanTarget
            if ($null -ne $rel -and $rel.Equals($c, [StringComparison]::OrdinalIgnoreCase)) {
                $cleanViolations += "$($issue.ruleId) in $c"
            }
        }
    }
}

Write-Host ""
Write-Host ('MBA rules expected: {0}; distinct MBA ruleIds in report: {1}; MBA issues: {2}; total issues incl. ESLint: {3}' -f @(
        $ExpectedMba.Count, $mbaFound.Count, $mbaIssues.Count, $doc.issues.Count))

$reasons = @()
if ($missingRules.Count -gt 0) {
    $reasons += 'MBA rules never reported: ' + ($missingRules -join ', ')
}
if ($belowMinimum.Count -gt 0) {
    $reasons += 'Issue count below manifest minimum: ' + ($belowMinimum -join '; ')
}
if ($unknownRules.Count -gt 0) {
    $reasons += 'Unknown MBA rule ids; update sample-mba-expected.json: ' + ($unknownRules -join ', ')
}
if ($disallowedPaths.Count -gt 0) {
    $reasons += 'MBA issues on disallowed paths: ' + ($disallowedPaths -join '; ')
}
if ($cleanViolations.Count -gt 0) {
    $reasons += 'MBA issues in files that must stay clean: ' + ($cleanViolations -join '; ')
}

if ($reasons.Count -gt 0) {
    $nl = [Environment]::NewLine
    Write-Error ('Verify failed:' + $nl + '- ' + ($reasons -join ($nl + '- ')))
    exit 1
}

if ($Manifest) {
    Write-Host ('Verify OK: all {0} MBA rules reported, counts meet manifest minimum, paths allowed, clean files untouched.' -f $ExpectedMba.Count)
} else {
    Write-Host 'Verify OK: every MBA rule appears at least once; manifest not used.'
}
exit 0
