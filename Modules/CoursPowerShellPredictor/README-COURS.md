# Aide-memoire PowerShell - cours 420-5SP-BB

Ce document rassemble les notions et exemples de travail des six documents du cours. Le predicteur propose des lignes de commande a partir de ce catalogue; il ne les execute jamais automatiquement.

## 1. Environnement et decouverte

```powershell
Get-Command
Get-Command *Process*
Get-Alias
Get-Module -ListAvailable
Show-Command Get-Process
Write-Host "Bonjour"
$nom = Read-Host "Ton nom"
Clear-Host
```

## 2. Systeme d'aide

```powershell
Get-Help Get-Process
Get-Help Get-Process -Examples
Get-Help Where-Object -Detailed
Get-Help Select-Object -Full
Update-Help
```

## 3. Variables, types et portees

```powershell
[int]$total = 2000
[datetime]$date = Get-Date
New-Variable -Name prix -Value 40 -Description 'prix du produit'
Set-Variable -Name prix -Value 1000
Get-Variable
$prix.GetType().Name
$i = 1
$i++
$j = 5
$j--
Clear-Variable -Name prix
Remove-Variable -Name prix
```

Attention : Clear-Variable vide la valeur, tandis que Remove-Variable supprime la variable.

## 4. Tableaux et Hashtable

```powershell
$tableau = 34, "java", $true
$tableau[0]
$tableau[2] = 1000
$tableau = @()
$a = @{}
$a = @{"cle1"="val1";"cle2"="val2"}
$a["cle1"]
$a.item("cle1")
$a.cle1
$capitale = @{"France"="Paris";"Mali"="Bamako"}
$capitale["Mali"]
$capitale.Values
```

## 5. Pipelines et affichage

```powershell
Get-Process notepad
Get-Service | Get-Member
Get-Service | Format-Table
Get-Service | Format-Table -Property Name,Status
Get-Service | Format-Table -Property Name,Status -AutoSize
Get-Service | Format-Table -Property * -Wrap
Get-Service | Format-Wide
Get-Service | Format-Wide -Column 3
Get-Service | Format-List
Get-Service | Format-List -Property Name,DisplayName,Status
Get-Service | Format-List -Property N*, M*
```

## 6. Filtres et operateurs

Syntaxe classique et simplifiee :

```powershell
Get-Process | Where-Object { $_.Name -eq "notepad" }
Get-Process | Where-Object Name -eq "notepad"
Get-Process | Where-Object { $_.CPU -gt 10 }
Get-Process | Where-Object { $_.Name -like "chrome*" }
Get-ChildItem | Sort-Object Length
Get-Process | Select-Object Name, CPU
Get-Process | Select-Object -First 5
Get-Process | Select-Object -Last 3
Get-Process | Measure-Object CPU -Sum -Average
Get-ChildItem C:\Windows\System32 | Where-Object { $_.Extension -eq ".exe" } | Measure-Object
```

Operateurs a connaitre : -eq, -ne, -gt, -lt, -ge, -le, -like, -notlike, -match, -notmatch, -contains, -notcontains, -in, -notin et -replace. Les comparaisons sont insensibles a la casse par defaut; les variantes -ceq, -cne, -clike et -cmatch sont sensibles a la casse.

## 7. Rapports et exportations

```powershell
Get-Service win* | Format-Table -Property Name,Status | Out-File -FilePath C:\demo\service.txt
Get-Service win* | ConvertTo-Html -Property Name,Status | Out-File -FilePath C:\demo\service.html
Get-Service win* | ConvertTo-Html -Property Name,Status -Title HTML -PreContent (Get-Date) -PostContent Merci | Out-File -FilePath C:\demo\service.html
Get-Service win* | ConvertTo-Csv
Get-Service win* | Export-Csv -Path C:\demo\service.csv
Get-Service win* | Export-Clixml -Path C:\win.xml
Get-Content C:\win.xml
```

## 8. Formatif - tableau de bord du professeur

1. Top 5 processus CPU :

```powershell
Get-Process | Where-Object { $_.CPU -ne $null } | Sort-Object CPU -Descending | Select-Object -First 5 Name, CPU, Id
```

2. Services arretes tries par nom :

```powershell
Get-Service | Where-Object Status -eq 'Stopped' | Sort-Object Name | Select-Object Name, DisplayName, Status
```

3. Nombre de processus, somme et moyenne CPU :

```powershell
Get-Process | Measure-Object CPU -Sum -Average
```

Pour obtenir aussi le nombre, ajouter le parametre -Count :

```powershell
Get-Process | Measure-Object CPU -Sum -Average -Count
```

4. Cinq fichiers les plus recents de C:\Users\Public :

```powershell
Get-ChildItem 'C:\Users\Public' -File -Recurse -ErrorAction SilentlyContinue | Sort-Object LastWriteTime -Descending | Select-Object -First 5 Name, Length, LastWriteTime
```

5. Export des services arretes :

```powershell
Get-Service | Where-Object Status -eq 'Stopped' | Export-Csv -Path 'C:\Temp\services_stoppes.csv' -NoTypeInformation -Encoding UTF8
```

## 9. Fournisseurs et exploration Windows

```powershell
Get-ChildItem -Path CERT:\ -Recurse
Get-Volume | Select-Object DriveLetter, Size, SizeRemaining, HealthStatus
Get-WinEvent -FilterHashtable @{LogName='Security'; Id=4624}
Get-ChildItem -Path 'C:\Windows' -Recurse -File
```

Note : la lecture du journal Security peut necessiter des droits eleves. Les commandes de recherche recursive peuvent prendre du temps.


## 10. Laboratoire 6 - Fichiers, dossiers et volumes (11 novembre 2026)

Les commandes suivent les 19 tÃ¢ches du document fourni. Elles utilisent C:\Scripts comme racine demandÃ©e.

### 10.1 Fichiers et dossiers

**1. CrÃ©er C:\Scripts :**

    New-Item -Path 'C:\Scripts' -ItemType Directory

**2. CrÃ©er les deux rÃ©pertoires et les deux fichiers dans Scripts :**

    New-Item -Path 'C:\Scripts\Cours1','C:\Scripts\Cours2' -ItemType Directory
    New-Item -Path 'C:\Scripts\Cours3.txt','C:\Scripts\fichier1.txt' -ItemType File

**3. CrÃ©er les sous-rÃ©pertoires dans Cours1 :**

    New-Item -Path 'C:\Scripts\Cours1\DÃ©monstrations','C:\Scripts\Cours1\NotesDeCours' -ItemType Directory

**4. CrÃ©er DÃ©monstration1.ps1 :**

    New-Item -Path 'C:\Scripts\Cours1\DÃ©monstrations\DÃ©monstration1.ps1' -ItemType File

**5. CrÃ©er cours1.txt :**

    New-Item -Path 'C:\Scripts\Cours1\NotesDeCours\cours1.txt' -ItemType File

**6. Afficher les fichiers .txt dans Scripts et toute son arborescence :**

    Get-ChildItem -Path 'C:\Scripts' -Filter '*.txt' -File -Recurse

**7. Copier cours1.txt dans Scripts :**

    Copy-Item -Path 'C:\Scripts\Cours1\NotesDeCours\cours1.txt' -Destination 'C:\Scripts'

**8. Renommer le fichier original en Introduction.txt :**

    Rename-Item -Path 'C:\Scripts\cours1.txt' -NewName 'Introduction.txt'

La copie crÃ©Ã©e Ã  la tÃ¢che 7 dans Scripts est celle qui est renommÃ©e ici. Le fichier original reste dans NotesDeCours.

**9. Afficher uniquement les noms de tous les fichiers sous forme de liste :**

    Get-ChildItem -Path 'C:\Scripts' -File -Recurse | Select-Object Name | Format-List

**10. Afficher le rÃ©pertoire actif :**

    Get-Location

**11. Se positionner Ã  la racine de C :**

    Set-Location -Path 'C:\'

**12. Supprimer Introduction.txt :**

    Remove-Item -Path 'C:\Scripts\Introduction.txt'

Attention : Remove-Item supprime le fichier. VÃ©rifier le chemin avant d'exÃ©cuter la commande.

### 10.2 Volumes

**13. Mettre le volume C dans $volume :**

    $volume = Get-Volume -DriveLetter C

**14. Afficher les propriÃ©tÃ©s et mÃ©thodes :**

    $volume | Get-Member

**15. Afficher le libellÃ© du volume :**

    $volume.FileSystemLabel

L'Ã©noncÃ© dit Â« description Â» sans nommer une propriÃ©tÃ©. FileSystemLabel affiche le nom/label du systÃ¨me de fichiers; Get-Member permet de vÃ©rifier les propriÃ©tÃ©s disponibles.

**16. Taille utilisÃ©e en Go :**

    [math]::Round(($volume.Size - $volume.SizeRemaining) / 1GB, 2)

**17. Taille libre en Go :**

    [math]::Round($volume.SizeRemaining / 1GB, 2)

**18. Pourcentage d'espace libre :**

    [math]::Round(($volume.SizeRemaining / $volume.Size) * 100, 2)

**19. Pourcentage d'espace utilisÃ© :**

    [math]::Round((($volume.Size - $volume.SizeRemaining) / $volume.Size) * 100, 2)

Les calculs supposent que $volume.Size est supÃ©rieur Ã  zÃ©ro. 1GB est l'unitÃ© PowerShell utilisÃ©e pour convertir les octets en gibioctets.

## Utilisation du predicteur

Dans une session PowerShell 7 interactive, commence a taper un prefixe comme `Get-Process`, `Where-Object`, `Format-Table` ou `$tableau`. Les propositions du cours apparaissent si la fonctionnalite de prediction est prise en charge par le terminal. Appuie sur la fleche droite pour accepter une suggestion en ligne; dans ListView, utilise les fleches pour choisir.




## Recherche par mots-clÃ©s (amÃ©lioration du prÃ©dicteur)

Le prÃ©dicteur accepte maintenant des prÃ©fixes franÃ§ais et des variantes sans accents. Exemples : rÃ©pertoire, crÃ©er, lister, afficher, chercher, copier, dÃ©placer, renommer, supprimer, taille, libre, utilisÃ©, boucle, condition, Ã©crire, lire, aide, variable, tableau et volume.

La recherche privilÃ©gie le dÃ©but des mots et des commandes pour Ã©viter les correspondances au milieu d'un mot. Les propositions restent du texte : elles ne sont jamais exÃ©cutÃ©es automatiquement. Les commandes destructrices ou qui modifient des fichiers sont proposÃ©es avec -WhatIf dans les exemples de dÃ©monstration lorsque c'est pertinent.


## 11. Ã‰tat technique du prÃ©dicteur â€” 11 novembre 2026

Le prÃ©dicteur a Ã©tÃ© amÃ©liorÃ© et validÃ© sur l'hÃ´te Windows DESKTOP-IGLRCFT avec PowerShell 7.6.9. Le manifeste CoursPowerShellPredictor.psd1 charge maintenant CoursPowerShellPredictor-v2.dll. L'ancien CoursPowerShellPredictor.dll est conservÃ© comme version prÃ©cÃ©dente.

- CompatibilitÃ© : PowerShell 7.2 ou plus rÃ©cent; non compatible avec Windows PowerShell 5.1.
- Recherche : mots-clÃ©s franÃ§ais, recherche sans tenir compte des accents, prioritÃ© aux prÃ©fixes et rejet des fragments situÃ©s au milieu d'un mot.
- SÃ©curitÃ© : les suggestions restent du texte et ne sont jamais exÃ©cutÃ©es automatiquement; certains exemples de modification utilisent -WhatIf.
- Tests : compilation Release (0 avertissement, 0 erreur), tests ciblÃ©s 12/12, couverture des mots-clÃ©s 40/40 et import du manifeste vÃ©rifiÃ© dans un nouveau processus PowerShell 7.
- Limite : le test d'affichage interactif dans un nouvel onglet PowerShell 7 reste Ã  faire.

Pour activer dans un nouvel onglet PowerShell 7.6.9 (pas dans PS 5.1) :

    Import-Module CoursPowerShellPredictor -Force
    Get-Module CoursPowerShellPredictor | Select-Object Name, Path

Le chemin affichÃ© doit se terminer par CoursPowerShellPredictor-v2.dll.

DÃ©tails, preuves de test et procÃ©dure de retour arriÃ¨re : PREDICTOR-CHANGELOG-2026-11-11.md.
Sauvegarde prÃ©-amÃ©lioration : Une sauvegarde locale a été conservée séparément du dépôt.
