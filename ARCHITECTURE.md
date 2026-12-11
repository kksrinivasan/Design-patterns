# Companion architecture

The repository is organised by the book's four domains rather than by file type. Each example keeps its desktop or web application beside the SQL needed to create its database. This makes every case study independently understandable while preserving the relationships described in the book.

## Shared configuration pattern

`shared/CompanionConfiguration.cs` is linked into the six projects that need database, secret, or output configuration. It is the single source for named SQL connection strings and generated-output locations. Applications must read database settings through `CompanionConfiguration.GetRequiredConnectionString(...)` and create output paths through `CompanionPaths`; new hard-coded server names, credentials, drive letters, or report folders should not be added.

External-service secrets must be loaded at runtime through `CompanionConfiguration.GetRequiredEnvironmentVariable(...)`. They must never be stored in source files or committed application configuration.

## Student Enrollment

Both Student Enrollment projects link to `examples/01-student-enrollment/EnrollmentReports.cs`. It keeps the XML paths in one place and passes student IDs, names and enrollment numbers as SQL parameters. The two desktop entry forms use `SubjectRecords.TryWrite` in `frmSubjectCodeMaster.cs` to report save or delete failures.

## Railway reports

Both Railway projects link to `examples/04-railway-reservation/RailwayReports.cs` so desktop and web reports use the same booking and seat filters. A seat’s TrainId takes priority over the train number in older XML. Whole-booking deletion stops if any matching seat has no identifiable train. New XML dates use yyyy-MM-dd so the reader’s regional settings do not change their meaning.

## Original-code preservation

This companion directory is a new working copy. The manuscript and source folders outside this directory are the untouched originals. Generated folders (`bin`, `obj`, `packages`, `.vs`) are excluded and are recreated by Visual Studio or NuGet.
