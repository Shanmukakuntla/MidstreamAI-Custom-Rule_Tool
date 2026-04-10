# ============================================================
#  SonarQube Analysis Pipeline — C# / .NET only
#  LDModelManualConfigProcessor
#
#  Pipeline order:
#    1. Build custom rule checker
#    2. Run checker on the application root (sonar.projectBaseDir) → reports/sonar-external.json
#    3. dotnet sonarscanner begin  (imports external report path)
#    4. dotnet build               (instrumented build for Sonar)
#    5. dotnet test                (coverage collection)
#    6. dotnet sonarscanner end
#
#  Required environment variables (or pass as parameters):
#    SONAR_HOST_URL  — e.g. http://localhost:9000
#    SONAR_TOKEN     — user token or project analysis token (must allow analysis on the target project)
#
#  HTTP 403 during SonarScanner begin (DownloadComponentProperties):
#    • Project key must exist in SonarQube (or your token must be allowed to create it). The default key in
#      this script is LDManualConfigurationProcessor; override with -SonarProjectKey or SONAR_PROJECT_KEY
#      when analyzing another repo (e.g. Employee).
#    • Grant the token user “Execute Analysis” on that project. For private projects, also grant “Browse”
#      (SonarQube shows: “To analyze private projects make sure the scanner user has Browse permission”).
#
#  Optional parameters:
#    -SonarHostUrl      Override SONAR_HOST_URL
#    -SonarToken        Override SONAR_TOKEN
#    -SkipTests         Skip test + coverage step
#    -SolutionPath      Full path to .sln or .csproj (or set LDMODEL_SOLUTION)
#    -ProjectRoot       Folder to search for the solution/project (or LDMODEL_PROJECT_ROOT)
#    -SolutionFileName  File name under -ProjectRoot, e.g. Employee.csproj or MyApp.sln (or LDMODEL_SOLUTION_NAME).
#                       Default: LDModelManualConfigProcessor.sln. If that file is missing, the script tries to
#                       use the only *.sln or single *.csproj in that folder (so a plain project folder works).
#    -SonarProjectKey   SonarQube project key (/k:...). Default: LDManualConfigurationProcessor (or SONAR_PROJECT_KEY).
#
#  If the tools tree is separate from the app repo, either set LDMODEL_PROJECT_ROOT / pass -ProjectRoot,
#  or create a one-line file tools\ldm-project-root.txt with the app folder path.
# ============================================================

param(
    [string]$SonarHostUrl      = $env:SONAR_HOST_URL,
    [string]$SonarToken        = $env:SONAR_TOKEN,
    [string]$SonarProjectKey   = $env:SONAR_PROJECT_KEY,
    [string]$SolutionPath      = $env:LDMODEL_SOLUTION,
    [string]$ProjectRoot       = $env:LDMODEL_PROJECT_ROOT,
    [string]$SolutionFileName  = $env:LDMODEL_SOLUTION_NAME,
    [switch]$SkipTests
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

# ── Resolve root ──────────────────────────────────────────────────────────────
# $PSScriptRoot is ...\<repoOrTools>\scripts → parent is repo root OR ...\tools (when this repo is only the tools tree).
$RepoRoot = Split-Path -Parent $PSScriptRoot

# tools_newrules layout only (no tools\CustomRuleChecker fallback).
$CheckerFlat       = Join-Path $RepoRoot "CustomRuleChecker\CustomRuleChecker.csproj"
$CheckerInNewRules = Join-Path $RepoRoot "tools_newrules\CustomRuleChecker\CustomRuleChecker.csproj"
if (Test-Path -LiteralPath $CheckerFlat) {
    $CheckerProject = $CheckerFlat
} elseif (Test-Path -LiteralPath $CheckerInNewRules) {
    $CheckerProject = $CheckerInNewRules
} else {
    Write-Error "[ERROR] CustomRuleChecker.csproj not found. Expected at ``$CheckerFlat`` or ``$CheckerInNewRules``."
    exit 1
}

$ReportFile = Join-Path $RepoRoot "reports\sonar-external.json"

if ([string]::IsNullOrWhiteSpace($SolutionFileName)) {
    $SolutionFileName = 'LDModelManualConfigProcessor.sln'
}
if ([string]::IsNullOrWhiteSpace($SonarProjectKey)) {
    $SonarProjectKey = 'LDManualConfigurationProcessor'
}

function Resolve-LdmSolution {
    param(
        [string]$ExplicitSolution,
        [string]$ExplicitProjectRoot,
        [string]$SearchFrom,
        [string]$ExpectedFileName
    )
    if ($ExplicitSolution) {
        $p = if ([System.IO.Path]::IsPathRooted($ExplicitSolution)) {
            $ExplicitSolution
        } else {
            Join-Path $SearchFrom $ExplicitSolution
        }
        if (-not (Test-Path -LiteralPath $p)) {
            Write-Error "[ERROR] Solution not found: $p"
            exit 1
        }
        return (Resolve-Path -LiteralPath $p).Path
    }
    if ($ExplicitProjectRoot) {
        $root = if ([System.IO.Path]::IsPathRooted($ExplicitProjectRoot)) {
            $ExplicitProjectRoot
        } else {
            Join-Path $SearchFrom $ExplicitProjectRoot
        }
        if (-not (Test-Path -LiteralPath $root)) {
            Write-Error "[ERROR] Project root not found: $root"
            exit 1
        }
        $root = (Resolve-Path -LiteralPath $root).Path
        $p = Join-Path $root $ExpectedFileName
        if (-not (Test-Path -LiteralPath $p)) {
            $slns = @(Get-ChildItem -LiteralPath $root -Filter '*.sln' -File -ErrorAction SilentlyContinue)
            if ($slns.Count -eq 1) {
                $p = $slns[0].FullName
            } else {
                $csprojs = @(Get-ChildItem -LiteralPath $root -Filter '*.csproj' -File -ErrorAction SilentlyContinue)
                if ($csprojs.Count -eq 1) {
                    $p = $csprojs[0].FullName
                } else {
                    Write-Error @"
[ERROR] Could not resolve a build entry point under project root: $root
  Expected ``$ExpectedFileName``, or exactly one ``*.sln``, or exactly one ``*.csproj``.
  Found: $($slns.Count) .sln file(s), $($csprojs.Count) .csproj file(s).
  Fix: pass -SolutionFileName 'YourApp.csproj' or -SolutionPath 'C:\full\path\Your.sln'.
"@
                    exit 1
                }
            }
        }
        return (Resolve-Path -LiteralPath $p).Path
    }
    $dir = $SearchFrom
    while ($true) {
        $p = Join-Path $dir $ExpectedFileName
        if (Test-Path -LiteralPath $p) { return (Resolve-Path -LiteralPath $p).Path }
        $parent = Split-Path -Parent $dir
        if ([string]::IsNullOrEmpty($parent) -or $parent -eq $dir) { break }
        $dir = $parent
    }
    Write-Error @"
[ERROR] Could not find $ExpectedFileName. This tools folder is not inside the app repo.
  Options: -ProjectRoot 'C:\path\to\app' or -SolutionPath 'C:\full\path\app.sln' (or .csproj);
  or set LDMODEL_PROJECT_ROOT / LDMODEL_SOLUTION; optional -SolutionFileName / LDMODEL_SOLUTION_NAME;
  or add one line (app folder path) to: $(Join-Path $SearchFrom 'ldm-project-root.txt')
"@
    exit 1
}

if ([string]::IsNullOrWhiteSpace($SolutionPath) -and [string]::IsNullOrWhiteSpace($ProjectRoot)) {
    $hintFile = Join-Path $RepoRoot 'ldm-project-root.txt'
    if (Test-Path -LiteralPath $hintFile) {
        $line = (Get-Content -LiteralPath $hintFile -TotalCount 1).Trim()
        if (-not [string]::IsNullOrWhiteSpace($line)) {
            $ProjectRoot = $line
        }
    }
}

$Solution            = Resolve-LdmSolution -ExplicitSolution $SolutionPath -ExplicitProjectRoot $ProjectRoot -SearchFrom $RepoRoot -ExpectedFileName $SolutionFileName
$SonarProjectBaseDir = Split-Path -Parent $Solution
# External issues must reference paths under sonar.projectBaseDir — scan the app tree, not the rulechecker tools folder.
$CheckerScanDir      = (Resolve-Path -LiteralPath $SonarProjectBaseDir).Path

Push-Location $RepoRoot

try {
    # ── Validate prerequisites ─────────────────────────────────────────────────
    Write-Host ""
    Write-Host "============================================================"
    Write-Host " SonarQube analysis (project key: $SonarProjectKey)"
    Write-Host "============================================================"
    Write-Host ""

    if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
        Write-Error '[ERROR] dotnet SDK not found.'
        exit 1
    }

    if ([string]::IsNullOrWhiteSpace($SonarHostUrl)) {
        Write-Error '[ERROR] SonarQube host URL not set. Set SONAR_HOST_URL or pass -SonarHostUrl.'
        exit 1
    }

    if ([string]::IsNullOrWhiteSpace($SonarToken)) {
        Write-Error '[ERROR] SonarQube token not set. Set SONAR_TOKEN or pass -SonarToken.'
        exit 1
    }

    # ── Step 1: Build the custom rule checker ─────────────────────────────────
    Write-Host '[1/6] Building custom rule checker...'
    dotnet build $CheckerProject --configuration Release --nologo -v quiet
    if ($LASTEXITCODE -ne 0) { Write-Error '[ERROR] Checker build failed.'; exit 1 }

    # ── Step 2: Run checker → reports/sonar-external.json ─────────────────────
    Write-Host "[2/6] Running custom rule checker on: $CheckerScanDir"
    dotnet run --project $CheckerProject --configuration Release --no-build -- $CheckerScanDir $ReportFile
    if ($LASTEXITCODE -ne 0) { Write-Error '[ERROR] Checker execution failed.'; exit 1 }
    Write-Host "      External issues report: $ReportFile"

    # Absolute paths with forward slashes — relative paths resolve per MSBuild project and break external issues.
    $SonarProjectBaseDirFs = (Resolve-Path -LiteralPath $SonarProjectBaseDir).Path.Replace('\', '/')
    $ReportFileFs          = (Resolve-Path -LiteralPath $ReportFile).Path.Replace('\', '/')
    # Root the coverage glob on projectBaseDir so the importer finds reports when the scanner working tree is elsewhere.
    $OpenCoverReportsFs    = "$SonarProjectBaseDirFs/TestResults/**/coverage.opencover.xml"

    # ── Step 3: SonarScanner begin ────────────────────────────────────────────
    Write-Host '[3/6] SonarScanner begin...'
    dotnet sonarscanner begin `
        /k:"$SonarProjectKey" `
        /d:sonar.host.url="$SonarHostUrl" `
        /d:sonar.token="$SonarToken" `
        /d:sonar.projectBaseDir="$SonarProjectBaseDirFs" `
        /d:sonar.cs.opencover.reportsPaths="$OpenCoverReportsFs" `
        /d:sonar.externalIssuesReportPaths="$ReportFileFs" `
        /d:sonar.exclusions="**/bin/**,**/obj/**,**/.sonarqube/**,**/TestResults/**,**/tools/**,**/*.css" `
        /d:sonar.visualstudio.enable=false
    if ($LASTEXITCODE -ne 0) { Write-Error '[ERROR] SonarScanner begin failed.'; exit 1 }

    # ── Step 4: Instrumented build ────────────────────────────────────────────
    Write-Host '[4/6] Building solution (instrumented)...'
    dotnet build $Solution --configuration Debug --nologo -v quiet
    if ($LASTEXITCODE -ne 0) { Write-Error '[ERROR] Solution build failed.'; exit 1 }

    # ── Step 5: Tests + coverage ──────────────────────────────────────────────
    if (-not $SkipTests) {
        # Stale OpenCover files under **/TestResults make Sonar fail (line out of range). Remove before collecting fresh coverage.
        foreach ($cleanRoot in @($SonarProjectBaseDir, $RepoRoot) | Select-Object -Unique) {
            Get-ChildItem -Path $cleanRoot -Recurse -Directory -Filter TestResults -ErrorAction SilentlyContinue |
                Where-Object { $_.FullName -notmatch '[\\/]\.git[\\/]' } |
                Sort-Object { $_.FullName.Length } -Descending |
                ForEach-Object { Remove-Item -LiteralPath $_.FullName -Recurse -Force -ErrorAction SilentlyContinue }
        }

        $TestResultsDir = Join-Path $SonarProjectBaseDir 'TestResults'
        Write-Host '[5/6] Running tests with coverage...'
        # Format=opencover must be on the collector string — runsettings after `--` is unreliable for solution-level test runs.
        dotnet test $Solution `
            --configuration Debug `
            --no-build `
            --collect:"XPlat Code Coverage;Format=opencover" `
            --results-directory $TestResultsDir `
            --nologo
        if ($LASTEXITCODE -ne 0) { Write-Warning '[WARN] Tests failed - analysis will continue.' }
        $coverFiles = @(Get-ChildItem -LiteralPath $TestResultsDir -Recurse -Filter 'coverage.opencover.xml' -ErrorAction SilentlyContinue)
        if ($coverFiles.Count -eq 0) {
            Write-Warning '[WARN] No coverage.opencover.xml under TestResults — Sonar will not show coverage. Fix tests or collector output.'
        } else {
            Write-Host ("[5/6] OpenCover report(s) for Sonar: " + (($coverFiles | ForEach-Object { $_.FullName }) -join '; '))
        }
    } else {
        Write-Host '[5/6] Tests skipped (-SkipTests).'
    }

    # ── Step 6: SonarScanner end ──────────────────────────────────────────────
    Write-Host '[6/6] SonarScanner end (uploading results)...'
    dotnet sonarscanner end /d:sonar.token="$SonarToken"
    if ($LASTEXITCODE -ne 0) { Write-Error '[ERROR] SonarScanner end failed.'; exit 1 }

    Write-Host ""
    Write-Host "============================================================"
    Write-Host " Analysis complete."
    $dashKey = [uri]::EscapeDataString($SonarProjectKey)
    Write-Host " Dashboard : ${SonarHostUrl}/dashboard?id=$dashKey"
    Write-Host "============================================================"
    Write-Host ""

} finally {
    Pop-Location
}
