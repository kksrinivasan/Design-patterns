# Release status

## Completed in this companion copy

- Organised the manuscript and four case studies into one repository.
- Added a book-to-code map and per-example setup instructions.
- Added four repeatable SQL Server setup scripts with fictional data.
- Removed private database credentials and active computer-specific paths.
- Repaired project, package, and cross-project references.
- Added shared connection-string and output-folder configuration.
- Added a Windows verification script and GitHub Actions build workflow, including checks for broken solution-to-project links.
- Compiler-checked all seven C# projects against their declared .NET Framework and NuGet references.
- Rendered and visually inspected the 60-page companion manuscript.
- Set the final public repository address to `https://github.com/kksrinivasan/Design-patterns`.
- Recorded confirmation that the supplied manuscript and source code may be distributed publicly.
- Added the MIT License for the source code and supporting scripts.
- Selected the privacy-reviewed publication candidate as the only manuscript included in Git.
- Recorded a one-time initial-import exception for eight oversized legacy Windows Forms files. They remain educational compatibility examples; the exception is not permission to add new oversized files.

## Outstanding before calling the applications fully verified

- Run the end-to-end checklist in `WINDOWS-VERIFICATION.md` on Windows.

The source checks performed on macOS and the automated Windows build are strong compile-level evidence, but they do not replace launching Windows Forms, IIS Express, SQL Server, PDF export, and Microsoft Word export on Windows.
