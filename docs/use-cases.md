# Use case diagram

```mermaid
flowchart LR
    Guest[Guest] --> Discover((Discover published events))
    Guest --> Account((Create Student account / Log in))
    Student[Student] --> Discover
    Student --> Register((Register for event))
    Student --> Cancel((Cancel own registration))
    Student --> MyEvents((View personal registrations))
    Student --> Profile((Edit own profile))
    Organizer[Organizer] --> Draft((Create / edit own event))
    Organizer --> Submit((Submit for approval))
    Organizer --> CancelEvent((Cancel own event))
    Organizer --> Attendees((View own attendees / mark attendance))
    Organizer --> OrganizerDashboard((View own event statistics))
    Administrator[Administrator] --> Moderate((Approve and publish / reject))
    Administrator --> Users((Manage user access))
    Administrator --> Categories((Manage categories))
    Administrator --> AllEvents((Manage all events and registrations))
    Administrator --> Stats((View real platform statistics))
```
