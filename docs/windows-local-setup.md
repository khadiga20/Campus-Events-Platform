# Campusly: Windows, Visual Studio and SQL Server Express

## Delivery requirements

This solution targets .NET 10 and uses ASP.NET Core MVC, Razor Views, Identity, EF Core and Microsoft SQL Server. Its primary target is a **Windows laptop with an existing SQL Server Express instance**. No cloud database, Replit Secrets, Azure subscription, SQL-authentication password, or paid database service is required.

The source archive preserves the application and test project paths so both the solution and project references work after extraction. No files from the online editor, package workspace or caches are needed.

## Prerequisites

- Visual Studio with .NET 10 support: Visual Studio 2026 or newer, with **ASP.NET and web development** installed.
- .NET 10 SDK. `dotnet --list-sdks` should include a 10.x SDK.
- Existing SQL Server Express service: **SQL Server (SQLEXPRESS)**.
- Windows Authentication access to **`RANIA\SQLEXPRESS`** under the same Windows account that runs Visual Studio.
- SSMS is recommended for checking server access and permissions; it is not a runtime dependency.
- Internet access for the first NuGet/tool restore. Event photos, application CSS/JS and Razor views are local. Optional web fonts and Bootstrap Icons use public CDNs; the application logic and database do not use a cloud service.

## Visual Studio setup

1. Extract the ZIP to a normal writable folder, such as a source-code folder under your Windows user profile.
2. Double-click **Campusly.sln**. `Campusly.slnx` is also included for tooling that prefers XML solutions.
3. The **Campusly** web project is under the solution's `artifacts/campusly` folder. Set it as the startup project. Do not choose the test project as startup.
4. Choose **http** in the launch-profile dropdown.
5. Wait for NuGet restore. If Visual Studio reports an unsupported target framework, install/update .NET 10 support rather than retargeting the project to an older framework.
6. Use **View → Terminal** for the commands below. Run them from the folder containing `Campusly.sln`, not from the `tests` subfolder.

## Local SQL Server and Windows Authentication

The included development connection string is:

```json
"DefaultConnection": "Server=RANIA\\SQLEXPRESS;Database=Campusly;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;Connection Timeout=15;"
```

- `RANIA\\SQLEXPRESS` is JSON for the named instance `RANIA\SQLEXPRESS`.
- `Trusted_Connection=True` means Windows Authentication. SQL Server uses the Windows identity of the running application. Browser students still sign in using ASP.NET Core Identity; database Windows Authentication is separate from student login.
- There is deliberately no `User ID` or `Password` SQL setting.
- `TrustServerCertificate=True` permits the local SQL Express development certificate. Do not copy this setting to an Internet-facing production database.
- `Database=Campusly` keeps application tables separate from system databases.
- SQL Server Express is not LocalDB: do not replace the instance with `(localdb)\MSSQLLocalDB` unless you intentionally choose a different instance yourself.

Connect in SSMS with **Windows Authentication** first. If SSMS cannot connect, repair the local SQL service/instance access before running migrations.

### Permissions

The migration process needs rights to create and alter tables, indexes and constraints in the **Campusly** database.

- If your Windows login has database-creation permissions, the first migration creates `Campusly`.
- Otherwise, use **SSMS → Databases → New Database** to create an empty database named `Campusly`. An authorized administrator must map your Windows login to a user in that database and grant development migration rights there.
- For a local student development database, the database owner/`db_owner` role can be used during development. Do not grant unnecessary instance-wide privileges or alter system database permissions.

### Named instance troubleshooting

A local same-machine connection may use shared memory and does not inherently require opening a public TCP port.

If the named instance cannot be located, use SQL Server Configuration Manager to check the instance name and enabled local protocols. If connecting over TCP, SQL Server Browser/dynamic-port discovery may matter; alternatively use the actual configured local TCP port. Do not assume a named Express instance listens on port 1433, and do not expose SQL Server to the Internet.

## Choose how to configure locally

### Option A: development JSON

Edit `artifacts/campusly/appsettings.Development.json`.

It includes the non-secret Windows-authentication connection and a blank `Seed:Password` field. Set that password only in your local copy. Do not commit or share an edited file containing your chosen password.

### Option B: .NET User Secrets

Right-click the **Campusly** web project in Visual Studio and select **Manage User Secrets**. Store `Seed:Password` locally; optionally override `ConnectionStrings:DefaultConnection` if your SQL instance changes.

The JSON shape is:

```json
{
  "Seed": {
    "Password": "<replace with your chosen strong local demo password>"
  }
}
```

This is a **template**, not a preconfigured password. Replace it locally before seeding. The seed command enforces the Identity password policy.

.NET stores this file under your Windows profile (using the project's `UserSecretsId`). It is not a cloud account, not encrypted production storage, and not included in the ZIP. You never need to send its contents to Replit.

CLI alternatives (substitute your password only locally):

```powershell
dotnet user-secrets set "Seed:Password" "<your chosen local demo password>" --project artifacts/campusly
dotnet user-secrets set "ConnectionStrings:DefaultConnection" 'Server=RANIA\SQLEXPRESS;Database=Campusly;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;Connection Timeout=15;' --project artifacts/campusly
```

PowerShell connection strings use **one** backslash; JSON needs **two**.

### Configuration precedence

For normal local Development runs, later settings override earlier ones:

1. `appsettings.json`
2. `appsettings.Development.json`
3. Local .NET User Secrets
4. Process environment variables
5. Command-line configuration

The `http` and `https` launch profiles set **Development**. `dotnet run --no-launch-profile` does not automatically set it. If running without a profile, explicitly set `$env:ASPNETCORE_ENVIRONMENT = "Development"` first.

The EF design-time factory reads the same JSON/User Secrets/environment configuration and defaults to Development for local EF tooling. It no longer points at an unrelated design-time database.

## Restore, migrate, seed and run

From the extracted solution root:

```powershell
dotnet restore Campusly.sln
dotnet tool restore

# Applies the included migrations; creates Campusly if permitted.
dotnet run --project artifacts/campusly --launch-profile http -- --migrate

# Requires Seed:Password configured locally first.
dotnet run --project artifacts/campusly --launch-profile http -- --seed

dotnet run --project artifacts/campusly --launch-profile http
```

Browse to **http://localhost:5180**.

Do not use `dotnet ef migrations add InitialCreate` as a setup step: the migration is already supplied.

### EF CLI and Visual Studio Package Manager Console

EF CLI uses the included local tool manifest:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet ef database update --project artifacts/campusly
dotnet ef migrations list --project artifacts/campusly
```

`dotnet ef` works in Visual Studio's Terminal or Package Manager Console as a normal external command. The separate Visual Studio `Update-Database` cmdlet is not required.

### Optional HTTPS

Run locally:

```powershell
dotnet dev-certs https --trust
```

Then select the **https** launch profile and open **https://localhost:7180**. This web development certificate is separate from SQL Server's certificate.

## Demo accounts and database contents

The configured local seed password is used for:

| Role | Email |
|---|---|
| Administrator | `admin@campusly.example` |
| Organizer | `tech@campusly.example` |
| Organizer | `community@campusly.example` |
| Students | `student1@campusly.example` through `student4@campusly.example` |

Seeding also adds six categories, twelve events in different lifecycle states, and fictional registrations. Only published upcoming events appear in the default discovery filters.

Seeding is explicit, transactional, and idempotent. It does not reset existing account passwords. If you change `Seed:Password` after seeding, previously created accounts retain their original passwords. Use a separate fresh development database for a new demonstration if necessary; do not delete a database containing data you need.

## Tests

Run business-rule tests from the solution root or via **Test → Test Explorer**:

```powershell
dotnet test tests/Campusly.Tests/Campusly.Tests.csproj
```

Unit tests do not require SQL Server; their storage fakes are only test doubles, never the application's runtime database.

### SQL Server concurrency test

Use a **separate local database named CampuslyTests**. Never target a production database or a database containing data you need.

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
$env:CAMPUSLY_TEST_SQLSERVER = 'Server=RANIA\SQLEXPRESS;Database=CampuslyTests;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;Connection Timeout=15;'

# Create/migrate ONLY the separate test database.
dotnet ef database update --project artifacts/campusly --connection "$env:CAMPUSLY_TEST_SQLSERVER"
dotnet test tests/Campusly.Tests/Campusly.Tests.csproj --filter FullyQualifiedName~SqlServerConcurrencyTests

Remove-Item Env:CAMPUSLY_TEST_SQLSERVER
```

This local environment variable contains a Windows-authentication connection string, not a cloud credential. It is used solely for opting in to integration testing. The concurrency test creates uniquely named rows, races eight students for one seat, and deletes its own test rows afterward. It is skipped when the variable is absent.

## Common errors

| Error | Local action |
|---|---|
| SDK cannot target .NET 10 | Install .NET 10 SDK and a compatible Visual Studio; restart Visual Studio. |
| SQL instance cannot be found | Start SQL Server (SQLEXPRESS); verify `RANIA\SQLEXPRESS` in SSMS and check local protocols. |
| Login failed for Windows user | Use the same Windows account as a successful SSMS connection; ask an authorized administrator to map/grant it access to Campusly. |
| CREATE DATABASE permission denied | Create empty Campusly in SSMS with an authorized account, then grant migration rights on that database. |
| Invalid object name / Identity tables missing | Apply the supplied migrations before seeding or signing in. |
| Certificate chain is not trusted (SQL) | Confirm your **local development** string includes `TrustServerCertificate=True`. Do not change production certificate policy. |
| Seed password missing / too weak | Set `Seed:Password` locally, use the http profile, and satisfy the 10-character/uppercase/lowercase/digit/symbol policy. |
| Password no longer works after changing seed setting | Seeding does not reset existing users. Use the original password or a deliberately separate fresh development database. |
| Wrong server/database used | Check overriding User Secrets, process environment variables, and the active Development launch profile. |
| Port 5180 already used | Stop the old instance or change `applicationUrl` in launchSettings.json. |
| Replit preview still has no live events | Expected: Replit cannot use your laptop's Windows-authenticated SQL Express. Run the downloaded solution locally. |

## Verification scope

Compilation, unit tests, package completeness and public-page rendering can be checked in Replit. SQL Express connectivity, Windows Authentication, local migrations/seeding, signed-in pages, and the full acceptance workflows must be executed on the Windows laptop. These are not claimed as already verified.
