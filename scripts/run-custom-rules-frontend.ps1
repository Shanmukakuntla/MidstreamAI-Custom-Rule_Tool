# ============================================================
#  CustomRuleChecker-Frontend — any JS/TS/HTML app folder (MBA + optional ESLint → Sonar external issues JSON)
#
#  Mirrors run-sonar-analysis.ps1 usage: set SONAR_* env vars and pass an explicit app path.
#  C# pipeline:  .\run-sonar-analysis.ps1 -SolutionPath '...\App.csproj' -SonarHostUrl ... -SonarToken ...
#  Frontend:      .\run-custom-rules-frontend.ps1 -ProjectPath 'C:\path\to\spa-or-node-app' [-SonarHostUrl ...] [-RunSonarScanner]
#
#  Primary parameter (pick one; first wins):
#    -ProjectPath     Full path to the frontend project root to scan (like -SolutionPath for C#).
#                     Env: FRONTEND_PROJECT_PATH or LDMODEL_FRONTEND_ROOT if -ProjectPath omitted.
#    -ScanDir         Same as -ProjectPath (backward-compatible name).
#    -ProjectRoot     Same as -ProjectPath (legacy name).
#
#  Output:
#    -OutputPath      Report JSON (default: <tools repo>/reports/sonar-external-frontend.json)
#
#  SonarQube upload (optional — requires SonarScanner CLI on PATH, not dotnet sonarscanner):
#    -SonarHostUrl    Default: SONAR_HOST_URL
#    -SonarToken      Default: SONAR_TOKEN
#    -SonarProjectKey Default: SONAR_PROJECT_KEY
#    -RunSonarScanner After writing the JSON, run sonar-scanner from the scanned folder with
#                     sonar.externalIssuesReportPaths pointing at the report (and sonar.sources=.).
#
#  ESLint: Baseline unless CRCF_ESLINT_PROJECT_CONFIG=1. SKIP_ESLINT=1 skips ESLint.
#
#  Resolves CustomRuleChecker-Frontend.csproj (tools_newrules layout only):
#    <repo>\CustomRuleChecker-Frontend\  or  <repo>\tools_newrules\CustomRuleChecker-Frontend\
# ============================================================

param(
    [string]$SonarHostUrl    = $env:SONAR_HOST_URL,
    [string]$SonarToken      = $env:SONAR_TOKEN,
    [string]$SonarProjectKey = $env:SONAR_PROJECT_KEY,
    [string]$ProjectPath,
    [string]$ScanDir,
    [string]$ProjectRoot,
    [string]$OutputPath,
    [switch]$RunSonarScanner
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

$ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$RepoRoot  = Split-Path -Parent $ScriptDir

$FrontendFlat       = Join-Path $RepoRoot "CustomRuleChecker-Frontend\CustomRuleChecker-Frontend.csproj"
$FrontendInNewRules = Join-Path $RepoRoot "tools_newrules\CustomRuleChecker-Frontend\CustomRuleChecker-Frontend.csproj"

if (Test-Path -LiteralPath $FrontendFlat) {
    $FrontendProject = $FrontendFlat
} elseif (Test-Path -LiteralPath $FrontendInNewRules) {
    $FrontendProject = $FrontendInNewRules
} else {
    Write-Error "[ERROR] CustomRuleChecker-Frontend.csproj not found. Expected at ``$FrontendFlat`` or ``$FrontendInNewRules``."
    exit 1
}

if ([string]::IsNullOrWhiteSpace($OutputPath)) {
    $OutputPath = Join-Path $RepoRoot "reports\sonar-external-frontend.json"
}
$OutputPath = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutputPath)

# Same idea as LDMODEL_SOLUTION: explicit app location first.
if ([string]::IsNullOrWhiteSpace($ProjectPath)) {
    $ProjectPath = $env:FRONTEND_PROJECT_PATH
}
if ([string]::IsNullOrWhiteSpace($ProjectPath)) {
    $ProjectPath = $env:LDMODEL_FRONTEND_ROOT
}

$ScanTarget = $null
$explicit = @($ProjectPath, $ScanDir, $ProjectRoot) | Where-Object { -not [string]::IsNullOrWhiteSpace($_) } | Select-Object -First 1

if (-not [string]::IsNullOrWhiteSpace($explicit)) {
    $ScanTarget = if ([System.IO.Path]::IsPathRooted($explicit)) { $explicit } else { Join-Path $RepoRoot $explicit }
    if (-not (Test-Path -LiteralPath $ScanTarget)) {
        Write-Error "[ERROR] Frontend project path not found: $ScanTarget"
        exit 1
    }
    $ScanTarget = (Resolve-Path -LiteralPath $ScanTarget).Path
} else {
    $hintFile = Join-Path $RepoRoot 'ldm-project-root.txt'
    if (Test-Path -LiteralPath $hintFile) {
        $line = (Get-Content -LiteralPath $hintFile -TotalCount 1).Trim()
        if (-not [string]::IsNullOrWhiteSpace($line)) {
            $ScanTarget = if ([System.IO.Path]::IsPathRooted($line)) { $line } else { Join-Path $RepoRoot $line }
            $ScanTarget = (Resolve-Path -LiteralPath $ScanTarget).Path
        }
    }
    if ([string]::IsNullOrWhiteSpace($ScanTarget)) {
        $ScanTarget = (Resolve-Path -LiteralPath $RepoRoot).Path
        Write-Warning "[WARN] No -ProjectPath / -ScanDir / FRONTEND_PROJECT_PATH - scanning tools repo root: $ScanTarget"
    }
}

if (-not (Test-Path -LiteralPath $ScanTarget)) {
    Write-Error "[ERROR] Scan directory not found: $ScanTarget"
    exit 1
}
$ScanTarget = (Resolve-Path -LiteralPath $ScanTarget).Path

function Get-SonarScannerExecutable {
    $envExe = $env:SONAR_SCANNER_EXE
    if (-not [string]::IsNullOrWhiteSpace($envExe)) {
        $p = $envExe.Trim().Trim('"')
        if (Test-Path -LiteralPath $p) { return $p }
    }
    $homeBin = $env:SONAR_SCANNER_HOME
    if (-not [string]::IsNullOrWhiteSpace($homeBin)) {
        foreach ($name in @('sonar-scanner.bat', 'sonar-scanner.cmd', 'sonar-scanner')) {
            $p = Join-Path (Join-Path $homeBin.Trim().Trim('"') 'bin') $name
            if (Test-Path -LiteralPath $p) { return $p }
        }
    }
    $cmd = Get-Command 'sonar-scanner' -ErrorAction SilentlyContinue
    if ($cmd) { return $cmd.Source }
    return $null
}

Push-Location $RepoRoot
try {
    Write-Host ""
    Write-Host "============================================================"
    Write-Host " CustomRuleChecker-Frontend (scan: $ScanTarget)"
    Write-Host "============================================================"
    Write-Host ""

    Write-Host "[1/2] Building CustomRuleChecker-Frontend..."
    dotnet build $FrontendProject --configuration Release --nologo -v quiet
    if ($LASTEXITCODE -ne 0) { Write-Error '[ERROR] Frontend checker build failed.'; exit 1 }

    $eslintSkip = @()
    if ($env:SKIP_ESLINT -eq '1' -or $env:SKIP_ESLINT -eq 'true') {
        $eslintSkip = @('--no-eslint')
    }
    Write-Host "[2/2] Running frontend checker on: $ScanTarget"
    dotnet run --project $FrontendProject --configuration Release --no-build -- $ScanTarget $OutputPath @eslintSkip
    if ($LASTEXITCODE -ne 0) { Write-Error '[ERROR] Frontend checker execution failed.'; exit 1 }

    $OutputPathResolved = (Resolve-Path -LiteralPath $OutputPath).Path
    Write-Host "Report written: $OutputPathResolved"

    if ($RunSonarScanner) {
        if ([string]::IsNullOrWhiteSpace($SonarHostUrl)) {
            Write-Error '[ERROR] -RunSonarScanner requires Sonar host. Set SONAR_HOST_URL or pass -SonarHostUrl.'
            exit 1
        }
        if ([string]::IsNullOrWhiteSpace($SonarToken)) {
            Write-Error '[ERROR] -RunSonarScanner requires token. Set SONAR_TOKEN or pass -SonarToken.'
            exit 1
        }
        if ([string]::IsNullOrWhiteSpace($SonarProjectKey)) {
            Write-Error '[ERROR] -RunSonarScanner requires project key. Set SONAR_PROJECT_KEY or pass -SonarProjectKey.'
            exit 1
        }

        $scannerExe = Get-SonarScannerExecutable
        if ([string]::IsNullOrWhiteSpace($scannerExe)) {
            Write-Error @'
[ERROR] sonar-scanner not found. Install SonarScanner CLI and add bin to PATH, or set SONAR_SCANNER_EXE to the executable,
  or set SONAR_SCANNER_HOME to the scanner install root (expects bin\sonar-scanner.bat).
'@
            exit 1
        }

        $baseFs   = $ScanTarget.Replace('\', '/')
        $reportFs = $OutputPathResolved.Replace('\', '/')

        Write-Host ""
        Write-Host "[3/3] SonarScanner CLI (upload) from project base: $ScanTarget"
        Push-Location $ScanTarget
        try {
            $scannerArgs = @(
                "-Dsonar.projectKey=$SonarProjectKey",
                "-Dsonar.host.url=$SonarHostUrl",
                "-Dsonar.token=$SonarToken",
                "-Dsonar.projectBaseDir=$baseFs",
                "-Dsonar.sources=.",
                "-Dsonar.externalIssuesReportPaths=$reportFs",
                "-Dsonar.exclusions=**/node_modules/**,**/dist/**,**/build/**,**/.git/**,**/coverage/**,**/.next/**,**/out/**,**/package.json,**/package-lock.json,**/*.test.*,**/*.spec.*,**/*.stories.*,**/__tests__/**,**/__mocks__/**,**/e2e/**,**/cypress/**,**/playwright/**"
            )
            & $scannerExe @scannerArgs
            if ($LASTEXITCODE -ne 0) { Write-Error '[ERROR] sonar-scanner failed.'; exit 1 }
        } finally {
            Pop-Location
        }

        Write-Host ""
        Write-Host "============================================================"
        Write-Host " Upload complete."
        $dashKey = [uri]::EscapeDataString($SonarProjectKey)
        Write-Host " Dashboard : ${SonarHostUrl}/dashboard?id=$dashKey"
        Write-Host "============================================================"
        Write-Host ""
    }
} finally {
    Pop-Location
}
