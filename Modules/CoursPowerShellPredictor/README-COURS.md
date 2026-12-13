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


## 10. Laboratoire 6 - Fichiers, dossiers et volumes

Les commandes suivantes reprennent les 19 taches du laboratoire. La racine de travail est C:\Scripts.

### 10.1 Fichiers et dossiers

**1. Creer C:\Scripts :**

    New-Item -Path 'C:\Scripts' -ItemType Directory

**2. Creer deux repertoires et deux fichiers :**

    New-Item -Path 'C:\Scripts\Cours1','C:\Scripts\Cours2' -ItemType Directory
    New-Item -Path 'C:\Scripts\Cours3.txt','C:\Scripts\fichier1.txt' -ItemType File

**3. Creer les sous-repertoires dans Cours1 :**

    New-Item -Path 'C:\Scripts\Cours1\Demonstrations','C:\Scripts\Cours1\NotesDeCours' -ItemType Directory

**4. Creer Demonstration1.ps1 :**

    New-Item -Path 'C:\Scripts\Cours1\Demonstrations\Demonstration1.ps1' -ItemType File

**5. Creer cours1.txt :**

    New-Item -Path 'C:\Scripts\Cours1\NotesDeCours\cours1.txt' -ItemType File

**6. Afficher les fichiers .txt dans Scripts et toute son arborescence :**

    Get-ChildItem -Path 'C:\Scripts' -Filter '*.txt' -File -Recurse

**7. Copier cours1.txt dans Scripts :**

    Copy-Item -Path 'C:\Scripts\Cours1\NotesDeCours\cours1.txt' -Destination 'C:\Scripts'

**8. Renommer la copie en Introduction.txt :**

    Rename-Item -Path 'C:\Scripts\cours1.txt' -NewName 'Introduction.txt'

**9. Afficher uniquement les noms de tous les fichiers sous forme de liste :**

    Get-ChildItem -Path 'C:\Scripts' -File -Recurse | Select-Object Name | Format-List

**10. Afficher le repertoire actif :**

    Get-Location

**11. Se positionner a la racine de C :**

    Set-Location -Path 'C:\'

**12. Supprimer Introduction.txt :**

    Remove-Item -Path 'C:\Scripts\Introduction.txt'

Attention : Remove-Item supprime le fichier. Verifier le chemin avant d'executer la commande.

### 10.2 Volumes

**13. Mettre le volume C dans $volume :**

    $volume = Get-Volume -DriveLetter C

**14. Afficher les proprietes et methodes :**

    $volume | Get-Member

**15. Afficher le libelle du volume :**

    $volume.FileSystemLabel

Get-Member permet de verifier les proprietes disponibles.

**16. Taille utilisee en Go :**

    [math]::Round(($volume.Size - $volume.SizeRemaining) / 1GB, 2)

**17. Taille libre en Go :**

    [math]::Round($volume.SizeRemaining / 1GB, 2)

**18. Pourcentage d'espace libre :**

    [math]::Round(($volume.SizeRemaining / $volume.Size) * 100, 2)

**19. Pourcentage d'espace utilise :**

    [math]::Round((($volume.Size - $volume.SizeRemaining) / $volume.Size) * 100, 2)

Les calculs supposent que $volume.Size est superieur a zero. 1GB est l'unite PowerShell utilisee pour convertir les octets en gibioctets.

## 11. Recherche par mots-cles

Le predicteur accepte des prefixes francais et des variantes sans accents. Exemples : repertoire, creer, lister, afficher, chercher, copier, deplacer, renommer, supprimer, taille, libre, utilise, boucle, condition, ecrire, lire, aide, variable, tableau et volume.

La recherche privilegie le debut des mots et des commandes pour eviter les correspondances au milieu d'un mot. Les propositions restent du texte : elles ne sont jamais executees automatiquement. Les exemples qui modifient des fichiers utilisent -WhatIf lorsque c'est pertinent.

## 12. Etat technique du predicteur - 12 decembre 2026

Le projet source est organise dans ce depot. La compilation cible PowerShell 7.6.9 et .NET 10. Le manifeste charge CoursPowerShellPredictor.dll, produit par le projet C#.

- Compatibilite : PowerShell 7.6 ou plus recent; le module n'est pas compatible avec Windows PowerShell 5.1.
- Recherche : mots-cles francais, recherche sans tenir compte des accents et priorite aux prefixes.
- Securite : les suggestions restent du texte et ne sont jamais executees automatiquement.
- Tests : import du module reussi; couverture des mots-cles 40/40; verification ciblee 5/5.
- Dependances : System.Net.Http.WinHttpHandler 10.0.16 est verrouille dans le projet pour eviter la version vulnerable anterieure.
- Limite : l'affichage visuel des suggestions dans un terminal interactif doit encore etre confirme apres installation.

Dans une nouvelle session PowerShell 7 :

    Import-Module CoursPowerShellPredictor -Force
    Get-Module CoursPowerShellPredictor | Select-Object Name, Path

Ne pas importer ce module dans Windows PowerShell 5.1.