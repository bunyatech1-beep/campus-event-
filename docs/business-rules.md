# Business rules

All rules are in [`Services/EventRules.cs`](../src/CampusEvents/Services/EventRules.cs) and [`Services/RegistrationService.cs`](../src/CampusEvents/Services/RegistrationService.cs), and they are checked on the server (not only in the page).

## Accounts

| Rule | Where |
|---|---|
| Sign up is only as Student or Organizer, never Admin. | `AccountController.Register` |
| A new Organizer can't log in until the admin approves the account. | `AccountController.Login`, `AdminController.ApproveUser` |
| 5 wrong passwords lock the account for 5 minutes. | `Program.cs` |
| A blocked user is logged out within one minute. | `Program.cs`, `AdminController.ToggleLock` |
| The admin account can't be blocked or deleted. | `AdminController` |

## Events

| Rule | Where |
|---|---|
| Title, description, venue, category, dates and capacity are required. | `EventFormViewModel` |
| The end date must be after the start date, and a new event must start in the future. | `EventFormViewModel.Validate` |
| Only the event's organizer or an admin can modify it. | `EventRules.CanModify` |
| A new event is a **Draft** (Save as draft) or **Pending** (Publish). | `OrganizerController.Create` |
| Only Draft or Rejected events can be published. | `EventRules.CanPublish` |
| The admin can approve Pending or Rejected events, and reject Pending or Approved ones. | `EventRules.CanApprove`, `CanReject` |
| Students see only **Approved** events that did not end. | `EventsController.Index` |
| A Pending or Approved event can be cancelled before it ends. | `EventRules.CanCancel` |
| A cancelled event can't be edited. | `EventRules.CanEdit` |
| A rejected event goes back to Pending after it is edited. | `OrganizerController.Edit` |
| The capacity can't be lower than the students already registered. | `EventRules.CheckCapacity` |
| A category used by events can't be deleted. | `AdminController.DeleteCategory` |

## Registration

Checked in this order by `EventRules.CheckCanRegister`:

1. The event is cancelled -> "This event was cancelled."
2. The event is not approved -> "This event is not open for registration."
3. The event ended -> "This event has already ended."
4. The event started -> "Registration is closed for this event."
5. The student is already registered -> "You are already registered in this event."
6. No seats left -> "Sorry, this event is full."

Other rules:

- The database also has a unique index on `(EventId, StudentId)`, so double clicks can't create two registrations.
- A student can cancel the registration only before the event starts.
- Every registration gets a unique ticket code.
