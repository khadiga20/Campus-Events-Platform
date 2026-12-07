# Start Campusly on your Windows laptop

**No Replit database, cloud account, Azure SQL, paid database service, Node.js, or Replit Secrets is required.**

## 1. Extract and open

1. Download **Campusly-Windows-Source.zip** and extract it.
2. Open **Campusly.sln** in Visual Studio with .NET 10 support (Visual Studio 2026 or newer).
3. Install the **ASP.NET and web development** workload and **.NET 10 SDK** if needed.
4. In Solution Explorer, right-click **Campusly** → **Set as Startup Project**.
5. Select the **http** launch profile.

## 2. Check your existing SQL Express instance

Open SSMS and connect with:

- **Server:** `RANIA\SQLEXPRESS`
- **Authentication:** Windows Authentication

Make sure the **SQL Server (SQLEXPRESS)** Windows service is running. Campusly uses the Windows account running Visual Studio. It does not need a SQL username/password.

The included `artifacts/campusly/appsettings.Development.json` is already configured:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=RANIA\\SQLEXPRESS;Database=Campusly;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;Connection Timeout=15;"
  },
  "Seed": { "Password": "" }
}
```

`TrustServerCertificate=True` is for your **local development** SQL Express certificate.

## 3. Choose a local demo password

Right-click **Campusly** → **Manage User Secrets** and set `Seed:Password` to a password you choose locally. The User Secrets JSON has a `Seed` object containing a `Password` property.

Use at least **10 characters**, including uppercase, lowercase, a number, and a symbol.

Alternatively, fill in the empty `Seed:Password` field in **your local copy** of `appsettings.Development.json`. Do not commit or share that password. No cloud secret is involved.

## 4. Restore, migrate and seed

Open a PowerShell terminal in the extracted folder containing `Campusly.sln`:

```powershell
dotnet restore Campusly.sln
dotnet tool restore
dotnet run --project artifacts/campusly --launch-profile http -- --migrate
dotnet run --project artifacts/campusly --launch-profile http -- --seed
```

The migration creates a `Campusly` database if your Windows account has permission. If not, create an empty `Campusly` database in SSMS and grant your Windows login rights on that database first. All migrations are included; do not generate a second initial migration.

## 5. Start the application

Press **F5**, or run:

```powershell
dotnet run --project artifacts/campusly --launch-profile http
```

Open **http://localhost:5180**.

### Demo sign-ins

Use the seed password you set locally:

| Role | Email |
|---|---|
| Administrator | `admin@campusly.example` |
| Organizer | `tech@campusly.example` |
| Organizer | `community@campusly.example` |
| Student | `student1@campusly.example` |
| Other students | `student2@campusly.example` through `student4@campusly.example` |

The seed process creates 6 categories, 12 events, and fictional registrations. Seeding again does not reset existing account passwords.

## 6. Run tests

```powershell
dotnet test tests/Campusly.Tests/Campusly.Tests.csproj
```

The SQL concurrency test is intentionally skipped until configured against a separate local test database. See [the Windows guide](docs/windows-local-setup.md#sql-server-concurrency-test) for exact commands.

**Verification boundary:** the source can be compiled and unit-tested in Replit, but your Windows-authenticated SQL Express instance cannot be accessed from there. No successful Windows database run is claimed.

For Visual Studio details, local configuration overrides, SQL permissions and troubleshooting, read [docs/windows-local-setup.md](docs/windows-local-setup.md). Features, architecture and diagrams are described in [README.md](README.md).
