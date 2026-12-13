$ErrorActionPreference = 'Stop'
$module = Join-Path $PSScriptRoot '..\Modules\CoursPowerShellPredictor\CoursPowerShellPredictor.psd1'
Import-Module $module -Force -ErrorAction Stop
$predictor = (New-Object -TypeName 'Dina.PowerShell.CoursePredictor.CoursePredictor')
$client = [System.Management.Automation.Subsystem.Prediction.PredictionClient]::new('InstalledCheck', [System.Management.Automation.Subsystem.Prediction.PredictionClientKind]::Terminal)
$prefixes = @('reper','deplacer','ecrire','Get-Ch','Move-I')
foreach ($prefix in $prefixes) {
    $context = [System.Management.Automation.Subsystem.Prediction.PredictionContext]::Create($prefix)
    $result = $predictor.GetSuggestion($client, $context, [Threading.CancellationToken]::None)
    $items = @($result.SuggestionEntries | ForEach-Object SuggestionText | Where-Object { $_ })
    if ($items.Count -eq 0) { throw "No suggestion for $prefix" }
    Write-Output ("PASS {0} => {1}" -f $prefix,$items[0])
}
