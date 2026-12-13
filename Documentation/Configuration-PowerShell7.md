# Configuration PowerShell 7 — aide interactive

Cette documentation reprend la configuration décrite dans le document de référence fourni.

## Profil PowerShell 7

Emplacement de la configuration Windows d'origine :

$HOME\Documents\PowerShell\Microsoft.PowerShell_profile.ps1

Au démarrage, le profil :

- importe le module personnalisé CoursPowerShellPredictor, s'il est disponible;
- définit la fonction cours pour consulter les notes;
- charge les fonctions du formatif et des laboratoires;
- configure PSReadLine pour les suggestions dans un terminal interactif.

Le profil de Windows PowerShell 5.1 reste séparé et n'est pas remplacé par cette configuration.

## Module du cours

Dossier d'installation Windows d'origine :

$HOME\Documents\PowerShell\Modules\CoursPowerShellPredictor

Le module contient le prédicteur, son code source C#, son manifeste et sa documentation de référence.

## Suggestions dans le terminal

Paramètres PSReadLine utilisés :

- PredictionSource = HistoryAndPlugin
- PredictionViewStyle = ListView

Les suggestions sont présentées dans le terminal interactif. L'utilisateur peut parcourir, accepter, modifier ou refuser une proposition. Une suggestion n'est jamais exécutée automatiquement : l'exécution exige une action explicite avec Entrée.

## Fonctions du profil

### Formatif
- sec1 à sec5

### Laboratoire 4
- lab4-process-table
- lab4-process-html
- lab4-process-html-dated
- lab4-event-sys-csv
- lab4-services-xml
- lab4-security-pipe
- lab4-import-pipe
- lab4-security-tsv

### Laboratoire 5
- lab5-event4624-html
- lab5-cert-filter
- lab5-disk-report
- lab5-control-panel

### Aide et navigation
- Show-CourseTaskGuide : tableau des taches et commandes associees.
- Show-FullCheatSheet : index des fonctions.
- cours tout : affiche les notes complètes.
- cours <mot-cle> : recherche une section ou un sujet.

## Utilisation rapide

1. Saisir le début d'une commande sans appuyer sur Entrée pour observer les suggestions.
2. Parcourir les suggestions avec les touches fléchées.
3. Accepter une proposition seulement si elle convient.
4. Relire et modifier la commande au besoin.
5. Appuyer sur Entrée uniquement pour exécuter la commande.

~~~powershell
Show-FullCheatSheet
Show-CourseTaskGuide
cours tout
~~~

Le document de référence indique que l'aide-mémoire n'est plus affiché automatiquement à chaque ouverture. Il reste accessible avec Show-FullCheatSheet. La vérification visuelle des suggestions dans le terminal interactif était encore à effectuer au moment de la rédaction du document.
