Import-Module (Join-Path $PSScriptRoot '..\Modules\CoursPowerShellPredictor\CoursPowerShellPredictor.psd1') -Force -ErrorAction Stop
$predictor = New-Object -TypeName 'Dina.PowerShell.CoursePredictor.CoursePredictor'
$client = [System.Management.Automation.Subsystem.Prediction.PredictionClient]::new('KeywordCoverage', [System.Management.Automation.Subsystem.Prediction.PredictionClientKind]::Terminal)
$prefixes = @(
    'Move-I','ForEach-','Out-File','[date]','Get-Variable','fich','dossier','copier','deplacer','renommer','supprimer','repertoire','creer','lister','afficher','chercher','taille','condition','ecrire','lire','aide','deplacer',
    'volume','libre','utilise','boucle','date','variable','tableau','filtre','export','import',
    'New-Item','Get-ChildItem','Get-Process','Get-Loc','Set-Location','lab4-','lab5-','sec'
)
$passed = 0
foreach ($prefix in $prefixes) {
    $context = [System.Management.Automation.Subsystem.Prediction.PredictionContext]::Create($prefix)
    $result = $predictor.GetSuggestion($client, $context, [System.Threading.CancellationToken]::None)
    $items = @($result.SuggestionEntries | Select-Object -First 8 -ExpandProperty SuggestionText)
    $status = if ($items.Count) { 'PASS'; $passed++ } else { 'MISS' }
    Write-Output ("--- {0} [{1}] ---" -f $prefix,$status)
    if ($items.Count) { $items | ForEach-Object { Write-Output $_ } } else { Write-Output '[aucune suggestion]' }
}
Write-Output ("TOTAL: {0}/{1} prefixes avec suggestions" -f $passed,$prefixes.Count)
if ($passed -ne $prefixes.Count) {
    throw ('Keyword coverage failed: {0}/{1} prefixes returned suggestions.' -f $passed, $prefixes.Count)
}
