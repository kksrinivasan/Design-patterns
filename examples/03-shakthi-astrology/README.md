# Shakthi Astrology

This Windows Forms case study accompanies the book's behavioral-pattern example.

## Run it

1. Run `database/setup.sql` in SQL Server Management Studio against `.\SQLEXPRESS`.
2. Open `desktop/ShakthiWindowsApp.sln` in Visual Studio 2022.
3. Restore NuGet packages, rebuild the solution, and press **F5**.
4. Sign in with the fictional demonstration account:
   - Login ID: `admin`
   - Password: `Ramana123`

The password is stored as a BCrypt hash, not as readable text. Change the sample password before using the application outside a local learning environment.

PDFs are saved under `Documents\DesignPatternsUsingCSharp\Output\ShakthiAstrology`.

## Optional SMS setup

The legacy Textlocal SMS feature requires your own API key in the `COMPANION_SHAKTHI_SMS_API_KEY` environment variable. Never place the key in the source code or commit it to Git. The key found in the original supplied code was removed and should be revoked rather than reused.
