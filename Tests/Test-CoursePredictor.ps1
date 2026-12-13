Import-Module (Join-Path $PSScriptRoot '..\Modules\CoursPowerShellPredictor\CoursPowerShellPredictor.psd1') -ErrorAction Stop
$predictor = (New-Object -TypeName 'Dina.PowerShell.CoursePredictor.CoursePredictor')
$client = [System.Management.Automation.Subsystem.Prediction.PredictionClient]::new('Test', [System.Management.Automation.Subsystem.Prediction.PredictionClientKind]::Terminal)
$prefixes = @(
    'Get-Help', 'Get-Process', 'Where-Object', 'Sort-Object', 'Format-Table', '$tableau',
    'New-Item', 'Get-ChildItem', 'Copy-Item', 'Rename-Item', 'Remove-Item',
    'Get-Loc', 'Set-Location', '$volume', '[math]::Round'
)
foreach ($prefix in $prefixes) {
    Write-Output ("--- Suggestions pour : " + $prefix + " ---")
    $context = [System.Management.Automation.Subsystem.Prediction.PredictionContext]::Create($prefix)
    $result = $predictor.GetSuggestion($client, $context, [System.Threading.CancellationToken]::None)
    if ($result) { $result.SuggestionEntries | Select-Object -First 8 -ExpandProperty SuggestionText }
    else { 'Aucune suggestion pour ce prefixe.' }
}
