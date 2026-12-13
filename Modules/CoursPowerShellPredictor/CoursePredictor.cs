using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Linq;
using System.Threading;
using System.Management.Automation;
using System.Management.Automation.Subsystem;
using System.Management.Automation.Subsystem.Prediction;

namespace Dina.PowerShell.CoursePredictor;

public sealed class CoursePredictor : ICommandPredictor
{
    private static readonly Guid PredictorId = new("d6c7b7e2-2f0c-4f79-a3c2-5c6e5c19a721");

    // Exemples issus des notions et travaux du cours.
    // Les commandes sont proposÃƒÂ©es, jamais exÃƒÂ©cutÃƒÂ©es automatiquement.
    private static readonly string[] Examples =
    {
        "Get-Command",
        "Get-Command *Process*",
        "Get-Alias",
        "Get-Module -ListAvailable",
        "Show-Command Get-Process",
        "Get-Help Get-Process",
        "Get-Help Get-Process -Examples",
        "Get-Help Where-Object -Detailed",
        "Get-Help Select-Object -Full",
        "Update-Help",
        "Write-Host 'Bonjour'",
        "Read-Host 'Ton nom'",
        "Clear-Host",
        "Get-Help Get-Process -Examples",
        "Get-Help Where-Object -Examples",
        "Get-Help Select-Object -Examples",
        "Get-Help Sort-Object -Examples",
        "Get-Help Measure-Object -Examples",
        "Get-Process",
        "Get-Process | Where-Object { $_.CPU -ne $null }",
        "Get-Process | Where-Object { $_.CPU -gt 10 }",
        "Get-Process | Where-Object { $_.Name -eq 'notepad' }",
        "Get-Process | Sort-Object CPU -Descending | Select-Object -First 5 Name, CPU, Id",
        "Get-Process | Measure-Object CPU -Sum -Average",
        "Get-Service | Where-Object Status -eq 'Stopped' | Sort-Object Name | Select-Object Name, DisplayName, Status",
        "Get-Service | Where-Object Status -eq 'Running' | Select-Object Name, Status",
        "Get-ChildItem C:\\Windows\\System32 | Where-Object { $_.Extension -eq '.exe' } | Measure-Object",
        "Get-ChildItem 'C:\\Users\\Public' -File -Recurse -ErrorAction SilentlyContinue | Sort-Object LastWriteTime -Descending | Select-Object -First 5 Name, Length, LastWriteTime",
        "Get-ChildItem | Sort-Object Length -Descending | Select-Object -First 10 Name, Length",
        "Get-Service win* | Format-Table -Property Name,Status -AutoSize",
        "Get-Service win* | Format-List -Property Name,DisplayName,Status",
        "Get-Service win* | Format-Wide -Column 3",
        "Get-Service win* | Format-Table -Property Name,Status | Out-File -FilePath C:\\demo\\service.txt",
        "Get-Service win* | ConvertTo-Html -Property Name,Status | Out-File -FilePath C:\\demo\\service.html",
        "Get-Service win* | Export-Csv -Path C:\\demo\\service.csv",
        "Get-Service win* | Export-Clixml -Path C:\\win.xml",
        "Get-Content C:\\win.xml",
        "Get-ChildItem -Path CERT:\\ -Recurse",
        "Get-Volume | Select-Object DriveLetter, Size, SizeRemaining, HealthStatus",
        "Get-WinEvent -FilterHashtable @{LogName='Security'; Id=4624}",
        "Get-ChildItem -Path C:\\Windows -Recurse -File",
        "[int]$total = 2000",
        "[datetime]$date = Get-Date",
        "New-Variable -Name prix -Value 40 -Description 'prix du produit'",
        "Set-Variable -Name prix -Value 1000",
        "Get-Variable",
        "$salaire.GetType().Name",
        "$i = 1; $i++",
        "$tableau = @(34, 'java', $true)",
        "$tableau[2] = 1000",
        "$a = @{ 'cle1' = 'val1'; 'cle2' = 'val2' }",
        "$a['cle1']",
        "$capitale = @{ 'France' = 'Paris'; 'Mali' = 'Bamako' }",
        "$capitale.Values",
        "Get-Process | Get-Member",
        "Where-Object { $_.Name -eq 'notepad' }",
        "Where-Object Name -eq 'notepad'",
        "Where-Object { $_.CPU -gt 10 }",
        "Where-Object { $_.Name -like 'chrome*' }",
        "Where-Object { $_.Name -match '^chrome' }",
        "Sort-Object CPU -Descending",
        "Sort-Object Length",
        "Select-Object Name, CPU, Id",
        "Select-Object -First 5",
        "Select-Object -Last 3",
        "Measure-Object",
        "Measure-Object CPU -Sum -Average",
        "Measure-Object -Minimum -Maximum",
        "Format-Table -Property Name,Status -AutoSize",
        "Format-Table -Property * -Wrap",
        "Format-Wide -Column 3",
        "Format-List -Property Name,DisplayName,Status",
        "Export-Csv -Path C:\\Temp\\services_stoppes.csv -NoTypeInformation -Encoding UTF8",
        "Export-Clixml -Path C:\\win.xml",
        "ConvertTo-Html -Property Name,Status",
        "Get-Variable",
        "New-Variable -Name prix -Value 40 -Description 'prix du produit'",
        "Set-Variable -Name prix -Value 1000",
        "Clear-Variable -Name prix",
        "Remove-Variable -Name prix",
        "[int]$total = 2000",
        "[datetime]$date = Get-Date",
        "$tableau = @(34, 'java', $true)",
        "$tableau[2] = 1000",
        "$a = @{ 'cle1' = 'val1'; 'cle2' = 'val2' }",
        "$a['cle1']",
        "$capitale = @{ 'France' = 'Paris'; 'Mali' = 'Bamako' }",
        "$capitale.Values",
        "'Dina' -in $noms",
        "$noms -contains 'Dina'",
        "$texte -replace 'ancien', 'nouveau'",
        "Get-Service | Format-Table",
        "Get-Service | Format-List",
        "Get-Service | ConvertTo-Csv",
        "Get-Service | Export-Csv -Path C:\\Temp\\services_stoppes.csv -NoTypeInformation -Encoding UTF8",
        "sec1",
        "sec2",
        "sec3",
        "sec4",
        "sec5",
        "lab4-process-table",
        "lab4-process-html",
        "lab4-process-html-dated",
        "lab4-event-sys-csv",
        "lab4-services-xml",
        "lab4-security-pipe",
        "lab4-import-pipe",
        "lab4-security-tsv",
        "lab5-event4624-html",
        "lab5-cert-filter",
        "lab5-disk-report",
        "lab5-control-panel",
        "Show-CourseTaskGuide",
        "Show-FullCheatSheet",
        "Get-Process | Sort-Object -Property ProcessName -Descending | Format-Table -Property ProcessName, Id, VM, WS",
        "Get-Process | ConvertTo-Html -Property ProcessName | Out-File RapportProcessus.html",
        "Get-EventLog -LogName System -Newest 10 | Export-Csv -Path C:\\scripts\\EvenementSysteme.csv -NoTypeInformation",
        "Get-Service | Select-Object Name, DisplayName, Status, CanStop | Export-Clixml -Path C:\\scripts\\Services.xml",
        "Get-EventLog -LogName Security -Newest 20 | Select-Object EventID, TimeWritten, Message | Export-Csv Securite.txt -Delimiter \"|\" -NoTypeInformation",
        "Import-Csv Securite.txt -Delimiter \"|\" | Select-Object -First 10",
        "Get-EventLog -LogName Security -Newest 20 | Select-Object EventID, TimeWritten, Message | Export-Csv Securite.tsv -Delimiter ([char]9) -NoTypeInformation",
        "Get-WinEvent -FilterHashtable @{ LogName = 'Security'; Id = 4624 }",
        "Get-ChildItem -Path CERT:\\\\ -Recurse | Where-Object { $_.NotBefore -lt (Get-Date) -and $_.NotAfter -gt (Get-Date) -and $_.HasPrivateKey -eq $false }",
        "Get-Volume | Where-Object { $_.Size -gt 0 -and $_.SizeRemaining -gt 0 -and ($_.SizeRemaining / $_.Size) -lt 0.10 }",
        "Get-ControlPanelItem -Category 'System and Security'",
        // LABORATOIRE 6 - Fichiers, dossiers et volumes (11 novembre 2026)
        "New-Item -Path 'C:\\Scripts' -ItemType Directory",
        "New-Item -Path 'C:\\Scripts\\Cours1','C:\\Scripts\\Cours2' -ItemType Directory",
        "New-Item -Path 'C:\\Scripts\\Cours3.txt','C:\\Scripts\\fichier1.txt' -ItemType File",
        "New-Item -Path 'C:\\Scripts\\Cours1\\D\u00E9monstrations','C:\\Scripts\\Cours1\\NotesDeCours' -ItemType Directory",
        "New-Item -Path 'C:\\Scripts\\Cours1\\D\u00E9monstrations\\D\u00E9monstration1.ps1' -ItemType File",
        "New-Item -Path 'C:\\Scripts\\Cours1\\NotesDeCours\\cours1.txt' -ItemType File",
        "Get-ChildItem -Path 'C:\\Scripts' -Filter '*.txt' -File -Recurse",
        "Copy-Item -Path 'C:\\Scripts\\Cours1\\NotesDeCours\\cours1.txt' -Destination 'C:\\Scripts'",
        "Rename-Item -Path 'C:\\Scripts\\cours1.txt' -NewName 'Introduction.txt'",
        "Get-ChildItem -Path 'C:\\Scripts' -File -Recurse | Select-Object Name | Format-List",
        "Get-Location",
        "Set-Location -Path 'C:\\'",
        "Remove-Item -Path 'C:\\Scripts\\Introduction.txt'",
        "$volume = Get-Volume -DriveLetter C",
        "$volume | Get-Member",
        "$volume.FileSystemLabel",
        "$volume | Select-Object DriveLetter, FileSystem, FileSystemLabel",
        "[math]::Round(($volume.Size - $volume.SizeRemaining) / 1GB, 2)",
        "[math]::Round($volume.SizeRemaining / 1GB, 2)",
        "[math]::Round(($volume.SizeRemaining / $volume.Size) * 100, 2)",
        "[math]::Round((($volume.Size - $volume.SizeRemaining) / $volume.Size) * 100, 2)",
        "Get-Variable -Name prix",
        "Get-Variable -Name prix -ValueOnly",
        "Get-Variable | Sort-Object Name",
        "Get-Variable -Scope Local",
        "$tableau[0]",
        "$tableau.Length",
        "$tableau.Count",
        "$tableau = @()",
        "$a = @{}",
        "$a.item('cle1')",
        "$a.cle1",
        "$capitale['Mali']",
        "foreach ($element in $tableau) { $element }",
        "ForEach-Object { $_.Name }",
        "Get-Process | ForEach-Object { $_.Name }",
        "1..10 | ForEach-Object { $_ }",
        "if ($total -gt 100) { 'Grand' } else { 'Petit' }",
        "switch ($choix) { 1 { 'Un' } 2 { 'Deux' } default { 'Autre' } }",
        "for ($i = 0; $i -lt 5; $i++) { $i }",
        "while ($i -lt 5) { $i++; $i }",
        "Get-Date",
        "[datetime]$date = Get-Date",
        "$date.ToString('dd/MM/yyyy')",
        "(Get-Date).AddDays(7)",
        "New-Item -ItemType Directory -Path 'C:\\Scripts\\NouveauDossier' -WhatIf",
        "New-Item -ItemType File -Path 'C:\\Scripts\\nouveau.txt' -WhatIf",
        "Get-Item -LiteralPath 'C:\\Scripts'",
        "Get-ChildItem -Path 'C:\\Scripts' -Directory",
        "Get-ChildItem -Path 'C:\\Scripts' -File",
        "Get-ChildItem -Path 'C:\\Scripts' -Name",
        "Get-ChildItem -Path 'C:\\Scripts' -Force",
        "Get-ChildItem -Path 'C:\\Scripts' -Recurse -File",
        "Get-ChildItem -Path 'C:\\Scripts' -Filter '*.ps1' -File -Recurse",
        "Get-ChildItem -Path 'C:\\Scripts' -Include '*.txt','*.ps1' -File -Recurse",
        "Test-Path -Path 'C:\\Scripts'",
        "Test-Path -Path 'C:\\Scripts\\cours1.txt' -PathType Leaf",
        "Join-Path -Path 'C:\\Scripts' -ChildPath 'Cours1'",
        "Split-Path -Path 'C:\\Scripts\\Cours1\\cours1.txt' -Parent",
        "Split-Path -Path 'C:\\Scripts\\Cours1\\cours1.txt' -Leaf",
        "Resolve-Path -Path 'C:\\Scripts'",
        "Copy-Item -LiteralPath 'C:\\Scripts\\source.txt' -Destination 'C:\\Scripts\\copie.txt' -WhatIf",
        "Copy-Item -Path 'C:\\Scripts\\Cours1' -Destination 'C:\\Scripts\\Sauvegarde' -Recurse -WhatIf",
        "Move-Item -Path 'C:\\Scripts\\source.txt' -Destination 'C:\\Scripts\\Archives' -WhatIf",
        "Move-Item -LiteralPath 'C:\\Scripts\\source.txt' -Destination 'C:\\Scripts\\nouveau.txt' -WhatIf",
        "Rename-Item -Path 'C:\\Scripts\\ancien.txt' -NewName 'nouveau.txt' -WhatIf",
        "Remove-Item -Path 'C:\\Scripts\\fichier.txt' -WhatIf",
        "Remove-Item -Path 'C:\\Scripts\\Temp' -Recurse -WhatIf",
        "Get-Content -Path 'C:\\Scripts\\cours1.txt'",
        "Get-Content -Path 'C:\\Scripts\\cours1.txt' -TotalCount 10",
        "Set-Content -Path 'C:\\Scripts\\sortie.txt' -Value 'Texte de test' -WhatIf",
        "Add-Content -Path 'C:\\Scripts\\sortie.txt' -Value 'Ligne ajoutee' -WhatIf",
        "Clear-Content -Path 'C:\\Scripts\\sortie.txt' -WhatIf",
        "Get-Process | Out-File -FilePath 'C:\\Temp\\processus.txt'",
        "Get-Service | Out-String -Width 200",
        "Get-Service | Out-Null",
        "Get-Service | Tee-Object -FilePath 'C:\\Temp\\services.txt'",
        "Get-Service | Export-Csv -Path 'C:\\Temp\\services.csv' -NoTypeInformation -Encoding UTF8",
        "Import-Csv -Path 'C:\\Temp\\services.csv'",
        "Get-Service | ConvertTo-Csv -NoTypeInformation",
        "Get-Service | ConvertTo-Json -Depth 4",
        "Get-Content -Path 'C:\\Temp\\services.json' | ConvertFrom-Json",
        "Get-Volume",
        "Get-Volume -DriveLetter C",
        "Get-Disk | Select-Object Number, FriendlyName, OperationalStatus, Size",
        "Get-Partition | Select-Object DiskNumber, PartitionNumber, DriveLetter, Size",
        "Get-Help Get-ChildItem -Examples",
        "Get-Help Move-Item -Examples",
        "Get-Help ForEach-Object -Examples",
        "Get-Help Out-File -Examples",    };

    private static readonly Dictionary<string, string[]> KeywordAliases = new(StringComparer.OrdinalIgnoreCase)
    {
        ["dossier"] = new[] { "New-Item -Path 'C:\\Scripts' -ItemType Directory", "Get-ChildItem -Path 'C:\\Scripts' -Directory", "Test-Path -Path 'C:\\Scripts'" },
        ["fichier"] = new[] { "New-Item -ItemType File -Path 'C:\\Scripts\\nouveau.txt' -WhatIf", "Get-ChildItem -Path 'C:\\Scripts' -File -Recurse", "Get-Content -Path 'C:\\Scripts\\cours1.txt'" },
        ["creer"] = new[] { "New-Item -Path 'C:\\Scripts' -ItemType Directory", "New-Item -ItemType File -Path 'C:\\Scripts\\nouveau.txt' -WhatIf" },
        ["copier"] = new[] { "Copy-Item -Path 'C:\\Scripts\\Cours1\\NotesDeCours\\cours1.txt' -Destination 'C:\\Scripts'", "Copy-Item -LiteralPath 'C:\\Scripts\\source.txt' -Destination 'C:\\Scripts\\copie.txt' -WhatIf" },
        ["deplacer"] = new[] { "Move-Item -Path 'C:\\Scripts\\source.txt' -Destination 'C:\\Scripts\\Archives' -WhatIf" },
        ["renommer"] = new[] { "Rename-Item -Path 'C:\\Scripts\\ancien.txt' -NewName 'nouveau.txt' -WhatIf" },
        ["supprimer"] = new[] { "Remove-Item -Path 'C:\\Scripts\\fichier.txt' -WhatIf", "Remove-Item -Path 'C:\\Scripts\\Temp' -Recurse -WhatIf" },
        ["volume"] = new[] { "$volume = Get-Volume -DriveLetter C", "$volume | Get-Member", "$volume.FileSystemLabel", "Get-Volume | Select-Object DriveLetter, Size, SizeRemaining, HealthStatus" },
        ["espace"] = new[] { "[math]::Round($volume.SizeRemaining / 1GB, 2)", "[math]::Round(($volume.Size - $volume.SizeRemaining) / 1GB, 2)" },
        ["libre"] = new[] { "[math]::Round($volume.SizeRemaining / 1GB, 2)", "[math]::Round(($volume.SizeRemaining / $volume.Size) * 100, 2)" },
        ["utilise"] = new[] { "[math]::Round(($volume.Size - $volume.SizeRemaining) / 1GB, 2)", "[math]::Round((($volume.Size - $volume.SizeRemaining) / $volume.Size) * 100, 2)" },
        ["variable"] = new[] { "Get-Variable -Name prix", "New-Variable -Name prix -Value 40 -Description 'prix du produit'", "Set-Variable -Name prix -Value 1000" },
        ["tableau"] = new[] { "$tableau = @(34, 'java', $true)", "$tableau[0]", "$tableau[2] = 1000", "$tableau.Length" },
        ["boucle"] = new[] { "foreach ($element in $tableau) { $element }", "ForEach-Object { $_.Name }", "for ($i = 0; $i -lt 5; $i++) { $i }" },
        ["filtre"] = new[] { "Where-Object { $_.Name -eq 'notepad' }", "Where-Object { $_.CPU -gt 10 }" },
        ["export"] = new[] { "Export-Csv -Path C:\\Temp\\services_stoppes.csv -NoTypeInformation -Encoding UTF8", "Get-Service | Export-Clixml -Path C:\\win.xml" },
        ["import"] = new[] { "Import-Csv -Path 'C:\\Temp\\services.csv'", "Import-Csv Securite.txt -Delimiter '|' | Select-Object -First 10" },
        ["[date]"] = new[] { "[datetime]$date = Get-Date", "Get-Date", "$date.ToString('dd/MM/yyyy')" },
        ["date"] = new[] { "Get-Date", "[datetime]$date = Get-Date", "$date.ToString('dd/MM/yyyy')" },
        ["processus"] = new[] { "Get-Process", "Get-Process | Get-Member" },
        ["service"] = new[] { "Get-Service", "Get-Service | Where-Object Status -eq 'Stopped' | Sort-Object Name" },
        ["repertoire"] = new[] { "Get-ChildItem -Path 'C:\\Scripts' -Directory", "New-Item -Path 'C:\\Scripts\\NouveauDossier' -ItemType Directory -WhatIf", "Test-Path -Path 'C:\\Scripts'" },
        ["creer"] = new[] { "New-Item -Path 'C:\\Scripts' -ItemType Directory", "New-Item -ItemType File -Path 'C:\\Scripts\\nouveau.txt' -WhatIf" },
        ["lister"] = new[] { "Get-ChildItem -Path 'C:\\Scripts'", "Get-ChildItem -Path 'C:\\Scripts' -File -Recurse", "Get-ChildItem -Path 'C:\\Scripts' -Directory" },
        ["afficher"] = new[] { "Get-Location", "Get-Volume | Select-Object DriveLetter, Size, SizeRemaining, HealthStatus", "$volume | Get-Member" },
        ["chercher"] = new[] { "Get-ChildItem -Path 'C:\\Scripts' -Filter '*.txt' -File -Recurse", "Get-Command *Process*", "Get-Variable | Sort-Object Name" },
        ["taille"] = new[] { "[math]::Round($volume.Size / 1GB, 2)", "[math]::Round(($volume.Size - $volume.SizeRemaining) / 1GB, 2)", "[math]::Round($volume.SizeRemaining / 1GB, 2)" },
        ["condition"] = new[] { "if ($total -gt 100) { 'Grand' } else { 'Petit' }", "switch ($choix) { 1 { 'Un' } 2 { 'Deux' } default { 'Autre' } }" },
        ["ecrire"] = new[] { "Set-Content -Path 'C:\\Scripts\\sortie.txt' -Value 'Texte de test' -WhatIf", "Add-Content -Path 'C:\\Scripts\\sortie.txt' -Value 'Ligne ajoutee' -WhatIf", "Write-Host 'Bonjour'" },
        ["lire"] = new[] { "Get-Content -Path 'C:\\Scripts\\cours1.txt'", "Get-Content -Path 'C:\\Scripts\\cours1.txt' -TotalCount 10", "Import-Csv -Path 'C:\\Temp\\services.csv'" },
        ["aide"] = new[] { "Get-Help Get-Process", "Get-Help Get-ChildItem -Examples", "Get-Command" }
    };
    public Guid Id => PredictorId;
    public string Name => "CoursPowerShell";
    public string Description => "Suggestions de commandes basees sur les six documents du cours PowerShell.";

    private static string NormalizeForSearch(string value)
    {
        string decomposed = value.Normalize(NormalizationForm.FormD);
        var characters = decomposed
            .Where(character => CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark);
        return new string(characters.ToArray()).Normalize(NormalizationForm.FormC);
    }

    private static bool ContainsKeyword(string text, string keyword)
    {
        string normalizedText = NormalizeForSearch(text);
        string normalizedKeyword = NormalizeForSearch(keyword);
        int index = normalizedText.IndexOf(normalizedKeyword, StringComparison.OrdinalIgnoreCase);
        while (index >= 0)
        {
            // Match only at the beginning of a token, never in the middle of a word.
            if (index == 0 || char.IsWhiteSpace(normalizedText[index - 1]) || "|({[;,".Contains(normalizedText[index - 1]) || normalizedText[index - 1] == '$')
                return true;
            index = normalizedText.IndexOf(normalizedKeyword, index + 1, StringComparison.OrdinalIgnoreCase);
        }
        return false;
    }
    public SuggestionPackage GetSuggestion(PredictionClient client, PredictionContext context, CancellationToken cancellationToken)
    {
        string input = context.InputAst.Extent.Text;
        if (string.IsNullOrWhiteSpace(input) || cancellationToken.IsCancellationRequested)
            return default!;

        input = input.Trim();
        if (input.Length < 2)
            return default!;

        var matches = new List<string>();

        string searchInput = NormalizeForSearch(input);

        foreach (var keyword in KeywordAliases)
        {
            if (NormalizeForSearch(keyword.Key).StartsWith(searchInput, StringComparison.OrdinalIgnoreCase))
                matches.AddRange(keyword.Value);
        }

        matches.AddRange(Examples.Where(example => ContainsKeyword(example, searchInput)
            && !NormalizeForSearch(example).Equals(searchInput, StringComparison.OrdinalIgnoreCase)));
        var suggestions = matches
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderByDescending(example => NormalizeForSearch(example).StartsWith(searchInput, StringComparison.OrdinalIgnoreCase))

            .Take(8)
            .Select(example => new PredictiveSuggestion(example))
            .ToList();

        return suggestions.Count == 0 ? default! : new SuggestionPackage(suggestions);


    }

    public bool CanAcceptFeedback(PredictionClient client, PredictorFeedbackKind feedback) => false;
    public void OnSuggestionDisplayed(PredictionClient client, uint session, int countOrIndex) { }
    public void OnSuggestionAccepted(PredictionClient client, uint session, string acceptedSuggestion) { }
    public void OnCommandLineAccepted(PredictionClient client, IReadOnlyList<string> history) { }
    public void OnCommandLineExecuted(PredictionClient client, string commandLine, bool success) { }
}

public sealed class Init : IModuleAssemblyInitializer, IModuleAssemblyCleanup
{
    private static readonly Guid PredictorId = new("d6c7b7e2-2f0c-4f79-a3c2-5c6e5c19a721");

    public void OnImport()
    {
        SubsystemManager.RegisterSubsystem(SubsystemKind.CommandPredictor, new CoursePredictor());
    }

    public void OnRemove(PSModuleInfo psModuleInfo)
    {
        SubsystemManager.UnregisterSubsystem(SubsystemKind.CommandPredictor, PredictorId);
    }
}
