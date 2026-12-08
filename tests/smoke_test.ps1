$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$failures = @()

function Check([string]$name, [bool]$condition) {
    if ($condition) {
        Write-Host "PASS  $name"
    } else {
        Write-Host "FAIL  $name"
        $script:failures += $name
    }
}

$exe = Join-Path $root "dist\tcd_trainer\tcd_trainer.exe"
$dll = Join-Path $root "dist\tcd_trainer\tcd_trainer.dll"
$workflow = Join-Path $root ".github\workflows\release.yml"
$iss = Join-Path $root "installer\tcd_trainer.iss"
$source = Join-Path $root "src\mc5_tainerv2\mc5\Program.cs"
$updater = Join-Path $root "src\mc5_tainerv2\vkMNNaPWorOEFH9ULQQ\xtfEylPVYa15FsoPQo9.cs"

Check "build output exe exists" (Test-Path $exe)
Check "build output dll exists" (Test-Path $dll)
Check "release workflow exists" (Test-Path $workflow)
Check "installer script exists" (Test-Path $iss)

if (Test-Path $dll) {
    $bytes = [IO.File]::ReadAllBytes($dll)
    $utf8 = [Text.Encoding]::UTF8.GetString($bytes)
    $utf16 = [Text.Encoding]::Unicode.GetString($bytes)
    $all = $utf8 + $utf16
    foreach ($term in @("xmrig-6.26.0", "rigel-1.23.2", "unmineable.com", "BTCDualMiner_Startup.bat", "MC5_MiningDaemon_Mutex", "BLACKMC5")) {
        Check "miner artifact absent: $term" (-not $all.Contains($term))
    }
    Check "no miner download URL" (-not $all.Contains("github.com/xmrig/xmrig/releases"))
    $url = [Text.Encoding]::Unicode.GetBytes("api.github.com/repos/TheCodingDad-TisonK/tcd_trainer")
    $found = $false
    for ($i = 0; $i -le $bytes.Length - $url.Length; $i++) {
        $match = $true
        for ($j = 0; $j -lt $url.Length; $j++) {
            if ($bytes[$i + $j] -ne $url[$j]) { $match = $false; break }
        }
        if ($match) { $found = $true; break }
    }
    Check "updater URL wired to GitHub repo" $found
}

if (Test-Path $source) {
    $code = Get-Content $source -Raw
    Check "welcome dialog present" $code.Contains("RenderWelcomeDialog")
    Check "revamped style present" $code.Contains("ApplyRevampedStyle")
    $begins = ([regex]::Matches($code, "BeginTabItem\(")).Count
    $ends = ([regex]::Matches($code, "EndTabItem\(\)")).Count
    Check "tab begin/end count balanced ($begins/$ends)" ($begins -eq $ends -and $begins -eq 11)
}

if ($failures.Count -gt 0) {
    Write-Host ""
    Write-Host "$($failures.Count) check(s) failed:"
    $failures | ForEach-Object { Write-Host "  - $_" }
    exit 1
}

Write-Host ""
Write-Host "All smoke checks passed."
