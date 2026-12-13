$ErrorActionPreference = 'Stop'
Write-Output ("ENGINE: " + $PSVersionTable.PSVersion)
$manifest = (Join-Path $PSScriptRoot '..\Modules\CoursPowerShellPredictor\CoursPowerShellPredictor.psd1')
try {
    Import-Module -Name $manifest -Force -ErrorAction Stop
    Write-Output 'IMPORT_OK'
    Get-Module CoursPowerShellPredictor | Select-Object Name,Version,Path | Format-List
} catch {
    Write-Output ('IMPORT_FAILED: ' + $_.Exception.Message)
    Write-Output $_.ToString()
    exit 1
}
