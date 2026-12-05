# Database design

SQL Server database made with Entity Framework Core (Code First). The tables are created from the classes in `src/CampusEvents/Models` by the migrations in `src/CampusEvents/Data/Migrations`.

## ER diagram

```mermaid
erDiagram
    AspNetUsers ||--o{ AspNetUserRoles : has
    AspNetRoles ||--o{ AspNetUserRoles : has
    AspNetUsers ||--o{ Events : "organizes"
    Categories  ||--o{ Events : "groups"
    Events      ||--o{ Registrations : "has"
    AspNetUsers ||--o{ Registrations : "registers"

    AspNetUsers {
        string Id PK
        string FullName
        string Email
        string PasswordHash
        bool IsApproved
        datetime CreatedAt
    }
    AspNetRoles {
        string Id PK
        string Name "Admin, Organizer, Student"
    }
    AspNetUserRoles {
        string UserId PK,FK
        string RoleId PK,FK
    }
    Categories {
        int Id PK
        string Name "unique"
    }
    Events {
        int Id PK
        string Title
        string Description
        string Location
        int CategoryId FK
        datetime StartDate
        datetime EndDate
        int Capacity
        int Status "0 Pending, 1 Approved, 2 Rejected, 3 Cancelled, 4 Draft"
        string OrganizerId FK
        datetime CreatedAt
    }
    Registrations {
        int Id PK
        int EventId FK
        string StudentId FK
        string TicketCode "unique"
        datetime RegisteredAt
    }
```

## Tables

| Table | What it saves |
|---|---|
| AspNetUsers | All users (from ASP.NET Identity). We added `FullName`, `CreatedAt` and `IsApproved`. |
| AspNetRoles, AspNetUserRoles | The 3 roles and which user has which role (many-to-many). |
| Categories | Event categories. The admin can add or delete them. |
| Events | The events. Every event has one organizer and one category. |
| Registrations | A student's registration in an event, with the ticket code. |

## Relations

| Relation | Type | On delete |
|---|---|---|
| Organizer (user) -> Events | one to many | Restrict: a user with events can't be deleted by mistake |
| Category -> Events | one to many | Restrict: a used category can't be deleted |
| Event -> Registrations | one to many | Cascade: deleting an event deletes its registrations |
| Student (user) -> Registrations | one to many | Restrict |
| Users <-> Roles | many to many | through AspNetUserRoles |

## Constraints

- Primary key `Id` in every table.
- Unique index on `(EventId, StudentId)` in Registrations: a student can't register twice in the same event, even if the button is clicked twice at the same moment.
- Unique index on `Registrations.TicketCode`.
- Unique index on `Categories.Name`.
- Required columns (`NOT NULL`) and max lengths come from the `[Required]` and `[StringLength]` attributes.

## Normalization

- The category name is saved once in `Categories`, and events only keep `CategoryId` (no repeated text).
- The organizer's name is not copied into Events, only `OrganizerId`.
- The number of registered students and the remaining seats are not saved. They are counted from Registrations when needed, so they are always correct.

## Files

- [`database/CampusEventsDb-schema.sql`](../database/CampusEventsDb-schema.sql): the full SQL script made from the migrations.
- [`database/demo-queries.sql`](../database/demo-queries.sql): queries to show the data.
- [`database/data`](../database/data): the demo data as CSV.
