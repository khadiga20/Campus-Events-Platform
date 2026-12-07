# Class diagram

```mermaid
classDiagram
    class IdentityUser
    class ApplicationUser {
        string FullName
        bool IsActive
        DateTime CreatedAt
    }
    IdentityUser <|-- ApplicationUser
    class Event {
        string Title
        EventStatus Status
        int Capacity
        int RemainingSeats
    }
    class EventRegistration {
        string StudentId
        int EventId
        RegistrationStatus Status
    }
    class Category {
        string Name
        bool IsActive
    }
    ApplicationUser "1" --> "*" Event : owns
    ApplicationUser "1" --> "*" EventRegistration : registers
    Category "1" --> "*" Event : contains
    Event "1" --> "*" EventRegistration : receives
    class IRegistrationService {
        <<interface>>
        RegisterAsync()
        CancelAsync()
        MarkAttendanceAsync()
    }
    class RegistrationService
    class IRegistrationStore {
        <<interface>>
        WithEventLockAsync()
    }
    class EfRegistrationStore
    IRegistrationService <|.. RegistrationService
    RegistrationService --> IRegistrationStore
    IRegistrationStore <|.. EfRegistrationStore
    class IEventService {
        <<interface>>
        CreateAsync()
        UpdateAsync()
        TransitionAsync()
        DeleteAsync()
    }
    class EventService
    class IEventRepository {
        <<interface>>
        AddAsync()
        MutateAsync()
        CategoryActiveAsync()
    }
    class EfEventRepository
    IEventService <|.. EventService
    EventService --> IEventRepository
    IEventRepository <|.. EfEventRepository
    EfEventRepository --> IRegistrationStore
    class AppDbContext
    EfEventRepository --> AppDbContext
    EfRegistrationStore --> AppDbContext
    class IDashboardService {
        <<interface>>
        GetAsync()
    }
    class DashboardService
    IDashboardService <|.. DashboardService
    DashboardService --> AppDbContext
```
