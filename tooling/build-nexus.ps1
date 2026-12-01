[CmdletBinding()]
param(
    [ValidateSet("Debug", "Release")]
    [string]$Configuration = "Release",
    [string]$OutputDir = "release-nexus",
    [string]$DotnetPath = "$env:USERPROFILE\.dotnet\dotnet.exe",
    [switch]$SkipTests,
    [switch]$KeepStaging
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot
$packagePath = Join-Path $repoRoot "package.json"
$packageLockPath = Join-Path $repoRoot "package-lock.json"
$manifestPath = Join-Path $repoRoot "manifest.json"
$pluginPath = Join-Path $repoRoot "src\OpenWaters\Plugin.cs"
$projectPath = Join-Path $repoRoot "src\OpenWaters\OpenWaters.csproj"
$testProjectPath = Join-Path $repoRoot "tests\OpenWaters.Core.Tests\OpenWaters.Core.Tests.csproj"
$storeReadmePath = Join-Path $repoRoot "docs\README.md"
$storeChangelogPath = Join-Path $repoRoot "docs\CHANGELOG-STORE.md"
$licensePath = Join-Path $repoRoot "LICENSE"
$noticesPath = Join-Path $repoRoot "THIRD-PARTY-NOTICES.md"
$outputPath = Join-Path $repoRoot $OutputDir
$stagingPath = Join-Path $outputPath "staging"

if (-not (Test-Path -LiteralPath $DotnetPath)) {
    throw "dotnet not found at '$DotnetPath'. Use -DotnetPath."
}

foreach ($required in @(
    $packagePath, $packageLockPath, $manifestPath, $pluginPath, $projectPath,
    $storeReadmePath, $storeChangelogPath, $licensePath, $noticesPath)) {
    if (-not (Test-Path -LiteralPath $required)) {
        throw "Required file not found: $required"
    }
}

$package = Get-Content -LiteralPath $packagePath -Raw | ConvertFrom-Json
$version = [string]$package.version
if ([string]::IsNullOrWhiteSpace($version)) {
    throw "package.json has no version."
}

$manifest = Get-Content -LiteralPath $manifestPath -Raw | ConvertFrom-Json
if ([string]$manifest.version_number -ne $version) {
    throw "Version mismatch: manifest.json has '$($manifest.version_number)', package.json has '$version'."
}

$pluginCode = Get-Content -LiteralPath $pluginPath -Raw
$pluginVersionMatch = [regex]::Match($pluginCode, 'PluginVersion\s*=\s*"([^"]+)"')
if (-not $pluginVersionMatch.Success) {
    throw "Could not read PluginVersion from Plugin.cs."
}
if ($pluginVersionMatch.Groups[1].Value -ne $version) {
    throw "Version mismatch: Plugin.cs has '$($pluginVersionMatch.Groups[1].Value)', package.json has '$version'."
}

$packageLock = Get-Content -LiteralPath $packageLockPath -Raw
$lockVersionMatch = [regex]::Match($packageLock, '(?m)^\s{2}"version"\s*:\s*"([^"]+)"')
if (-not $lockVersionMatch.Success) {
    throw "Could not read the root version from package-lock.json."
}
if ($lockVersionMatch.Groups[1].Value -ne $version) {
    throw "Version mismatch: package-lock.json has '$($lockVersionMatch.Groups[1].Value)', package.json has '$version'."
}

if (-not $SkipTests) {
    Write-Host "Running core tests..."
    & $DotnetPath test $testProjectPath --nologo --verbosity minimal
    if ($LASTEXITCODE -ne 0) {
        throw "Core tests failed."
    }
}

Write-Host "Building $Configuration..."
& $DotnetPath build $projectPath -c $Configuration --nologo --verbosity minimal -p:SkipPluginCopy=true
if ($LASTEXITCODE -ne 0) {
    throw "Build failed."
}

$builtDll = Join-Path $repoRoot "src\OpenWaters\bin\$Configuration\OpenWaters.dll"
if (-not (Test-Path -LiteralPath $builtDll)) {
    throw "Built DLL not found at '$builtDll'."
}

if (Test-Path -LiteralPath $stagingPath) {
    Remove-Item -LiteralPath $stagingPath -Recurse -Force
}
if (-not (Test-Path -LiteralPath $outputPath)) {
    New-Item -ItemType Directory -Path $outputPath | Out-Null
}

# Nexus/Vortex needs the BepInEx plugin layout. Thunderstore-only files
# (manifest.json and icon.png) are intentionally not included here.
$pluginPackageDir = Join-Path $stagingPath "BepInEx\plugins\OpenWaters"
New-Item -ItemType Directory -Force -Path $pluginPackageDir | Out-Null

Copy-Item -LiteralPath $builtDll -Destination $pluginPackageDir
Copy-Item -LiteralPath $storeReadmePath -Destination (Join-Path $stagingPath "README.md")
Copy-Item -LiteralPath $storeChangelogPath -Destination (Join-Path $stagingPath "CHANGELOG.md")
Copy-Item -LiteralPath $licensePath -Destination $stagingPath
Copy-Item -LiteralPath $noticesPath -Destination $stagingPath

$zipName = "OpenWaters-$version-nexus.zip"
$zipPath = Join-Path $outputPath $zipName
if (Test-Path -LiteralPath $zipPath) {
    Remove-Item -LiteralPath $zipPath -Force
}

Compress-Archive -Path (Join-Path $stagingPath "*") -DestinationPath $zipPath -CompressionLevel Optimal
if (-not $KeepStaging) {
    Remove-Item -LiteralPath $stagingPath -Recurse -Force
}

$hash = Get-FileHash -LiteralPath $zipPath -Algorithm SHA256
Write-Host ""
Write-Host "Nexus package: $zipPath"
Write-Host "SHA256: $($hash.Hash)"
Write-Host ""
Write-Host "Contents: README.md, CHANGELOG.md, LICENSE, THIRD-PARTY-NOTICES.md, BepInEx/plugins/OpenWaters/OpenWaters.dll"
Write-Host "No Thunderstore manifest.json or icon.png is included."
