# Campusly
### Your Campus. Your Community. Your Next Experience.

Campusly is a university events management platform built as a **DEPI Full-Stack .NET Capstone Project**. It connects students, organizers, and administrators in one place to discover events, manage registrations, and organize campus activities.

## Features

**Students**
- Browse, search, and filter published events.
- View event details and available seats.
- Register, cancel, and re-register for events.
- Track registrations through a personal dashboard.

**Organizers**
- Create and manage events.
- Submit events for administrator review.
- View attendees and manage attendance.
- Track event statistics.

**Administrators**
- Manage users, roles, and account activation.
- Review, publish, or reject submitted events.
- Manage events and categories.
- Monitor platform statistics.

## Tech Stack

- **Backend:** C#, ASP.NET Core MVC, .NET 10
- **Frontend:** HTML, CSS, JavaScript, Razor Views
- **Database:** Microsoft SQL Server
- **Authentication:** ASP.NET Core Identity
- **ORM:** Entity Framework Core, LINQ
- **Testing:** xUnit
- **Architecture:** MVC, Services, Dependency Injection

## Screenshots

### Landing Page
![Landing Page](docs/screenshots/landing-page.png)

### Event Discovery
![Event Discovery](docs/screenshots/event-discovery.png)

### Event Details
![Event Details](docs/screenshots/event-details.png)

### Student Dashboard
![Student Dashboard](docs/screenshots/student-dashboard.png)

### Organizer Events
![Organizer Events](docs/screenshots/organizer-events.png)

### Create Event
![Create Event](docs/screenshots/create-event.png)

### Attendees
![Attendees](docs/screenshots/attendees.png)

### Admin Dashboard
![Admin Dashboard](docs/screenshots/admin-dashboard.png)

### Event Moderation
![Event Moderation](docs/screenshots/event-moderation.png)

### User Management
![User Management](docs/screenshots/user-management.png)

### Category Management
![Category Management](docs/screenshots/category-management.png)

## Getting Started

### Prerequisites
- Windows
- Visual Studio with .NET 10 support
- .NET 10 SDK
- SQL Server Express

### Setup

1. Clone or download the repository.
2. Open `Campusly.sln` in Visual Studio.
3. Configure your local SQL Server connection in `appsettings.Development.json`.
4. Set the demo password using .NET User Secrets.
5. Run the database migration and seed commands:

```powershell
dotnet run --project artifacts/campusly --launch-profile http -- --migrate

dotnet run --project artifacts/campusly --launch-profile http -- --seed
```

6. Set `Campusly` as the startup project and run the application.

For the complete Windows setup instructions, see **[START-HERE-WINDOWS.md](START-HERE-WINDOWS.md)**.

## Tests

Run the unit tests using:

```powershell
dotnet test tests/Campusly.Tests/Campusly.Tests.csproj
```

## Documentation

The `docs/` folder contains the system diagrams and project documentation, including:
- Use Case Diagram
- Entity Relationship Diagram (ERD)
- Class Diagram
- Sequence Diagrams
- System Architecture Diagram

## Project Structure

```text
Campusly/
├── artifacts/campusly/
│   ├── Controllers/
│   ├── Models/
│   ├── ViewModels/
│   ├── Services/
│   ├── Data/
│   ├── Views/
│   └── wwwroot/
├── tests/
├── docs/
├── Campusly.sln
└── README.md
```

---

**Campusly — Making campus activities easier to discover, manage, and experience.**