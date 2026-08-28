# Book-to-code map

Use this page to move directly from a case study in the book to the project that implements it.

| Book section | Example | Start here | Database setup |
|---|---|---|---|
| Creational patterns case study | Student Enrollment | `examples/01-student-enrollment/README.md` | `examples/01-student-enrollment/database/setup.sql` |
| Structural patterns case study | BACH Flower | `examples/02-bach-flower/README.md` | `examples/02-bach-flower/database/setup.sql` |
| Behavioral patterns case study | Shakthi Astrology | `examples/03-shakthi-astrology/README.md` | `examples/03-shakthi-astrology/database/setup.sql` |
| Final integrated case study | Railway Reservation | `examples/04-railway-reservation/README.md` | `examples/04-railway-reservation/database/setup.sql` |

## Shared portable setup

The six applications that need database, secret, or output configuration link to `shared/CompanionConfiguration.cs`. The helper reads database details from each application's config file, loads external-service secrets from environment variables, and places generated reports in the current user's Documents folder. This replaces the original computer-specific SQL Server names, hardcoded service keys, and fixed report paths.

## Repository link used by the book

Public companion repository: [github.com/kksrinivasan/Design-patterns](https://github.com/kksrinivasan/Design-patterns).
