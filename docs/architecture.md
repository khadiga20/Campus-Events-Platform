# System architecture

```mermaid
flowchart TB
    Browser[Browser: semantic HTML / CSS / vanilla JavaScript]
    Proxy[Optional hosting proxy; localhost connects directly]
    MVC[ASP.NET Core MVC Controllers]
    Identity[ASP.NET Core Identity: cookies, password hashing, roles]
    Views[Razor Views and explicit ViewModels]
    Services[Event / Registration / Dashboard / Discovery Services]
    Contracts[Service interfaces]
    Stores[EF repositories: async LINQ and serialized writes]
    Context[AppDbContext: EF Core SQL Server provider]
    SQL[(Local SQL Server Express: Windows Authentication)]
    Secrets[Local appsettings.Development.json or .NET User Secrets]
    Browser --> Proxy --> MVC
    MVC --> Identity
    MVC --> Views --> Browser
    MVC --> Contracts --> Services --> Stores --> Context --> SQL
    Identity --> Context
    Secrets -. runtime configuration .-> MVC
```

This is server-rendered MVC, not a single-page application or a Web API primary architecture. Database constraints reinforce service rules. MVC antiforgery validation protects all form writes. Identity and active-account middleware protect account access. Permission checks are applied again to organizer-owned event and attendee records.

The primary delivery is a downloadable Visual Studio solution running on Windows with a local SQL Server Express instance and Windows Authentication. No cloud database, Azure SQL, paid service, or Replit Secrets is required. The hosting reverse proxy is optional; localhost requests go directly to ASP.NET Core. A missing SQL connection produces explicit setup/503 states, never mock authentication, fabricated dashboard totals, or a silent provider replacement.
