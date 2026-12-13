# PowerShell validation matrix

This document describes the automated checks for the repository. The matrix is intentionally read-only with respect to a developer workstation.

## Automated checks

| Check | Runtime | What it verifies | Executes project scripts? |
|---|---|---|---|
| Syntax compatibility | Windows PowerShell 5.1 | Parses every tracked `.ps1`, `.psm1`, and `.psd1` file | No |
| Syntax compatibility | PowerShell 7 | Parses every tracked `.ps1`, `.psm1`, and `.psd1` file | No |
| Module manifest metadata | PowerShell 7.6+ | Reads manifest data and checks version, minimum PowerShell version, and root-module declaration | No module import |
| Full module manifest validation | PowerShell 7.6+ / .NET 10 | Existing CI runs `Test-ModuleManifest` after building the module DLL | No module import in this step |
| Static analysis | PowerShell 7 on an ephemeral GitHub runner | Runs PSScriptAnalyzer and uploads a report | Analyzer only; repository scripts are not invoked |
| Build and functional tests | PowerShell 7.6 / .NET 10 | Existing build, import, predictor, and course-example tests | Yes, only the existing dedicated test scripts |

The compatibility workflow runs on pushes, pull requests, manual dispatch, and a weekly schedule. Static-analysis findings are reported as an artifact rather than being made newly blocking for existing code. The existing `.github/workflows/ci.yml` remains the authority for build and functional tests.

## Profile and installation safety

- Windows PowerShell 5.1 and PowerShell 7 profiles are separate and must remain separate.
- CI never dot-sources either profile and never writes to `$PROFILE`.
- CI never invokes `Install/Install-PowerShellConfiguration.ps1`.
- The installer is opt-in and can replace the current user's PowerShell 7 profile; it backs up an existing destination before replacement. Review it before any manual execution.
- PSScriptAnalyzer is installed only in the disposable GitHub-hosted runner, not on a developer computer.
- No profile, local module path, or workstation configuration is changed by these workflows.

## Compatibility interpretation

The `CoursPowerShellPredictor` module manifest declares `PowerShellVersion = '7.6'`. Therefore Windows PowerShell 5.1 is used for repository-wide syntax parsing only; the module is not imported or expected to run there. A successful parser check does not prove runtime compatibility. Runtime behavior for the predictor is covered by the existing PowerShell 7.6+ CI tests.

## Reviewing results

1. Open the **Actions** tab of the repository.
2. Select **PowerShell compatibility and static analysis** for parser and manifest results.
3. Download the `psscriptanalyzer-report` artifact to review analyzer findings.
4. Select **Build and test PowerShell module** for the existing .NET build and functional test results.

A green syntax job means the tracked files parse under that runtime. It does not mean every script is safe to execute or that a profile installation has been tested.
