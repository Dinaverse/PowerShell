# Aide documentaire du cours 420-5SP-BB pour Windows PowerShell 5.1
# Affichage en texte simple : aucune couleur ni modification de PSReadLine.

$script:CourseDocsPath = Join-Path $PSScriptRoot 'README-COURS.md'

function cours {
    [CmdletBinding()]
    param(
        [Parameter(Position = 0)]
        [string]$Sujet = 'tout'
    )

    if (-not (Test-Path -LiteralPath $script:CourseDocsPath)) {
        Write-Error "Documentation introuvable : $script:CourseDocsPath"
        return
    }

    $lignes = Get-Content -LiteralPath $script:CourseDocsPath

    if ($Sujet -in @('tout', 'all', 'complet')) {
        $lignes
        return
    }

    if ($Sujet -in @('aide', 'index', 'sections')) {
        $lignes | Where-Object { $_ -match '^## ' }
        return
    }

    $motif = switch -Regex ($Sujet.ToLowerInvariant()) {
        '^(environnement|decouverte|commandes)$' { 'Environnement et decouverte'; break }
        '^(help|aide)$' { 'Systeme d.aide'; break }
        '^(variable|variables|types)$' { 'Variables'; break }
        '^(tableau|tableaux|hashtable)$' { 'Tableaux'; break }
        '^(pipeline|pipelines|affichage)$' { 'Pipelines'; break }
        '^(filtre|filtres|operateur|operateurs)$' { 'Filtres et operateurs'; break }
        '^(rapport|rapports|export|exportations)$' { 'Rapports et exportations'; break }
        '^(formatif|examen|tableau de bord)$' { 'Formatif'; break }
        '^(fournisseur|fournisseurs|windows)$' { 'Fournisseurs'; break }
        default { [regex]::Escape($Sujet) }
    }

    $debut = -1
    for ($i = 0; $i -lt $lignes.Count; $i++) {
        if ($lignes[$i] -match ('^## .*' + $motif)) {
            $debut = $i
            break
        }
    }

    if ($debut -lt 0) {
        Write-Output "Section introuvable : $Sujet"
        Write-Output "Tape cours aide pour afficher les sections disponibles."
        return
    }

    for ($i = $debut; $i -lt $lignes.Count; $i++) {
        if ($i -gt $debut -and $lignes[$i] -match '^## ') { break }
        $lignes[$i]
    }
}

# Suggestions automatiques dans Windows PowerShell 5.1.
# La source History fonctionne en 5.1; les plugins personnalises exigent PowerShell 7.2+.
if ($Host.Name -eq 'ConsoleHost' -and -not [Console]::IsOutputRedirected -and -not [Console]::IsInputRedirected) {
    try {
        Import-Module PSReadLine -MinimumVersion 2.1.0 -ErrorAction Stop
        Set-PSReadLineOption -PredictionSource History -PredictionViewStyle ListView
        Set-PSReadLineKeyHandler -Key Tab -Function MenuComplete
    }
    catch {
        Write-Warning ("Suggestions PSReadLine indisponibles dans ce terminal : " + $_.Exception.Message)
    }
}
