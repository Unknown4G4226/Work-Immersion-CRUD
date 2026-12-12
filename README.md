# Learner Information System

An ASP.NET Core Razor Pages CRUD application for learner, parent, teacher, and related school records. The UI uses Bootstrap 5 with the Bootswatch Flatly theme.

## Requirements

- .NET 11 SDK (the project currently targets `net11.0`)
- Visual Studio 2026 or the .NET CLI

## Run locally

```bash
dotnet restore
dotnet run
```

The default provider is SQLite. On first launch, EF Core creates the schema in `database/work-immersion.db`. Keep this database separate from source code changes and back it up before deploying updates. The checked-in `.db` is an empty starter database; the application creates its tables automatically.

## Database configuration

SQLite is the default for easy local development and GitHub cloning. To use SQL Server (recommended when your MonsterASP.NET plan provides SQL Server), set these environment variables in the hosting control panel:

- `Database__Provider=SqlServer`
- `ConnectionStrings__DefaultConnection=Server=YOUR_SERVER;Database=YOUR_DATABASE;User Id=YOUR_USER;Password=YOUR_PASSWORD;Encrypt=True;TrustServerCertificate=True`

Do not commit production credentials. Configure them as environment variables in the hosting dashboard. The app creates a new database schema on first startup using `EnsureCreated`; it does not run the old SQL Server-specific migrations. For an existing database, back it up and confirm its schema before switching this build to it.

## Publish for MonsterASP.NET

1. Confirm that the hosting plan supports the project's .NET 11 target. If not, retarget to a supported .NET version and align all EF Core package versions before publishing.
2. Set the database environment variables above, or keep SQLite only if the host provides persistent writable storage for the database file.
3. Publish using `dotnet publish -c Release -o publish`.
4. Upload the contents of `publish` to the ASP.NET application directory using the host's deployment method.
5. Enable HTTPS and configure the production environment as `Production`.
6. Verify database connectivity and CRUD operations after deployment.

## Security notes

- Teacher passwords are hashed using ASP.NET Core's `PasswordHasher<T>` (PBKDF2-based), not stored or displayed as plaintext. Existing plaintext teacher passwords from an older database are **not automatically migrated**; reset those credentials before using that database with this version.
- The current project has teacher CRUD records but does not implement a sign-in/authorization workflow. Password hashing alone does not add authentication.
- Learner and family records may contain sensitive personal information. Do not publish real student data or production database backups in a public GitHub repository. Use synthetic/demo records only.
- Configure HTTPS, backups, access controls, and secrets in the hosting provider.

## Repository contents

- `database/work-immersion.db` — empty SQLite starter file; schema is created on first run.
- `appsettings.json` — non-secret local defaults.
- `.gitignore` — excludes build output, IDE files, and local database sidecars.
