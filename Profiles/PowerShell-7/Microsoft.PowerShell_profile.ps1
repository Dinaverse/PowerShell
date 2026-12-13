# ==========================================================
# PROFIL POWERSHELL 7 - ASSISTANCE INTERACTIVE
# Environnement distinct de Windows PowerShell 5.1.
# Les commandes et exemples pedagogiques seront ajoutes
# dans des sections dediees, sans modifier le profil 5.1.
# ==========================================================

# Charger le predicteur personnalise base sur les exemples du cours.
if (Get-Module -ListAvailable -Name CoursPowerShellPredictor) {
    Import-Module CoursPowerShellPredictor -ErrorAction SilentlyContinue
}

# Acces a la documentation detaillee des six documents du cours.
$predictorModule = Get-Module CoursPowerShellPredictor
$script:CourseDocsPath = if ($predictorModule) { Join-Path (Split-Path -Parent $predictorModule.Path) 'README-COURS.md' } else { $null }

function cours {
    [CmdletBinding()]
    param([Parameter(Position = 0)][string]$Sujet = 'tout')

    if (-not $script:CourseDocsPath -or -not (Test-Path -LiteralPath $script:CourseDocsPath)) {
        Write-Error "Documentation du cours introuvable : $script:CourseDocsPath"
        return
    }

    $lignes = Get-Content -LiteralPath $script:CourseDocsPath
    if ($Sujet -in @('tout', 'all', 'complet')) {
        $lignes
        return
    }

    $motif = [regex]::Escape($Sujet)
    $debut = -1
    for ($i = 0; $i -lt $lignes.Count; $i++) {
        if ($lignes[$i] -match "^## .*?$motif") {
            $debut = $i
            break
        }
    }

    if ($debut -ge 0) {
        for ($i = $debut; $i -lt $lignes.Count; $i++) {
            if ($i -gt $debut -and $lignes[$i] -match '^## ') { break }
            $lignes[$i]
        }
    }
    else {
        Select-String -Path $script:CourseDocsPath -Pattern $Sujet -Context 1, 2
    }
}

# =========================================================================
# COMPILATION COMPLETE DES SCRIPTS POWERSHELL (LABS 4, 5 ET FORMATIF)
# =========================================================================

# SECTION 1 : TABLEAU DE BORD (FORMATIF)
function sec1 {
    Get-Process | Where-Object { $_.CPU -ne $null } | Sort-Object CPU -Descending | Select-Object -First 5 Name, CPU, Id
}
function sec2 {
    Get-Service | Where-Object Status -eq 'Stopped' | Sort-Object Name | Select-Object Name, DisplayName, Status
}
function sec3 {
    $processus = Get-Process
    $mesuresCPU = $processus | Measure-Object -Property CPU -Sum -Average
    [pscustomobject]@{ NombreProcessus = $processus.Count; CPUTotale = $mesuresCPU.Sum; CPUMoyenne = $mesuresCPU.Average }
}
function sec4 {
    Get-ChildItem 'C:\Users\Public' -File -Recurse -ErrorAction SilentlyContinue | Sort-Object LastWriteTime -Descending | Select-Object -First 5 Name, Length, LastWriteTime
}
function sec5 {
    $dir = 'C:\Temp'
    if (-not (Test-Path $dir)) { New-Item -ItemType Directory -Path $dir -Force | Out-Null }
    Get-Service | Where-Object Status -eq 'Stopped' | Select-Object Name, DisplayName, Status | Export-Csv -Path "$dir\services_stoppes.csv" -NoTypeInformation -Encoding UTF8
    Write-Host "Export reussi vers C:\Temp\services_stoppes.csv" -ForegroundColor Green
}

# SECTION 2 : LABORATOIRE 4 - CONVERTIR, IMPORTER ET EXPORTER
function lab4-process-table { Get-Process | Sort-Object -Property ProcessName -Descending | Format-Table -Property ProcessName, Id, VM, WS }
function lab4-process-html { Get-Process | ConvertTo-Html -Property ProcessName | Out-File RapportProcessus.html }
function lab4-process-html-dated {
    Get-Process | ConvertTo-Html -Property ProcessName -PostContent "<p>Rapport genere le $(Get-Date -Format 'dd/MM/yyyy HH:mm')</p>" | Out-File RapportProcessus.html -Force
    Start-Process (Resolve-Path .\RapportProcessus.html)
}
function lab4-event-sys-csv {
    $dir = 'C:\scripts'
    if (-not (Test-Path $dir)) { New-Item -ItemType Directory -Path $dir -Force | Out-Null }
    Get-EventLog -LogName System -Newest 10 | Export-Csv -Path "$dir\EvenementSysteme.csv" -NoTypeInformation
    Start-Process notepad.exe -ArgumentList "$dir\EvenementSysteme.csv"
}
function lab4-services-xml {
    $dir = 'C:\scripts'
    if (-not (Test-Path $dir)) { New-Item -ItemType Directory -Path $dir -Force | Out-Null }
    Get-Service | Select-Object Name, DisplayName, Status, CanStop | Export-Clixml -Path "$dir\Services.xml"
    Start-Process notepad.exe -ArgumentList "$dir\Services.xml"
}
function lab4-security-pipe {
    Get-EventLog -LogName Security -Newest 20 | Select-Object EventID, TimeWritten, Message | Export-Csv Securite.txt -Delimiter "|" -NoTypeInformation
    Start-Process notepad.exe -ArgumentList "Securite.txt"
}
function lab4-import-pipe { Import-Csv Securite.txt -Delimiter "|" | Select-Object -First 10 }
function lab4-security-tsv {
    Get-EventLog -LogName Security -Newest 20 | Select-Object EventID, TimeWritten, Message | Export-Csv Securite.tsv -Delimiter ([char]9) -NoTypeInformation
}

# SECTION 3 : LABORATOIRE 5 - FILTRER DES OBJETS
function lab5-event4624-html {
    Get-WinEvent -FilterHashtable @{ LogName = 'Security'; Id = 4624 } | Select-Object TimeCreated, Id, Message |
        ConvertTo-Html -Title "Rapport des evenements de securite" -PreContent "<h1>Evenements de securite - Event ID 4624</h1>" |
        Out-File -FilePath ".\RapportEvent.html" -Encoding utf8
    $fichier = (Resolve-Path .\RapportEvent.html).Path
    Start-Process msedge.exe -ArgumentList ('"' + $fichier + '"')
}
function lab5-cert-filter {
    $date = Get-Date
    Get-ChildItem -Path CERT:\ -Recurse | Where-Object {
        $_.NotBefore -lt $date -and $_.NotAfter -gt $date -and $_.HasPrivateKey -eq $false
    } | Select-Object Issuer, NotAfter, NotBefore
}
function lab5-disk-report {
    Get-Volume | Where-Object {
        $_.Size -gt 0 -and $_.SizeRemaining -gt 0 -and ($_.SizeRemaining / $_.Size) -lt 0.10
    }
}
function lab5-control-panel { Get-ControlPanelItem -Category "System and Security" }

# GUIDE DES TACHES : COMMANDES A UTILISER / A RECONNAITRE
function Show-CourseTaskGuide {
    $guide = @(
        [pscustomobject]@{ Section='Section 1'; Tache='Top 5 processus CPU (Nom, CPU, ID)'; Commandes='Get-Process, Where-Object, Sort-Object, Select-Object' }
        [pscustomobject]@{ Section='Section 2'; Tache='Services arretes tries par nom'; Commandes='Get-Service, Where-Object, Sort-Object, Select-Object' }
        [pscustomobject]@{ Section='Section 3'; Tache='Nombre de processus, CPU totale et moyenne'; Commandes='Get-Process, Measure-Object' }
        [pscustomobject]@{ Section='Section 4'; Tache='5 fichiers recents dans C:\Users\Public'; Commandes='Get-ChildItem, Sort-Object, Select-Object' }
        [pscustomobject]@{ Section='Section 5'; Tache='Exporter les services arretes en CSV'; Commandes='Get-Service, Where-Object, Export-Csv' }
        [pscustomobject]@{ Section='Lab 4.1'; Tache='Trier et afficher les processus'; Commandes='Get-Process, Sort-Object, Format-Table' }
        [pscustomobject]@{ Section='Lab 4.2-4.3'; Tache='Creer un rapport HTML'; Commandes='Get-Process, ConvertTo-Html, Out-File, Start-Process' }
        [pscustomobject]@{ Section='Lab 4.4'; Tache='Exporter les evenements Systeme en CSV'; Commandes='Get-EventLog, Export-Csv, Start-Process' }
        [pscustomobject]@{ Section='Lab 4.5'; Tache='Exporter les services en XML'; Commandes='Get-Service, Select-Object, Export-Clixml' }
        [pscustomobject]@{ Section='Lab 4.6-4.8'; Tache='Exporter et importer des fichiers delimites'; Commandes='Get-EventLog, Select-Object, Export-Csv, Import-Csv' }
        [pscustomobject]@{ Section='Lab 5.1'; Tache='Filtrer Event ID 4624 et creer HTML'; Commandes='Get-WinEvent, Select-Object, ConvertTo-Html' }
        [pscustomobject]@{ Section='Lab 5.2'; Tache='Filtrer les certificats valides'; Commandes='Get-ChildItem, Where-Object, Select-Object' }
        [pscustomobject]@{ Section='Lab 5.3'; Tache='Volumes avec moins de 10% espace libre'; Commandes='Get-Volume, Where-Object' }
        [pscustomobject]@{ Section='Lab 5.4'; Tache='Items Systeme et securite du Panneau'; Commandes='Get-ControlPanelItem' }
    )
    $guide | Format-Table -Wrap -AutoSize
}

function Show-FullCheatSheet {
    Write-Host "========================= [ AIDE-MEMOIRE GLOBAL POWERSHELL ] =========================" -ForegroundColor Cyan
    Write-Host "sec1 -> Top 5 processus CPU" -ForegroundColor Yellow
    Write-Host "sec2 -> Services arretes" -ForegroundColor Yellow
    Write-Host "sec3 -> Nombre de processus, CPU totale et moyenne" -ForegroundColor Yellow
    Write-Host "sec4 -> Top 5 fichiers recents (C:\Users\Public)" -ForegroundColor Yellow
    Write-Host "sec5 -> Export CSV des services arretes" -ForegroundColor Yellow
    Write-Host "lab4-process-table / lab4-process-html / lab4-process-html-dated" -ForegroundColor Yellow
    Write-Host "lab4-event-sys-csv / lab4-services-xml / lab4-security-pipe / lab4-import-pipe / lab4-security-tsv" -ForegroundColor Yellow
    Write-Host "lab5-event4624-html / lab5-cert-filter / lab5-disk-report / lab5-control-panel" -ForegroundColor Yellow
    Write-Host "Show-CourseTaskGuide -> Tableau des taches et commandes a utiliser" -ForegroundColor Green
    Write-Host "cours tout -> Catalogue detaille du cours" -ForegroundColor Green
    Write-Host "========================================================================================" -ForegroundColor Cyan
}

# Suggestions PSReadLine : historique et predicteurs disponibles.
if (Get-Module -ListAvailable -Name PSReadLine) {
    Import-Module PSReadLine
    Set-PSReadLineKeyHandler -Key Tab -Function MenuComplete

    # Les suggestions visuelles exigent un vrai terminal interactif.
    if ($Host.Name -eq 'ConsoleHost' -and -not [Console]::IsOutputRedirected -and -not [Console]::IsInputRedirected) {
        Set-PSReadLineOption -PredictionSource HistoryAndPlugin
        Set-PSReadLineOption -PredictionViewStyle ListView
    }
}

# L'aide-memoire reste disponible sur demande avec Show-FullCheatSheet.
