#Requires -Version 5.1
<#
.SYNOPSIS
    Builds a self-contained win-x64 Password Generator installer.

.DESCRIPTION
    Restores, builds, and tests the solution, publishes the WPF app as a
    self-contained win-x64 folder, then compiles an Inno Setup installer.
    Requires Windows, the .NET 9 SDK, and Inno Setup 6 or 7.

.PARAMETER Version
    Installer and assembly version (for example 1.0.0). When omitted, the
    script uses a v* git tag on HEAD if present, otherwise the Version in
    Directory.Build.props.

.PARAMETER SkipTests
    Skip `dotnet test`. The GitHub release workflow still runs tests first.

.PARAMETER Configuration
    Build configuration. Defaults to Release.

.EXAMPLE
    powershell -File .\scripts\build-installer.ps1

.EXAMPLE
    powershell -File .\scripts\build-installer.ps1 -Version 1.2.3
#>
[CmdletBinding()]
param(
    [string]$Version,
    [switch]$SkipTests,
    [string]$Configuration = "Release"
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

function Get-RepoRoot {
    return (Resolve-Path (Join-Path $PSScriptRoot "..")).Path
}

function Get-ProjectVersion {
    param([string]$PropsPath)

    [xml]$props = Get-Content -Path $PropsPath -Raw
    $node = $props.Project.PropertyGroup.Version | Select-Object -First 1
    if (-not $node) {
        throw "Could not read <Version> from $PropsPath"
    }
    return [string]$node
}

function Resolve-BuildVersion {
    param(
        [string]$Requested,
        [string]$RepoRoot
    )

    if ($Requested) {
        return $Requested.Trim().TrimStart("v", "V")
    }

    $exactTag = $null
    try {
        $exactTag = (& git -C $RepoRoot describe --tags --exact-match HEAD 2>$null)
    } catch {
        $exactTag = $null
    }

    if ($exactTag -and $exactTag -match "^v") {
        return $exactTag.Trim().Substring(1)
    }

    if ($env:GITHUB_REF_TYPE -eq "tag" -and $env:GITHUB_REF_NAME -match "^v") {
        return $env:GITHUB_REF_NAME.Substring(1)
    }

    return Get-ProjectVersion -PropsPath (Join-Path $RepoRoot "Directory.Build.props")
}

function Find-InnoCompiler {
    $roots = @(
        ${env:ProgramFiles(x86)},
        $env:ProgramFiles,
        (Join-Path $env:LOCALAPPDATA "Programs")
    ) | Where-Object { $_ }

    $candidates = foreach ($root in $roots) {
        foreach ($edition in @("Inno Setup 7", "Inno Setup 6")) {
            Join-Path $root "$edition\ISCC.exe"
        }
    }

    foreach ($candidate in $candidates) {
        if ($candidate -and (Test-Path -LiteralPath $candidate)) {
            return $candidate
        }
    }

    $fromPath = Get-Command "ISCC.exe" -ErrorAction SilentlyContinue
    if ($fromPath) {
        return $fromPath.Source
    }

    throw @"
Inno Setup was not found (ISCC.exe).
Install Inno Setup 6 or 7 from https://jrsoftware.org/isinfo.php and re-run this script.
GitHub-hosted windows-latest runners already include Inno Setup 6.
"@
}

if ($env:OS -ne "Windows_NT") {
    throw "The Windows installer can only be built on Windows."
}

$repoRoot = Get-RepoRoot
$version = Resolve-BuildVersion -Requested $Version -RepoRoot $repoRoot
if ($version -notmatch "^\d+\.\d+\.\d+") {
    throw "Version must start with major.minor.patch (for example 1.0.0). Got: $version"
}

$numericVersion = ($version -split "[-+]", 2)[0]
$versionParts = @($numericVersion.Split("."))
while ($versionParts.Count -lt 4) {
    $versionParts += "0"
}
$versionInfo = ($versionParts[0..3] -join ".")

$publishDir = Join-Path $repoRoot "artifacts\publish"
$installerDir = Join-Path $repoRoot "artifacts\installer"
$issPath = Join-Path $repoRoot "installer\PasswordGenerator.iss"
$solution = Join-Path $repoRoot "PasswordGenerator.slnx"
$appProject = Join-Path $repoRoot "src\PasswordGenerator.App\PasswordGenerator.App.csproj"
$publishedExe = Join-Path $publishDir "PasswordGenerator.exe"

Write-Host "Password Generator installer build"
Write-Host "  Version:        $version"
Write-Host "  Configuration:  $Configuration"
Write-Host "  Repo:           $repoRoot"

if (Test-Path -LiteralPath $publishDir) {
    Remove-Item -LiteralPath $publishDir -Recurse -Force
}
if (Test-Path -LiteralPath $installerDir) {
    Remove-Item -LiteralPath $installerDir -Recurse -Force
}
New-Item -ItemType Directory -Path $publishDir | Out-Null
New-Item -ItemType Directory -Path $installerDir | Out-Null

Push-Location $repoRoot
try {
    Write-Host "`n==> Restore"
    dotnet restore $solution
    if ($LASTEXITCODE -ne 0) { throw "dotnet restore failed with exit code $LASTEXITCODE" }

    Write-Host "`n==> Build"
    dotnet build $solution -c $Configuration --no-restore -p:Version=$version
    if ($LASTEXITCODE -ne 0) { throw "dotnet build failed with exit code $LASTEXITCODE" }

    if (-not $SkipTests) {
        Write-Host "`n==> Test"
        dotnet test $solution -c $Configuration --no-build --verbosity normal
        if ($LASTEXITCODE -ne 0) { throw "dotnet test failed with exit code $LASTEXITCODE" }
    }

    Write-Host "`n==> Publish self-contained win-x64"
    dotnet publish $appProject `
        -c $Configuration `
        -r win-x64 `
        --self-contained true `
        -p:Version=$version `
        -p:PublishSingleFile=false `
        -p:PublishReadyToRun=false `
        -p:DebugType=None `
        -p:DebugSymbols=false `
        -o $publishDir
    if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed with exit code $LASTEXITCODE" }
}
finally {
    Pop-Location
}

if (-not (Test-Path -LiteralPath $publishedExe)) {
    throw "Publish succeeded but $publishedExe was not found."
}

$iscc = Find-InnoCompiler
Write-Host "`n==> Compile installer with $iscc"
& $iscc `
    "/DMyAppVersion=$version" `
    "/DMyAppVersionInfo=$versionInfo" `
    "/DPublishDir=$publishDir" `
    "/DOutputDir=$installerDir" `
    $issPath
if ($LASTEXITCODE -ne 0) { throw "ISCC failed with exit code $LASTEXITCODE" }

$setupName = "PasswordGenerator-Setup-$version-win-x64.exe"
$setupPath = Join-Path $installerDir $setupName
if (-not (Test-Path -LiteralPath $setupPath)) {
    throw "Inno Setup finished but $setupPath was not found."
}

$hash = (Get-FileHash -LiteralPath $setupPath -Algorithm SHA256).Hash.ToLowerInvariant()
$checksumPath = Join-Path $installerDir "SHA256SUMS.txt"
"$hash  $setupName" | Set-Content -LiteralPath $checksumPath -Encoding ascii

Write-Host "`nInstaller ready:"
Write-Host "  $setupPath"
Write-Host "  $checksumPath"
Write-Host "  SHA256 $hash"
