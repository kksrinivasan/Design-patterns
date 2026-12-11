# Design Patterns Using C# — Code for book readers

Find the example for the chapter you’re reading, then follow its guide to run it on Windows. You can browse the code on GitHub from any computer.

## 1. Find your chapter

| Chapter in the book | Example and run guide | Database script |
| --- | --- | --- |
| Creational Design Patterns | [Student Enrollment](examples/01-student-enrollment/README.md) (desktop and web) | [Student Enrollment setup.sql](examples/01-student-enrollment/database/setup.sql) |
| Structural Design Patterns | [BACH Flower](examples/02-bach-flower/README.md) (desktop) | [BACH Flower setup.sql](examples/02-bach-flower/database/setup.sql) |
| Behavioral Design Patterns | [Shakthi Astrology](examples/03-shakthi-astrology/README.md) (desktop) | [Shakthi Astrology setup.sql](examples/03-shakthi-astrology/database/setup.sql) |
| Railway Reservation System | [Railway Reservation](examples/04-railway-reservation/README.md) (desktop and web) | [Railway Reservation setup.sql](examples/04-railway-reservation/database/setup.sql) |

## 2. Download the code

[Download the fixes for review as a ZIP](https://github.com/kksrinivasan/Design-patterns/archive/refs/heads/bugs-fixed.zip). You can also use **Code → Download ZIP** at the top of this page. The repository is public and the download works without a GitHub account.

For comparison, [download the original version](https://github.com/kksrinivasan/Design-patterns/archive/6540eaf613f0df20e7748dfe8072cc8b5fab9941.zip). Use a separate SQL Server instance for the review if you want to keep your original sample databases for comparison.

On Windows, right-click the ZIP and choose **Extract All**. Open the extracted folder to find the four examples under `examples`.

## 3. Run your example

### What you need on Windows

- **Windows 10 or 11**. To run the examples from a Mac or Linux computer, use a Windows machine or virtual machine.
- **Visual Studio 2022**, version 17.14, with the **.NET desktop development** and **ASP.NET and web development** workloads. Install the **.NET Framework 4.7.2 and 4.8 developer packs** as well. [Visual Studio 2022 downloads](https://learn.microsoft.com/en-us/visualstudio/releases/2022/release-history)
- **SQL Server 2019 or later**, including SQL Server Express. The example settings expect a local instance named `SQLEXPRESS`. Install **SQL Server Management Studio (SSMS)** to run the setup script.
- **Microsoft Word** for the optional BACH Flower document export.

### Start the application

1. Open SSMS and connect to `.\SQLEXPRESS` using **Windows Authentication**.
2. In SSMS, open and execute `database/setup.sql` from the example’s folder. Run this step even if you have an older copy. The scripts update the sample records and set up support for multiple subjects and new booking numbers.
3. In Visual Studio, choose **File → Open → Project/Solution** and select the `.sln` or `.slnx` file listed in the example’s guide. If the example has desktop and web versions, choose the one you want to run.
4. Restore NuGet packages if prompted, choose **Build → Rebuild Solution**, then press **F5**. Check the example’s guide for any demo login and where it saves reports.

For example, to run **Student Enrollment on the desktop**, execute `examples/01-student-enrollment/database/setup.sql`, then open `examples/01-student-enrollment/desktop/projStudentEnrollment.slnx` in Visual Studio.

## Settings and troubleshooting

- **SQL Server connection.** Check that your local SQL Server instance is running and that SSMS can connect with Windows Authentication. For another server or instance, edit the named connection string in the application’s `App.config` or `Web.config`, or set its environment variable.
  - Student Enrollment uses `COMPANION_STUDENTENROLLMENT_CONNECTION_STRING`.
  - BACH Flower uses `COMPANION_BACHFLOWER_CONNECTION_STRING`.
  - Shakthi Astrology uses `COMPANION_SHAKTHIJOTHIDAM_CONNECTION_STRING`.
  - Railway Reservation uses `COMPANION_RAILWAYRESERVATION_CONNECTION_STRING`.
- **Railway email sample.** The author’s [email form source files](examples/04-railway-reservation/desktop/email-sample) can be studied separately. They sit outside the Railway desktop app. The sample reads its password from `COMPANION_RAILWAY_SMTP_PASSWORD` using the shared configuration helper.
- **Railway database upgrade.** If you already set up Railway from an older download, run the current Railway database script again. It preserves bookings and makes the old numeric seat ID optional so the app can use the seat number.
- **Railway desktop booking.** Keep the sample booking `BOOK-001`. The updated Railway setup gives each new booking a number such as `B1` or `B2`. Opening a new booking reserves its number, so cancelling can leave a gap.
- **Report files.** The default folder is `Documents\DesignPatternsUsingCSharp\Output`. Set `COMPANION_OUTPUT_DIR` to choose another folder.
- **Shakthi Astrology SMS.** To try the optional Textlocal feature, set `COMPANION_SHAKTHI_SMS_API_KEY` to your own key on your computer. Keep it out of source code and Git.

## Build and verification

GitHub Actions builds all seven projects on Windows and checks project links and database scripts. To run the same checks locally, open PowerShell in the extracted folder and run:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\Verify-Companion.ps1
```

The [manual Windows checklist](WINDOWS-VERIFICATION.md) records the remaining application and database checks.

## Book and licence

The repository includes the [publication candidate manuscript](book/Design%20Patterns%20Using%20CSharp%20-%20Publication%20Candidate.docx) and the [book-to-code map](BOOK-CODE-MAP.md). Use the fictional sample data when running the examples. The [MIT licence](LICENSE) covers the source code and scripts. See the [rights notice](NOTICE.md) for the manuscript terms.
