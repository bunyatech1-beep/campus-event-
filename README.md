# Campus Events

A website for university events. It has three types of users:

- **Student**: creates an account, searches and filters the events, registers in an event and gets a ticket, or cancels.
- **Organizer**: signs up and waits for the admin to approve the account, then creates events (as a draft or published), edits, cancels or deletes them, and sees the list of students who registered.
- **Admin**: sees the dashboard, approves new organizer accounts, manages users, reviews and edits all events, and manages the categories.

Built with **ASP.NET Core MVC (.NET 8, C#)**, **SQL Server**, **Entity Framework Core**, **ASP.NET Identity**, **Razor, HTML, CSS and Bootstrap**, and **xUnit** for the tests.

---

## 1. Open the project

### Live site

**https://cambus.runasp.net**

The full project runs on a hosting server with its SQL Server database. Everything done on it is saved in that database.

### Run it on your own computer

You need [Visual Studio 2022](https://visualstudio.microsoft.com/) with the **ASP.NET and web development** workload (it installs .NET 8 and SQL Server LocalDB).

1. Download the project: green **Code** button, then **Download ZIP**, then extract it.
   Or with git: `git clone https://github.com/bunyatech1-beep/campus-event-.git`
2. Open `CampusEvents.sln` in Visual Studio and press the green Run button.
   Or double click **`run.bat`**: it starts the site and opens it in the browser.

The database is created automatically the first time (migrations), with demo data in it.

### Run the tests

```
dotnet test
```

Or in Visual Studio: **Test > Run All Tests**. 43 tests, all pass. See [docs/testing.md](docs/testing.md).

## 2. Accounts to try

| Role | Email | Password |
|---|---|---|
| Admin | admin@campus.local | Admin@123 |
| Organizer | organizer@campus.local | Organizer@123 |
| Student | student@campus.local | Student@123 |

A new Student can log in right away. A new Organizer can log in only after the admin presses **Approve**.

## 3. Try it in 5 minutes

1. Log in as **Organizer**, create an event and press **Publish**. Its status is **Pending**. (Or **Save as draft** and publish it later.)
2. Log in as **Student**. The new event is not shown yet.
3. Log in as **Admin**, open **Events** and press **Approve**.
4. Log in as **Student**. Filter by category, date or free seats. Open the event, press **Register now** and you get a ticket.
5. Log in as **Organizer** and open **Attendees**. The student is in the list.
6. As **Organizer** press **Cancel event**. The student sees "Event cancelled" in **My events**.

## 4. Project requirements

| Requirement | Done | Where |
|---|---|---|
| Register, login, logout | Yes | `AccountController` |
| Role-aware screens (Student, Organizer, Admin) | Yes | `[Authorize(Roles = ...)]` on every controller, menu in `_Layout.cshtml` |
| Browse and search events, filter by category, date, availability | Yes | `EventsController.Index` |
| Event details: venue, date, capacity, remaining seats | Yes | `Views/Events/Details.cshtml` |
| Organizer: create, edit, publish, cancel, view registrations | Yes | `OrganizerController` |
| Student: register, cancel, clear registration status | Yes | `EventsController`, `RegistrationService` |
| Admin dashboard with counts and moderation | Yes | `AdminController` |
| CRUD | Yes | Events, Categories, Users, Registrations |
| Validation (client and server) | Yes | `EventFormViewModel`, `ModelState` |
| Business logic outside the controllers | Yes | `Services/EventRules.cs`, `Services/RegistrationService.cs` |
| Relational tables with PK, FK and constraints | Yes | [docs/database-design.md](docs/database-design.md) |
| Hashed passwords, role authorization, server validation | Yes | ASP.NET Identity, section 6 |
| Secrets not in the code | Yes | `appsettings.Production.json` only on the server, user-secrets enabled |
| Unit tests with xUnit, fake database | Yes | `tests/CampusEvents.Tests` |
| Docs and diagrams | Yes | `docs/` |

## 5. Business rules

- Title, description, venue, category, dates and capacity are required.
- Registration is refused when the event is full, cancelled, not approved, started or ended.
- A student can't register twice in the same event (checked in the code and by a unique index in the database).
- Only the event's organizer or an admin can modify an event.
- A new organizer account can't log in until the admin approves it.
- The capacity can't be lower than the students already registered.

All the rules: [docs/business-rules.md](docs/business-rules.md).

## 6. Security

| Risk | What we did |
|---|---|
| Stolen passwords | Saved as a hash (PBKDF2) by ASP.NET Identity, never as plain text |
| Guessing a password | Account locked for 5 minutes after 5 wrong tries |
| A blocked user still logged in | The user is checked every minute and logged out |
| A student opens admin pages | `[Authorize(Roles = "...")]` on every controller |
| Editing another organizer's event | `EventRules.CanModify` checks the owner |
| Fake form from another site (CSRF) | `[ValidateAntiForgeryToken]` on every POST |
| Signing up as Admin | Sign up allows only Student or Organizer |
| SQL injection | All queries go through Entity Framework (parameters) |
| Script in user input (XSS) | Razor encodes all text |

## 7. The data

- [`database/data`](database/data): the demo data as CSV (Users, Categories, Events, Registrations). GitHub shows them as tables.
- [`database/CampusEventsDb-schema.sql`](database/CampusEventsDb-schema.sql): the SQL script that creates all the tables.
- [`database/demo-queries.sql`](database/demo-queries.sql): ready queries to show the data.

To open the database: in Visual Studio go to **View > SQL Server Object Explorer > (localdb)\MSSQLLocalDB > Databases > CampusEventsDb > Tables**, right click a table and choose **View Data**.

## 8. Project structure

```
src/CampusEvents/          the website
  Controllers/             Account, Events (student), Organizer, Admin, Home
  Services/                EventRules, RegistrationService (business logic)
  Models/                  ApplicationUser, Event, Category, Registration, ViewModels
  Data/                    ApplicationDbContext, DbSeeder, Migrations
  Views/                   Razor pages
  wwwroot/                 CSS, JavaScript, Bootstrap
tests/CampusEvents.Tests/  xUnit tests
docs/                      architecture, database design, business rules, testing, screenshots
database/                  SQL scripts and demo data
run.bat                    starts the project on your computer
```

Documentation:

- [Architecture and controller flow](docs/architecture.md)
- [Database design (ER diagram)](docs/database-design.md)
- [Business rules](docs/business-rules.md)
- [Testing](docs/testing.md)

## 9. Screenshots

| Student: available events | Student: ticket |
|---|---|
| ![](docs/screenshots/student-events.png) | ![](docs/screenshots/ticket.png) |
| **Student: my events** | **Organizer: new event** |
| ![](docs/screenshots/my-events.png) | ![](docs/screenshots/org-form.png) |
| **Organizer: my events** | **Admin: dashboard** |
| ![](docs/screenshots/organizer.png) | ![](docs/screenshots/admin.png) |
| **Admin: all events** | **Admin: users** |
| ![](docs/screenshots/admin-events.png) | ![](docs/screenshots/admin-users.png) |

## 10. Team

| Member | Part |
|---|---|
| Member 1 | Accounts, Identity, roles and security (`AccountController`, `Program.cs`) |
| Member 2 | Events and registration (`EventsController`, `OrganizerController`, `Services`) |
| Member 3 | Database: tables, relations, migrations (`Models`, `Data`) |
| Member 4 | Admin side and unit tests (`AdminController`, `tests`) |
| Member 5 | Frontend: pages with Razor and Bootstrap (`Views`, `wwwroot`) |

Live site: https://cambus.runasp.net
