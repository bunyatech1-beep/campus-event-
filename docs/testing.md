# Testing

## Unit tests (xUnit)

The tests are in [`tests/CampusEvents.Tests`](../tests/CampusEvents.Tests). Run them from the main folder:

```
dotnet test
```

Or in Visual Studio: **Test > Run All Tests**.

The database is replaced with the EF Core **InMemory** database, a fake database that lives in memory. So the tests don't need SQL Server and every test starts with an empty database.

| File | What it tests | Tests |
|---|---|---|
| `EventRulesTests.cs` | Who can modify an event, publish, cancel, approve and reject rules, capacity, every reason a registration is refused | 24 |
| `RegistrationServiceTests.cs` | Register (success, twice, full, not approved, started, missing event), cancel (success, after start, not registered), ticket codes | 13 |
| `EventFormValidationTests.cs` | Required fields, category, end date after start date, start date in the future, capacity | 6 |

Result:

```
Passed!  - Failed: 0, Passed: 43, Skipped: 0, Total: 43
```

## Manual tests in the browser

We also tested the full workflow on SQL Server (locally and on the live site) for all three roles:

1. Organizer creates an event and saves it as a draft, then publishes it -> Pending.
2. Student can't see it.
3. Admin approves it -> Student can see it.
4. Student uses the filters (category, date, has free seats), registers and gets a ticket.
5. Organizer opens Attendees and sees the student.
6. Organizer cancels the event -> student sees "Event cancelled" in My events.
7. New organizer account can't log in until the admin approves it.
8. Admin blocks a student -> the student is logged out and can't log in.

Security cases we tried:

- A student opening `/Admin` or `/Organizer` gets "Access denied".
- An organizer opening another organizer's event gets "Not found".
- A form sent without the anti-forgery token is refused.
- `<script>` typed in an event title is shown as text.
- 5 wrong passwords lock the account.
