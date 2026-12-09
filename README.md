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

---

## System Diagrams

### 1. System Architecture
![System Architecture](artifacts/campusly/docs/diagrams/system-architecture.png)

### 2. Use Case Diagram
![Use Case Diagram](artifacts/campusly/docs/diagrams/use-case.png)

### 3. Entity Relationship Diagram (ERD)
![Entity Relationship Diagram](artifacts/campusly/docs/diagrams/erd.png)

### 4. Class Diagram
![Class Diagram](artifacts/campusly/docs/diagrams/class-diagram.png)

### 5. Login Sequence Diagram
![Login Sequence Diagram](artifacts/campusly/docs/diagrams/login-sequence.png)

### 6. Event Registration Sequence Diagram
![Event Registration Sequence Diagram](artifacts/campusly/docs/diagrams/event-registration-sequence.png)

### Diagram Source Files

The original Mermaid source files and additional documentation are available in:

[Diagrams Folder](artifacts/campusly/docs/diagrams/)

[Physical ERD PDF](artifacts/campusly/docs/Campusly-Physical-ERD-Final.pdf)

[Diagram Index](artifacts/campusly/docs/DIAGRAM-INDEX.txt)

---

## Screenshots

### Landing Page
![Landing Page](artifacts/campusly/docs/screenshots/landing-page.png)

### Event Discovery
![Event Discovery](artifacts/campusly/docs/screenshots/event-discovery.png)

### Event Details
![Event Details](artifacts/campusly/docs/screenshots/event-details.png)

### Student Dashboard
![Student Dashboard](artifacts/campusly/docs/screenshots/student-dashboard.png)

### Organizer Events
![Organizer Events](artifacts/campusly/docs/screenshots/organizer-events.png)

### Create Event
![Create Event](artifacts/campusly/docs/screenshots/create-event.png)

### Attendees
![Attendees](artifacts/campusly/docs/screenshots/attendees.png)

### Admin Dashboard
![Admin Dashboard](artifacts/campusly/docs/screenshots/admin-dashboard.png)

### Event Moderation
![Event Moderation](artifacts/campusly/docs/screenshots/event-moderation.png)

### User Management
![User Management](artifacts/campusly/docs/screenshots/user-management.png)

### Category Management
![Category Management](artifacts/campusly/docs/screenshots/category-management.png)

---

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

The `artifacts/campusly/docs/` folder contains:
- Use Case Diagram
- Entity Relationship Diagram (ERD)
- Class Diagram
- Login Sequence Diagram
- Event Registration Sequence Diagram
- System Architecture Diagram
- Application screenshots
- Mermaid source files

## Project Structure

```text
Campusly/
├── artifacts/
│   └── campusly/
│       ├── Controllers/
│       ├── Models/
│       ├── ViewModels/
│       ├── Services/
│       ├── Data/
│       ├── Views/
│       ├── wwwroot/
│       └── docs/
│           ├── diagrams/
│           └── screenshots/
├── tests/
├── Campusly.sln
└── README.md
```

---

**Campusly — Making campus activities easier to discover, manage, and experience.**