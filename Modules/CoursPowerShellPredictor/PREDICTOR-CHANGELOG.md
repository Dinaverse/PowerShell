# CoursPowerShellPredictor — changelog

## 2026-11-11 — predictor improvements

- Added French keyword aliases for common file, directory, listing, search, help, and pipeline operations.
- Added accent-insensitive matching so accented and unaccented inputs can resolve to the same keyword.
- Prefer keyword prefixes rather than arbitrary fragments inside words.
- Tightened example matching to token boundaries.
- Kept suggestions as text only; the predictor never executes suggestions.
- Added focused tests for accented inputs, command prefixes, keyword coverage, and module import.

## Repository snapshot — 2026-12-12

- Source code and profiles organized into a public repository.
- Project reference changed from a machine-specific WindowsApps assembly path to the Microsoft.PowerShell.SDK NuGet package.
- Module manifest now loads the build output name CoursPowerShellPredictor.dll.
- Installation helper backs up existing profiles before replacing them.
