# Validation status

Repository assembly was based on a read-only inventory of the Windows PowerShell configuration and the supplied configuration document.

## Source inventory reviewed

- PowerShell 7 profile and Windows PowerShell 5.1 profile (kept separate).
- C# predictor source and module manifest.
- Existing predictor tests and verification scripts.
- Existing course reference notes.
- Original project file replaced with a portable NuGet-based project reference because it referenced a version-specific WindowsApps assembly path.

## Verified checks

- Portable .NET 10 project restore succeeded.
- PowerShell 7.6.9 Release build succeeded with 0 warnings and 0 errors.
- Module import succeeded in a fresh PowerShell 7.6.9 process.
- Predictor test script completed.
- Keyword coverage: 40/40 prefixes returned suggestions.
- Installed-predictor verification: 5/5 prefixes returned suggestions.
- PowerShell 7 parser check: 20 PowerShell source/manifest files passed.
- Windows PowerShell 5.1 parser check: the separate 5.1 profile passed.
- NuGet vulnerability audit: no vulnerable packages detected after pinning System.Net.Http.WinHttpHandler 10.0.16.
- The package pin addresses GHSA-8965-ccpx-x224; the advisory lists 10.0.16 as the fixed 10.0 release. See https://github.com/advisories/GHSA-8965-ccpx-x224.

## Deliberately excluded

- Compiled DLL/PDB files and bin/ / obj/ output.
- Timestamped profile backups and .bak files.
- Third-party modules installed locally (CompletionPredictor, PSReadLine, Az, and others).
- Course laboratory submissions, exams, handouts, screenshots, and unrelated downloads.

## Remaining manual verification

- Verify the suggestion UI in a real interactive PowerShell 7 terminal after installation.
- Verify Windows PowerShell 5.1 behavior interactively; syntax parsing alone does not prove runtime behavior.
- Review the installer before choosing to run it. No active user profile or installed module was changed by this repository creation.
