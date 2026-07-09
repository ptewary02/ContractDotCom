# Contract.com — Contract Employee Tracker (CET)

Contract Employee Tracker (CET) is a web-based employee management application developed for organizations that hire and manage contract employees across multiple client companies.
The system provides a centralized platform for maintaining employee data, authenticating users, searching employees, updating information, and securely managing records through role-based access using session management.
The application was developed using ASP.NET Core MVC architecture, Entity Framework Core, and SQL Server database.

```
Technology Stack
•	ASP.NET Core MVC (.NET 8)
•	C#
•	Entity Framework Core
•	SQL Server
•	Razor View Engine
•	Bootstrap 5
•	HTML5
•	CSS3
•	Dependency Injection
•	Session Management
•	Repository Pattern
•	Multi-Layer Architecture
```



## Architecture

```
ContractDotCom/
├── ContractDotCom.sln
├── Database/
│   └── CETDB_Schema.sql          -- run this first in SQL Server
├── ContractDotCom.DataAccess/    -- Data Access Layer (class library)
│   ├── Entities/                 -- EF Core entities (UserDetails, EmployeeDetails)
│   ├── CETDbContext.cs           -- EF Core DbContext
│   ├── IUserRepository.cs / UserRepository.cs
│   └── IEmployeeRepository.cs / EmployeeRepository.cs   -- search uses usp_SearchEmployee stored proc
└── ContractDotCom.Web/           -- Presentation Layer (ASP.NET Core MVC)
    ├── Controllers/              -- UserController, CETController
    ├── Models/                   -- ViewModels with Data Annotations
    ├── Views/                    -- Razor views (User/, CET/, Shared/)
    ├── Filters/RequireLoginAttribute.cs  -- session-based auth guard
    ├── Program.cs
    └── appsettings.json          -- connection string lives here
```

## Setup

1. **Database**
   - Open `Database/CETDB_Schema.sql` in SQL Server Management Studio (or `sqlcmd`) and execute it.
     It creates the `CETDB` database, the `User_Details` and `Employee_Details` tables, and the
     `usp_SearchEmployee` stored procedure used for search.

2. **Connection string**
   - Edit `ContractDotCom.Web/appsettings.json` → `ConnectionStrings:CETDBConnection` to match your
     SQL Server instance (Windows auth is used by default via `Trusted_Connection=True`).

3. **Restore & run**
   ```bash
   cd ContractDotCom
   dotnet restore
   dotnet build
   dotnet run --project ContractDotCom.Web
   ```
   The app starts on the login screen (`/User/AuthenticateUser`). Register a user first, then log in.

## Feature map (per spec)

| Spec item | Implementation |
| --- | --- |
| Register & Login | `UserController.RegisterUser` / `AuthenticateUser`, session cookie on success |
| Enter/View/Update/Delete/Display employee | `CETController` (`AddEmployee`, `ListAllEmployee`, `UpdateEmployee`, `DeleteEmployee`/`DeleteEmployeeConfirm`, `DetailsEmployee`) |
| Search employee by name | `ListAllEmployee(searchName, searchCompany)` → `EmployeeRepository.SearchEmployee` → `usp_SearchEmployee` |
| Multi-layer architecture | `ContractDotCom.DataAccess` (DAL, class library + EF Core) vs. `ContractDotCom.Web` (Presentation, MVC) |
| Data Annotations validation | `Models/UserDetailsViewModel.cs`, `Models/EmployeeDetailsViewModel.cs` |
| Structured exception handling | try/catch + `ILogger` in every repository method and controller action; global handler in `Program.cs` |
| Connection string in config | `appsettings.json` |
| Stored procedure for search | `Database/CETDB_Schema.sql` → `dbo.usp_SearchEmployee`, called via `FromSqlRaw` |
| Logout clears session | `UserController.Logout` |

## Notes / next steps if you want to extend it

- Passwords are stored in plain text to match the spec's simple `varchar(50)` column; for anything
  beyond a class exercise, hash them (e.g. with `Microsoft.AspNetCore.Identity.PasswordHasher`).
- No client-side bundling is set up — `wwwroot/css/site.css` is hand-written, framework-free CSS.
- The `RequireLoginAttribute` filter protects all of `CETController`; add `[AllowAnonymous]`-style
  exceptions there if you need public read-only views later.
# ContractDotCom
