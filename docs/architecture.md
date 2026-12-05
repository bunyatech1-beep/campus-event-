# Architecture

The project is one ASP.NET Core MVC application (.NET 8).

```
Browser
   |
   v
Controllers  ---->  Services (business rules)  ---->  ApplicationDbContext (EF Core)  ---->  SQL Server
   |
   v
Views (Razor + Bootstrap)
```

## Layers

| Folder | Job |
|---|---|
| `Controllers/` | Receive the request, check the role, call the service or the database, and choose the page. |
| `Services/` | The business rules. `EventRules` (who can edit, publish, cancel, register) and `RegistrationService` (register and cancel a registration). They don't know anything about pages, so they can be tested alone. |
| `Models/` | The tables (`Event`, `Category`, `Registration`, `ApplicationUser`) and the ViewModels used by the forms. |
| `Data/` | `ApplicationDbContext` (relations and indexes), `DbSeeder` (roles, admin and demo data) and the migrations. |
| `Views/` | The pages. |

## Controllers

| Controller | Who can open it | Actions |
|---|---|---|
| `HomeController` | everyone | home page |
| `AccountController` | everyone | Register, Login, Logout |
| `EventsController` | Student | Index (search and filters), Details, Register, Cancel, MyEvents, Ticket |
| `OrganizerController` | Organizer | Index, Create (publish or save as draft), Edit, Publish, CancelEvent, Delete, Attendees |
| `AdminController` | Admin | Dashboard, Users (approve, block, delete), Events (approve, reject, edit, delete), Categories |

Every controller has `[Authorize(Roles = ...)]`, and every POST action has `[ValidateAntiForgeryToken]`.

## Example flow: a student registers

1. The student presses **Register now** on the event page. The form sends `POST /Events/Register/5`.
2. `EventsController.Register` gets the user id and calls `RegistrationService.RegisterAsync(5, userId)`.
3. The service loads the event with its registrations and asks `EventRules.CheckCanRegister`:
   is it cancelled? approved? ended? started? already registered? full?
4. If there is a problem, the controller shows the reason on the event page.
5. If not, the service saves a new `Registration` with a ticket code like `CE-1A2B3C4D`.
   If two clicks arrive together, the unique index in the database refuses the second one.
6. The controller redirects to the ticket page.

## Event life

```
            Publish                 Approve
 Draft  ------------>  Pending  ------------>  Approved
   ^                    |   ^                    |
   |  Save as draft     |   | edit / Publish     | Reject
                        v   |                    v
                       Rejected  <---------------+

 Pending or Approved  -- organizer cancels -->  Cancelled  (closed, can't be edited)
```

## Configuration

- The connection string is in `appsettings.json` (LocalDB, no password).
- On the hosting server it is in `appsettings.Production.json`, which is only on the server and not in GitHub.
- For a private connection string on your own computer you can use user-secrets:
  `dotnet user-secrets set "ConnectionStrings:DefaultConnection" "..."` inside `src/CampusEvents`.
