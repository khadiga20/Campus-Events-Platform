# Student account registration and login

```mermaid
sequenceDiagram
    actor Student
    participant Razor as Razor account form
    participant MVC as AccountController
    participant Identity as ASP.NET Core Identity
    participant SQL as Microsoft SQL Server
    Student->>Razor: Enter full name, email, password, confirmation
    Razor->>MVC: POST Register + antiforgery token
    MVC->>MVC: Validate ViewModel and token
    MVC->>SQL: Begin transaction
    MVC->>Identity: CreateAsync(user, password)
    Identity->>SQL: Store user with password hash
    MVC->>Identity: AddToRoleAsync(user, Student)
    Identity->>SQL: Store Student role association
    MVC->>SQL: Commit
    MVC->>Identity: SignInAsync
    Identity-->>Student: Protected authentication cookie
    MVC-->>Student: Redirect to personal dashboard
    Student->>Razor: Later: enter email and password
    Razor->>MVC: POST Login + antiforgery token
    MVC->>Identity: Verify active user and PasswordSignInAsync
    Identity->>SQL: Verify hash; update lockout state
    alt Credentials valid
        Identity-->>Student: Authentication cookie
        MVC-->>Student: Safe local redirect / Dashboard
    else Invalid, inactive, or locked out
        MVC-->>Razor: Validation error, no session
    end
```
