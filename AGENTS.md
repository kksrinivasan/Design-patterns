# Repository guidance

- Read `ARCHITECTURE.md` before changing project layout or configuration.
- Reuse `shared/CompanionConfiguration.cs` for database settings and generated files; do not add machine-specific paths or credentials.
- Load external-service secrets with `CompanionConfiguration.GetRequiredEnvironmentVariable(...)`; never commit them to source or application configuration.
- Keep each example's `database/setup.sql` idempotent and aligned with its application's queries.
- Run `scripts/Verify-Companion.ps1` on Windows before publishing changes.
- Do not add a licence until the author or publisher confirms the distribution rights.
