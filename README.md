# Campusly

**Your Campus. Your Community. Your Next Experience.**

Campusly is a DEPI Full-Stack .NET capstone: a university events platform connecting students, student activity organizers, and university administrators.

**Primary delivery: a downloadable Windows/Visual Studio solution using your existing local SQL Server Express instance and Windows Authentication. No cloud database, Azure SQL, paid service, or Replit Secrets is required.**

Start with [START-HERE-WINDOWS.md](START-HERE-WINDOWS.md) and the detailed [Windows setup and troubleshooting guide](docs/windows-local-setup.md).

## Problem and audience

Campus activities are often announced across disconnected groups and channels. Campusly centralizes discovery, registration, capacity management, organizer tools, and administrator moderation.

## Required stack

* C#, **.NET 10**, **ASP.NET Core MVC**, Razor Views, HTML/CSS and vanilla JavaScript.
* **ASP.NET Core Identity** and cookie authentication.
* **Entity Framework Core**, LINQ, async operations, dependency injection.
* **Microsoft SQL Server only**. No SQLite, PostgreSQL, in-memory runtime database, React application, or Node backend is used by Campusly.
* xUnit tests and Mermaid engineering diagrams.
* Bootstrap Icons; custom responsive styles.

`artifacts/campusly` is the actual application. All requests are handled by MVC controllers and server-rendered Razor views. The downloadable ZIP contains only the .NET solution, source, local assets, tests, tooling manifest, and documentation; **Node.js, pnpm, Replit, and Docker are not required to run it**. The online preview's surrounding template is not part of the Windows download.

## Features

### Students

* Public student-only account creation, login, logout and editable profile name.
* Published event discovery with combined title/description/venue search, category, date, upcoming and available-seat filters.
* Event details, registration, cancellation and re-registration.
* Personal dashboard showing only the signed-in student's registrations, upcoming/completed events, and cancellations.

### Organizers

* Own-event dashboard and statistics.
* Create drafts; edit; submit for administrator review; cancel events.
* Select event photography from the included local image library.
* See only their own event attendees and registrations; mark attendance after an event starts.
* Delete only unused drafts/rejected events. Registration history is preserved.

### Administrators

* Database-derived platform totals, recent events and registrations.
* Approve-and-publish or reject pending events.
* Manage all events, complete past published events, and inspect attendee lists.
* Manage student/organizer roles and account activation.
* Create/edit/deactivate categories; delete unused categories.
* Administrator accounts cannot be deactivated or demoted through the web UI.

## Repository structure

```text
Campusly.sln                Open this in Visual Studio
Campusly.slnx               Alternative XML solution
START-HERE-WINDOWS.md
artifacts/campusly/
  Controllers/              Thin MVC request handlers
  Data/                     Identity DbContext, seed process, design-time factory
  Models/                   Entities, enums, role constants
  ViewModels/               Explicit form and page models
  Services/Interfaces/      Core service and storage contracts
  Services/                 Business rules, SQL repositories, discovery/statistics
  Views/                    Server-rendered Razor pages and shared partials
  Migrations/               Generated SQL Server EF Core migrations
  wwwroot/                  Local CSS, JavaScript, campus photography
  Program.cs
  appsettings.json          Shared non-secret settings
  appsettings.Development.json  Local SQL Express / Windows Authentication
  Properties/launchSettings.json  Visual Studio http/https profiles
tests/Campusly.Tests/       xUnit business-rule and opt-in SQL concurrency tests
docs/                      Diagrams, workflow verification, image provenance
```

## Run locally

### Prerequisites

1. Windows and Visual Studio with **.NET 10 support** and the **ASP.NET and web development** workload (Visual Studio 2026 or newer).
2. .NET 10 SDK (`dotnet --info`).
3. Your existing **SQL Server Express**, with `SQL Server (SQLEXPRESS)` running.
4. The Windows account running Visual Studio must be able to connect to `RANIA\\SQLEXPRESS` using **Windows Authentication**. SQL Server Management Studio (SSMS) is useful to check this.

```sh
dotnet restore Campusly.sln
dotnet tool restore
```

Extract the ZIP first; do not open the solution from inside the archive. Open **Campusly.sln**, set **Campusly** as the startup project, and choose the **http** launch profile.

### Local SQL Server configuration

`artifacts/campusly/appsettings.Development.json` already contains:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=RANIA\\\\SQLEXPRESS;Database=Campusly;Trusted\_Connection=True;Encrypt=True;TrustServerCertificate=True;Connection Timeout=15;"
  },
  "Seed": { "Password": "" }
}
```

* `Trusted\_Connection=True` uses your Windows identity; **no SQL username or password** is needed.
* `\\\\` represents a single backslash inside JSON. SSMS uses `RANIA\\SQLEXPRESS`.
* `TrustServerCertificate=True` is intentional for **local development only**, where SQL Express commonly uses a self-signed certificate.
* The app creates/uses a database named `Campusly`, not the SQL system databases.
* No internet-exposed SQL port, cloud firewall rule, or remote database is needed for local use.
* The **http** and **https** launch profiles set `ASPNETCORE\_ENVIRONMENT=Development`, so the development configuration and local User Secrets are loaded.

### Set the demo password locally

In Visual Studio, right-click the **Campusly** project → **Manage User Secrets**. Set the local configuration key `Seed:Password` to your chosen strong demo password. This is .NET's local configuration file on your Windows laptop, **not Replit Secrets and not a cloud service**.

Alternatively, edit the blank `Seed:Password` value in your own local `appsettings.Development.json`. Do not commit or share a real password. The distributed ZIP leaves it blank.

CLI alternative (replace the placeholder only on your laptop):

```powershell
dotnet user-secrets set "Seed:Password" "<your chosen local demo password>" --project artifacts/campusly
```

Use at least 10 characters, uppercase, lowercase, a digit, and a symbol. You can also override `ConnectionStrings:DefaultConnection` through the same local User Secrets file if the instance changes. User Secrets are for development convenience, not encrypted production credential storage.

### Migrations and seed data

Run these from a PowerShell terminal in the **extracted solution folder**. They write only to the configured local database; confirm the target first.

```powershell
dotnet run --project artifacts/campusly --launch-profile http -- --migrate
dotnet run --project artifacts/campusly --launch-profile http -- --seed
```

If your Windows account can create databases, migration creates `Campusly`. Otherwise, create an empty `Campusly` database in SSMS first and grant your Windows login appropriate rights on that database. See the [Windows guide](docs/windows-local-setup.md) for details.

EF CLI alternative (uses the same development configuration and local User Secrets):

```powershell
$env:ASPNETCORE\_ENVIRONMENT = "Development"
dotnet ef database update --project artifacts/campusly
```

All generated migrations and the model snapshot are included. Do **not** add another initial migration just to run the downloaded solution.

The seed process creates three roles, one administrator, two organizers, four students, six categories, twelve realistic events in different lifecycle states, and sample registrations. It is idempotent by email, category name and sample event title. It uses a transaction. Re-running it does not reset existing passwords.

Seeding does **not** run during normal startup. Never seed publicly accessible production with shared demo passwords.

### Demo accounts

All addresses are fictional reserved `.example` addresses. Their password is **the `Seed:Password` value you chose locally**, never a cloud secret or a password embedded in distributed source.

|Role|Email|
|-|-|
|Administrator|`admin@campusly.example`|
|Organizer|`tech@campusly.example`|
|Organizer|`community@campusly.example`|
|Students|`student1@campusly.example` through `student4@campusly.example`|

### Start

Press **F5** in Visual Studio with the Campusly startup project and **http** profile, or:

```powershell
dotnet run --project artifacts/campusly --launch-profile http
```

Open **http://localhost:5180**. The HTTPS profile optionally uses https://localhost:7180; run `dotnet dev-certs https --trust` locally if needed.

The Replit preview cannot connect to your laptop's Windows-authenticated SQL Server. That is acceptable: the downloadable local solution is the deliverable. No Replit database configuration is required. Without a reachable SQL Server the app shows honest setup/empty states rather than fake activity.

## Business rules and architecture

Controllers enforce authenticated roles and derive the current user's ID from the Identity cookie. Services enforce event ownership, lifecycle transitions, capacity, validation and cancellation rules. ViewModels prevent entity overposting. Query-only pages use no-tracking LINQ. Every write uses POST and global antiforgery validation.

### Event lifecycle

```text
Draft → PendingApproval → Published → Completed (administrator, after end)
                    ↘ Rejected → PendingApproval
Draft / PendingApproval / Published / Rejected → Cancelled
```

* Approval and publication are one administrator action; there is no separate `Approved` status.
* Organizers cannot approve their own events.
* Organizers cannot edit an event while it is under review.
* An organizer's edit to a published event returns it to pending review, hiding it from public discovery until approved again.
* Only published events appear in discovery.
* Students can still open cancelled events they previously registered for.
* Cancelling an event retains its registrations and displays the event cancellation on the student's dashboard.
* Hard deletion is limited to drafts/rejected events with no registration history.
* All input/output event dates are **UTC**; the UI labels this explicitly.

### Registration and concurrency

Registration closes when an event **starts** (a deliberately stricter policy than just checking its end). Cancellation is allowed before start, or for an event the organizer has cancelled. Re-registration reactivates the original cancelled row.

* Unique SQL index on `(StudentId, EventId)`.
* SQL Server transaction at `Serializable` isolation.
* `UPDLOCK, HOLDLOCK` on the parent event row before checking or changing registrations.
* Registration, cancellation, attendance and event capacity/status edits use the same parent-row locking order.
* No process-local mutex or cached seat count.
* Active seats include both Registered and Attended; Cancelled registrations release seats.

See [database design](docs/erd.md), [architecture](docs/architecture.md) and [classes](docs/class-diagram.md).

### Security

Identity performs password hashing; secure HttpOnly cookies are used, with SameSite=Lax and HTTPS-aware Secure policy. Five failed password attempts trigger a 15-minute lockout. Public registration always grants only Student access. Deactivation and role updates invalidate sessions. Local return-URL checks prevent open redirects. Razor encodes user content; SQL/EF queries are parameterized. Event image paths are restricted to included local assets. Local runs retain the framework's loopback proxy defaults; the existing online preview enables its managed proxy configuration only in that hosting environment.

## Tests

```sh
dotnet test tests/Campusly.Tests/Campusly.Tests.csproj
```

Business-rule tests use small storage test doubles—not an alternative runtime database. They cover registration success, duplicates, full/cancelled/ended/started/unpublished events, authorized and unauthorized cancellation, re-registration, attendance ownership, event creation/validation, event ownership, moderation, capacity reductions, and safe deletion.

The SQL Server concurrency test is **skipped unless** `CAMPUSLY\_TEST\_SQLSERVER` is securely set to a **dedicated, migrated test database**. It creates isolated rows, races registrations for the last seat, and cleans up its own rows. Never point this setting at production.

```sh
# Set CAMPUSLY\_TEST\_SQLSERVER securely outside source control first.
dotnet test tests/Campusly.Tests/Campusly.Tests.csproj --filter FullyQualifiedName\~SqlServerConcurrencyTests
```

See [acceptance workflow checklist](docs/acceptance.md). Unit tests do not prove that the full SQL-backed browser workflows work.

## Engineering diagrams

* [Use cases](docs/use-cases.md)
* [Entity relationship diagram](docs/erd.md)
* [Class diagram](docs/class-diagram.md)
* [Account registration/login sequence](docs/auth-sequence.md)
* [Event registration sequence](docs/registration-sequence.md)
* [System architecture](docs/architecture.md)

## Screenshots

### Landing Page
![Campusly Landing Page](docs/screenshots/landing-page.png)

### Event Discovery
![Event Discovery](docs/screenshots/event-discovery.png)

### Event Details
![Event Details](docs/screenshots/event-details.png)

### Student Dashboard
![Student Dashboard](docs/screenshots/student-dashboard.png)

### Organizer Dashboard
![Create Event](docs/screenshots/create-event.png)
![Organizer Events](docs/screenshots/organizer-events.png)

### Attendees
![Attendees List](docs/screenshots/attendees.png)

### Admin Dashboard
![Admin Dashboard](docs/screenshots/admin-dashboard.png)

### Event Moderation
![Event Moderation](docs/screenshots/event-moderation.png)

### User Management
![User Management](docs/screenshots/user-management.png)

### Category Management
![Category Management](docs/screenshots/category-management.png)
## Optional local release build

Cloud deployment is not required. To create a local Release build:

```powershell
dotnet build Campusly.sln -c Release
```

No database migration or seed command runs automatically during normal startup. Downloaded source excludes `bin`, `obj`, `node\_modules`, `.git`, `.vs`, publish output, caches, and local secret files.

## Team Git workflow

No remote repository, commits, or pull requests are claimed by this project. Example team workflow:

```sh
git checkout -b feature/event-discovery
git add artifacts/campusly tests docs README.md
git commit -m "feat: add published event discovery and combined filters"
git push -u origin feature/event-discovery
# Open a pull request on your Git hosting provider for a teammate to review.
```

Example commit messages: `feat: enforce organizer ownership`, `test: cover registration capacity checks`, `docs: add registration sequence diagram`.

Build outputs, test results, local settings and generated artifacts are ignored. Keep credentials out of version control.

## Known limitations and honest verification status

* SQL Server-backed workflows must be tested on Windows against the local SQL Express instance. The Replit checks do not establish that the user's Windows service, account permissions, or database connectivity work.
* Password reset emails, email verification delivery, waitlists, payments, calendar integrations and automated notifications are outside this MVP.
* Event image selection uses a bundled campus photo library, not arbitrary uploads. Images are AI-generated campus scenes, not photos of identifiable real students.
* Lists are suitable for a capstone dataset; server-side pagination and large-dataset tuning are not implemented.
* Event completion is an explicit administrator action, not a background scheduled job.
* Published events edited by organizers are temporarily hidden during re-review; registered students can still access their registration history.
* Default seed accounts share an operator-supplied password for local team demonstrations only. Use real individually provisioned accounts in production.

