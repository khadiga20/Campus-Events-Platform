# Student event registration

```mermaid
sequenceDiagram
    actor Student
    participant MVC as EventsController
    participant Service as RegistrationService
    participant Store as EfRegistrationStore
    participant SQL as Microsoft SQL Server
    Student->>MVC: POST Register(eventId) + antiforgery token
    MVC->>MVC: Require authenticated Student; derive user ID
    MVC->>Service: RegisterAsync(eventId, currentUserId)
    Service->>Store: WithEventLockAsync(eventId, business rules)
    Store->>SQL: Begin Serializable transaction
    Store->>SQL: SELECT event WITH (UPDLOCK, HOLDLOCK)
    SQL-->>Store: Locked parent event row
    Store->>SQL: Load event registrations
    Store->>Service: Execute business rules on locked aggregate
    Service->>Service: Exists? Published? Future start? Duplicate? Seats?
    alt Valid registration
        Service-->>Store: Add / reactivate registration
        Store->>SQL: Save changes (unique StudentId + EventId)
        Store->>SQL: Commit; release event lock
        Store-->>MVC: Success result
        MVC-->>Student: Confirmation and refreshed detail page
    else Business rule violation
        Service-->>Store: Failure result
        Store->>SQL: Dispose / rollback; release lock
        Store-->>MVC: Failure result
        MVC-->>Student: Clear error; no seat consumed
    end
```

All capacity-changing writes lock the same parent event row first. A competing request waits, then sees the committed seat count instead of an outdated value.
