$path = Join-Path $PSScriptRoot 'sonar-external.json'
$j = Get-Content -Raw $path | ConvertFrom-Json
$issues = $j.issues
$n = $issues.Count
Write-Host "Total issues: $n"
$byRule = $issues | Group-Object ruleId | Sort-Object Count -Descending
foreach ($g in $byRule) {
    $pct = [math]::Round(100.0 * $g.Count / $n, 2)
    Write-Host ("{0,-10} {1,5} ({2,6}%)" -f $g.Name, $g.Count, $pct)
}
