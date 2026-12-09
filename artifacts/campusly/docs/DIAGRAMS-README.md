# Campusly — Project Diagrams

This package contains the diagrams prepared from the uploaded Campusly source project.

## Included diagrams
1. `Campusly-Physical-ERD-Final.pdf` — the physical ERD PDF supplied by the project owner.
2. `diagrams/use-case.mmd` and `diagrams/use-case.png`
3. `diagrams/class-diagram.mmd` and `diagrams/class-diagram.png`
4. `diagrams/login-sequence.mmd` and `diagrams/login-sequence.png`
5. `diagrams/event-registration-sequence.mmd` and `diagrams/event-registration-sequence.png`
6. `diagrams/system-architecture.mmd` and `diagrams/system-architecture.png`

## Implementation alignment
- MVC controllers include Account, Events, Organizer, Admin, Dashboard, and Home.
- Identity is configured with `AddIdentity<ApplicationUser, IdentityRole>()` and EF Core stores.
- Business services include EventService, RegistrationService, DashboardService, and DiscoveryService.
- Registration uses `EfRegistrationStore`, a serializable transaction, and an update/hold lock on the parent event row.
- Event registration requires a published event that has not started, prevents duplicate active registrations, and checks remaining capacity.
- Organizer event submissions can enter `PendingApproval`; administrators approve or reject pending events.
- `RemainingSeats` is a computed model property and is ignored by EF Core mapping.

## Important ERD verification note
The supplied Physical ERD PDF is included unchanged. Before final submission, compare its 10 tables / 69 columns / 10 foreign keys against the current SQL Server database or EF Core migration snapshot. The current source confirms the Identity-based context and the three domain DbSets (`Events`, `Categories`, `Registrations`), but the diagram package does not claim a live database introspection was performed.

## Editing
The `.mmd` files are Mermaid source files. Open https://mermaid.live, paste a source file, and export PNG or SVG after editing.
