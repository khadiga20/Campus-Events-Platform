# Entity relationship diagram

```mermaid
erDiagram
    ApplicationUser ||--o{ Event : organizes
    ApplicationUser ||--o{ EventRegistration : registers
    Category ||--o{ Event : categorizes
    Event ||--o{ EventRegistration : receives
    ApplicationUser ||--o{ IdentityUserRole : has
    IdentityRole ||--o{ IdentityUserRole : grants
    ApplicationUser {
        string Id PK
        string FullName
        string Email UK
        string PasswordHash
        string ProfileImagePath "optional"
        bool IsActive
        datetime2 CreatedAt
    }
    Category {
        int Id PK
        string Name UK
        string Description
        bool IsActive
    }
    Event {
        int Id PK
        string Title
        string Description
        string ShortDescription
        string ImagePath
        datetime2 StartDate
        datetime2 EndDate
        string Venue
        int Capacity
        string Status
        datetime2 CreatedAt
        datetime2 UpdatedAt
        string OrganizerId FK
        int CategoryId FK
    }
    EventRegistration {
        int Id PK
        string StudentId FK
        int EventId FK
        datetime2 RegistrationDate
        string Status
    }
    IdentityRole {
        string Id PK
        string Name UK
    }
    IdentityUserRole {
        string UserId PK,FK
        string RoleId PK,FK
    }
```

`StudentId + EventId` is a unique composite index. Foreign keys use restrictive deletion to preserve history. SQL check constraints require positive capacity and end after start. The normalized Identity tables (claims, logins, tokens, role claims) are included in the migration; the diagram abbreviates the Identity subsystem.
