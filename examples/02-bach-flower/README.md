# BACH Flower

This case study demonstrates creational and facade patterns using a fictional BACH flower consultation application.

## Run it

1. Run `database/setup.sql` in SQL Server Management Studio against `.\SQLEXPRESS`.
2. Open `src/BachFlowerFacade/projBachFlowerFacade.sln` in Visual Studio 2022.
3. Restore NuGet packages, rebuild the solution, and press **F5**.

The facade solution references the `BACHFLOWERXML` class library. The database is named `BachFlowerXMLDB` and includes fictional sample records.

The original source referred to an external image folder that was not supplied. The companion edition generates labelled remedy thumbnails at runtime so the forms remain usable without undistributed images.

Word exports are saved under `Documents\DesignPatternsUsingCSharp\Output\BachFlower`. Microsoft Word must be installed for that optional export.
