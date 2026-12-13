# Installs the CoursPowerShellPredictor module and selected profile templates.
[CmdletBinding()]
param(
    [switch]$InstallWindowsPowerShell51Profile
)

$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path -Parent $PSScriptRoot
$moduleName = 'CoursPowerShellPredictor'
$moduleSource = Join-Path $repoRoot "Modules/$moduleName"
$documents = [Environment]::GetFolderPath('MyDocuments')
$moduleTarget = Join-Path $documents "PowerShell/Modules/$moduleName"
$buildOutput = Join-Path ([System.IO.Path]::GetTempPath()) ("$moduleName-build-" + [guid]::NewGuid().ToString('N'))

if ($PSVersionTable.PSVersion.Major -lt 7) {
    throw 'Run this installer from PowerShell 7 or later.'
}
if ($PSVersionTable.PSVersion -lt [version]'7.6') {
    throw 'PowerShell 7.6 or later is required by the .NET 10 predictor build.'
}
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw '.NET 10 SDK is required. Install it before building the predictor module.'
}

New-Item -ItemType Directory -Path $buildOutput -Force | Out-Null
try {
    dotnet build (Join-Path $moduleSource "$moduleName.csproj") -c Release -o $buildOutput
    if ($LASTEXITCODE -ne 0) { throw "dotnet build failed with exit code $LASTEXITCODE" }

    New-Item -ItemType Directory -Path $moduleTarget -Force | Out-Null
    Copy-Item (Join-Path $buildOutput "$moduleName.dll") $moduleTarget -Force
    Copy-Item (Join-Path $moduleSource "$moduleName.psd1") $moduleTarget -Force
    Copy-Item (Join-Path $moduleSource 'README-COURS.md') $moduleTarget -Force
}
finally {
    Remove-Item $buildOutput -Recurse -Force -ErrorAction SilentlyContinue
}

function Backup-And-InstallProfile {
    param([string]$Source, [string]$Destination)

    if (Test-Path -LiteralPath $Destination) {
        $stamp = Get-Date -Format 'yyyyMMdd-HHmmss'
        Copy-Item -LiteralPath $Destination -Destination "$Destination.$stamp.bak" -Force
    }
    $parent = Split-Path -Parent $Destination
    New-Item -ItemType Directory -Path $parent -Force | Out-Null
    Copy-Item -LiteralPath $Source -Destination $Destination -Force
    Write-Host "Installed profile: $Destination"
}

$ps7Profile = Join-Path $repoRoot 'Profiles/PowerShell-7/Microsoft.PowerShell_profile.ps1'
Backup-And-InstallProfile -Source $ps7Profile -Destination $PROFILE.CurrentUserAllHosts

if ($InstallWindowsPowerShell51Profile) {
    $ps51Root = Join-Path $documents 'WindowsPowerShell'
    $ps51Profile = Join-Path $repoRoot 'Profiles/Windows-PowerShell-5.1/Microsoft.PowerShell_profile.ps1'
    Backup-And-InstallProfile -Source $ps51Profile -Destination (Join-Path $ps51Root 'Microsoft.PowerShell_profile.ps1')
    Copy-Item (Join-Path $moduleSource 'README-COURS.md') $ps51Root -Force
}

Write-Host "Installed $moduleName and PowerShell 7 profile. Open a new PowerShell 7 terminal to verify."
