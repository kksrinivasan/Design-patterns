# Design Patterns Using C# — Companion Code

This repository is the practical companion to *Design Patterns Using C#*. It contains the four worked case studies from the book, their database scripts, and both desktop and web versions where the book uses them.

## What is included

| Book case study | Code folder | Applications |
|---|---|---|
| Student Enrollment | `examples/01-student-enrollment` | Windows Forms and ASP.NET Web Forms |
| BACH Flower | `examples/02-bach-flower` | Class library and Windows Forms facade |
| Shakthi Astrology | `examples/03-shakthi-astrology` | Windows Forms |
| Railway Reservation | `examples/04-railway-reservation` | Windows Forms and ASP.NET Web Forms |

The privacy-reviewed publication candidate is [book/Design Patterns Using CSharp - Publication Candidate.docx](book/Design%20Patterns%20Using%20CSharp%20-%20Publication%20Candidate.docx). See [BOOK-CODE-MAP.md](BOOK-CODE-MAP.md) for the chapter-to-project map.

## Requirements

- Windows 10 or 11
- Visual Studio 2022 with these workloads:
  - .NET desktop development
  - ASP.NET and web development
- .NET Framework 4.7.2 and 4.8 developer packs
- SQL Server 2019 or later, or SQL Server Express, with an instance named `SQLEXPRESS`
- SQL Server Management Studio (recommended for running the setup scripts)
- Microsoft Word only for the BACH Flower document-export example

These are classic .NET Framework Windows examples. They do not run natively on macOS or Linux.

## Quick start

1. Download the repository and extract it to a normal folder (not inside a ZIP preview).
2. Open SQL Server Management Studio and connect to `.\SQLEXPRESS` using Windows Authentication.
3. Run the `database/setup.sql` file inside the example you want to use.
4. Open that example's solution in Visual Studio.
5. Choose **Build > Rebuild Solution**.
6. Press **F5** to run it.

Each example has its own README with the exact solution and database names.

## Database and output configuration

The included config files expect `.\SQLEXPRESS` and Windows Authentication. To use another SQL Server, either edit the named connection string in that application's `App.config` or `Web.config`, or set the corresponding environment variable:

- `COMPANION_STUDENTENROLLMENT_CONNECTION_STRING`
- `COMPANION_BACHFLOWER_CONNECTION_STRING`
- `COMPANION_SHAKTHIJOTHIDAM_CONNECTION_STRING`
- `COMPANION_RAILWAYRESERVATION_CONNECTION_STRING`

Generated reports are written to `Documents\DesignPatternsUsingCSharp\Output`. Set `COMPANION_OUTPUT_DIR` to use another folder.

The optional Textlocal SMS feature in the Shakthi Astrology example requires your own API key in `COMPANION_SHAKTHI_SMS_API_KEY`. Do not place API keys in source files or configuration committed to Git.

## Verify all projects

On Windows, open PowerShell in the repository root and run:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\Verify-Companion.ps1
```

This restores NuGet packages, checks the database scripts, and builds all seven projects. A GitHub Actions workflow runs the same checks for every push.

## Important notes

- The examples are educational and retain the structure used to demonstrate the book's design patterns. They are not production systems.
- All sample names and records are fictional. Do not enter real personal, medical, travel, or financial information.
- The source code and supporting scripts are available under the [MIT License](LICENSE). The book manuscript is not covered by the software licence; see [NOTICE.md](NOTICE.md).
- The applications have passed compiler-level checks, but the final manual Windows checks listed in [WINDOWS-VERIFICATION.md](WINDOWS-VERIFICATION.md) are still outstanding.
- The public companion repository is [github.com/kksrinivasan/Design-patterns](https://github.com/kksrinivasan/Design-patterns).
