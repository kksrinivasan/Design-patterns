# Windows verification checklist

Complete this checklist on a Windows computer before the first public release.

- [ ] Run `scripts\Verify-Companion.ps1` and save the passing summary.
- [ ] Run all four `database\setup.sql` scripts on `.\SQLEXPRESS`.
- [ ] Launch each desktop application and reach its main screen.
- [ ] Launch each web application through IIS Express and open its home page.
- [ ] Generate one PDF from Student Enrollment, Shakthi Astrology, and Railway Reservation.
- [ ] Generate one Word document from BACH Flower (requires Microsoft Word).
- [ ] Confirm generated files appear under `Documents\DesignPatternsUsingCSharp\Output`.
- [ ] Confirm the fictional sample logins documented in the example READMEs work.
- [x] Confirm the manuscript links to `https://github.com/kksrinivasan/Design-patterns`.
- [ ] Confirm publication rights and add the selected licence.

The package has been prepared and statically checked on macOS, but classic .NET Framework Windows Forms and ASP.NET Web Forms applications require Windows for an end-to-end run.
