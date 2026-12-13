# PowerShell

Public repository for PowerShell profiles, the CoursPowerShellPredictor module, reusable scripts, tests, and configuration notes.

The initial snapshot documents the existing Windows setup for PowerShell 7 and Windows PowerShell 5.1. The two profiles remain separate; the PowerShell 5.1 profile is not loaded by PowerShell 7, or vice versa.

## What is included

- Profiles/PowerShell-7/ — interactive PowerShell 7 profile, course helper functions, and PSReadLine configuration.
- Profiles/Windows-PowerShell-5.1/ — separate Windows PowerShell 5.1 profile.
- Modules/CoursPowerShellPredictor/ — C# source, module manifest, project file, changelog, and course reference notes.
- Tests/ — import, keyword-coverage, and predictor verification scripts.
- Install/ — installation helper that backs up existing profiles before replacing them.
- Documentation/ — configuration and validation notes.

## PowerShell 7 behavior

The profile imports CoursPowerShellPredictor when installed and configures PSReadLine for an interactive terminal:

- PredictionSource = HistoryAndPlugin
- PredictionViewStyle = ListView

Suggestions are not executed automatically. A suggested command remains editable and runs only after the user explicitly presses Enter.

The profile also provides cours, sec1–sec5, the Lab 4 and Lab 5 helper functions, Show-CourseTaskGuide, and Show-FullCheatSheet.

## Build and install

Requirements for the predictor module:

- PowerShell 7.6 or later (the current project targets PowerShell 7.6.9 / .NET 10).
- .NET 10 SDK.
- Internet access for the initial NuGet package restore.

From the repository root, build the module:

~~~powershell
dotnet build .\Modules\CoursPowerShellPredictor\CoursPowerShellPredictor.csproj -c Release
~~~

To install the module and the PowerShell 7 profile for the current user:

~~~powershell
.\Install\Install-PowerShellConfiguration.ps1
~~~

To also install the separate Windows PowerShell 5.1 profile:

~~~powershell
.\Install\Install-PowerShellConfiguration.ps1 -InstallWindowsPowerShell51Profile
~~~

The installer creates timestamped backups before replacing an existing profile. Review the script before running it. Installation is opt-in; cloning this repository does not change the local PowerShell configuration.

## Quick reference

In PowerShell 7:

~~~powershell
Show-FullCheatSheet
Show-CourseTaskGuide
cours tout
~~~

See Documentation/Configuration-PowerShell7.md, the module changelog, and LICENSING.md.

## Scope and status

This repository is a source-controlled reference and development project. It does not contain compiled DLLs, build output, backups, third-party PowerShell modules, or submitted laboratory documents. The course-notes file is retained as reference material but is excluded from the repository's license grant; see LICENSING.md.

## Contributing

Keep PowerShell 5.1 and PowerShell 7 compatibility explicit. Add tests for changes to the predictor, avoid machine-specific absolute paths, and never commit credentials, personal data, compiled artifacts, or unreviewed course submissions.
