# Campus Events

A website for university events. It has three types of users:

- **Student**: creates an account, sees the events, registers in an event and gets a ticket, or cancels.
- **Organizer**: signs up and waits for the admin to approve the account, then creates events, edits or deletes them, and sees the list of students who registered.
- **Admin**: approves new organizer accounts, manages all users, and reviews the events (approve or reject) before students can see them.

Built with **ASP.NET Core MVC (C#)**, **SQL Server**, **Entity Framework Core**, **ASP.NET Identity**, **HTML, CSS, JavaScript and Bootstrap**.

---

## 1. Open the project

### Live site (recommended)

**https://cambus.runasp.net**

The full project runs on a hosting server: the ASP.NET site and its **SQL Server** database. It opens from any device, any time. Everything done on it (sign up, create events, register) is saved in the SQL Server database on that server.

### Run it on your own computer

You need [Visual Studio 2022](https://visualstudio.microsoft.com/) with the **ASP.NET and web development** workload (it installs .NET 8 and SQL Server LocalDB).

1. Download the project: green **Code** button, then **Download ZIP**, then extract it.
   Or with git: `git clone https://github.com/bunyatech1-beep/campus-event-.git`
2. Open `CampusEvents.sln` in Visual Studio and press the green Run button.
   Or double click **`run.bat`**: it starts the site and opens it in the browser.

The database is created automatically the first time, with demo data in it. Nothing has to be set up by hand.

### Online copy, nothing to install

**https://bunyatech1-beep.github.io/campus-event-/**

A copy of the same site that works only in the browser (HTML, CSS and JavaScript). The data is saved in the browser of each device (localStorage), not in SQL Server.

## 2. Accounts to try

| Role | Email | Password |
|---|---|---|
| Admin | admin@campus.local | Admin@123 |
| Organizer | organizer@campus.local | Organizer@123 |
| Student | student@campus.local | Student@123 |

You can also create a new account from the **Sign up** page. A new Student can log in right away. A new Organizer can log in only after the admin presses **Approve**.

## 3. Try it in 5 minutes

1. Log in as **Organizer** and create a new event. Its status is **Pending**.
2. Log in as **Student**. The new event is not shown yet.
3. Log in as **Admin**, open **Events** and press **Approve**.
4. Log in as **Student** again. The event is shown now. Press **Register** and you get a ticket with a code.
5. Log in as **Organizer** and open **Attendees** for that event. The student is in the list.
6. Log in as **Admin**, open **Users** and **Block** the student. The student can't log in anymore.

## 4. The data

The tables from the database are saved in the folder [`database/data`](database/data). GitHub shows them as tables:

| File | What is in it |
|---|---|
| [Users.csv](database/data/Users.csv) | All users, their role, and the password **hash** (the real password is never saved) |
| [Events.csv](database/data/Events.csv) | All events with their status and organizer |
| [Registrations.csv](database/data/Registrations.csv) | Which student registered in which event, with the ticket code |

These files show the demo data that the project creates in SQL Server the first time it runs.

Other database files:

- [`database/CampusEventsDb-schema.sql`](database/CampusEventsDb-schema.sql): the script that creates all the tables and relations.
- [`database/demo-queries.sql`](database/demo-queries.sql): ready queries (users and roles, events, registrations, seats left, password hashes).

To open the database itself: in Visual Studio go to **View > SQL Server Object Explorer > (localdb)\MSSQLLocalDB > Databases > CampusEventsDb > Tables**, then right click a table and choose **View Data**.

### Database design

```
AspNetUsers                      Events                          Registrations
-----------                      ------                          -------------
Id (PK)          1 ------ *      Id (PK)          1 ------ *     Id (PK)
FullName                         Title                           EventId   (FK -> Events)
Email                            Description                     StudentId (FK -> AspNetUsers)
PasswordHash                     Location                        TicketCode (unique)
CreatedAt                        Category                        RegisteredAt
                                 StartDate, EndDate
                                 Capacity
                                 Status (Pending / Approved / Rejected)
                                 OrganizerId (FK -> AspNetUsers)
```

- One organizer has many events. One event has many registrations.
- A student can't register twice in the same event: unique index on `(EventId, StudentId)`.
- Roles are saved in the Identity tables `AspNetRoles` and `AspNetUserRoles`.

## 5. Where each requirement is in the code

| Requirement | File |
|---|---|
| Sign up, log in, log out | [AccountController.cs](src/CampusEvents/Controllers/AccountController.cs) |
| Student: see events, search, register, cancel, ticket | [EventsController.cs](src/CampusEvents/Controllers/EventsController.cs) |
| Organizer: create, edit, delete events, see attendees | [OrganizerController.cs](src/CampusEvents/Controllers/OrganizerController.cs) |
| Admin: dashboard, block and delete users, approve and reject events | [AdminController.cs](src/CampusEvents/Controllers/AdminController.cs) |
| Tables and relations | [Models](src/CampusEvents/Models), [ApplicationDbContext.cs](src/CampusEvents/Data/ApplicationDbContext.cs) |
| Creating the database and demo data | [DbSeeder.cs](src/CampusEvents/Data/DbSeeder.cs), [Migrations](src/CampusEvents/Data/Migrations) |
| Identity, roles and password rules | [Program.cs](src/CampusEvents/Program.cs) |
| Pages (HTML + Bootstrap) | [Views](src/CampusEvents/Views) |
| Online version | [docs](docs) |

### Rules of the system

- A new organizer account can't log in until the admin approves it.
- A new event is **Pending** and students can't see it until the admin approves it.
- When an event is full, registration closes.
- You can't register or cancel after the event starts.
- An organizer can only edit or delete **their own** events.
- The capacity can't be set lower than the number of students already registered.

## 6. Security

| Risk | What we did | Where |
|---|---|---|
| Stolen passwords | Passwords are saved as a hash (PBKDF2), never as plain text | ASP.NET Identity |
| Guessing a password | The account is locked for 5 minutes after 5 wrong tries | `Program.cs`, `AccountController.cs` |
| A blocked user who is still logged in | The user is checked every minute and logged out | `Program.cs`, `AdminController.cs` |
| Blocking or deleting the admin | The server refuses it, not only the page | `AdminController.cs` |
| A student opens admin pages | Every controller allows only its role: `[Authorize(Roles = "...")]` | Controllers |
| Editing another organizer's event | The event is loaded only if it belongs to the logged-in organizer | `OrganizerController.cs` |
| Fake form sent from another site (CSRF) | `[ValidateAntiForgeryToken]` on every form | Controllers |
| Signing up as Admin | Sign up allows only Student or Organizer | `AccountController.cs` |
| Anyone becoming an organizer | A new organizer account waits for the admin's approval before it can log in | `AccountController.cs`, `AdminController.cs` |
| SQL injection | All queries go through Entity Framework (parameters) | Controllers |
| Script in user input (XSS) | Razor encodes all text before showing it | Views |

## 7. Testing

We tested every step of section 3 in the browser for all three roles, plus these cases:

- Registering twice in the same event is refused (in the site and in the database).
- Registering in a full event is refused.
- A blocked user can't log in.
- A student can't open organizer or admin pages.
- Wrong password 5 times locks the account.
- A blocked user who is logged in is logged out within a minute.
- Another organizer can't open or edit an event that is not theirs.
- A form sent without the security token is refused.
- Text like `<script>` in an event title is shown as text and does not run.
- Clicking Register many times at once saves only one registration.

All of this was tested on SQL Server.

## 8. Project structure

```
src/CampusEvents/
  Controllers/     Account, Events (student), Organizer, Admin, Home
  Models/          ApplicationUser, Event, Registration, Roles, ViewModels
  Data/            ApplicationDbContext, DbSeeder, Migrations
  Views/           Razor pages (HTML + Bootstrap)
  wwwroot/         CSS, JavaScript, Bootstrap
database/          SQL scripts and the demo data as CSV
docs/              online version (HTML, CSS, JavaScript)
run.bat            starts the project on your computer
```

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
| Member 1 | Backend: accounts, Identity and roles (`AccountController`, `Program.cs`) |
| Member 2 | Backend: events, registration and admin review (`EventsController`, `OrganizerController`, `AdminController`) |
| Member 3 | Database: tables and relations (`Models`, `ApplicationDbContext`) |
| Member 4 | Database: migrations, connection to SQL Server, demo data (`DbSeeder`) |
| Member 5 | Frontend: pages with Razor, HTML, CSS and Bootstrap (`Views`, `wwwroot`) |
