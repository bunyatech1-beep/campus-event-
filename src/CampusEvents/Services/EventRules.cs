using CampusEvents.Models;

namespace CampusEvents.Services;

// The business rules for events in one place.
// The controllers use them, and the unit tests check them.
public static class EventRules
{
    // Only the organizer who created the event, or an admin, can change it.
    public static bool CanModify(Event ev, string userId, bool isAdmin) =>
        isAdmin || ev.OrganizerId == userId;

    // A cancelled event is closed, it can't be edited anymore.
    public static bool CanEdit(Event ev) => ev.Status != EventStatus.Cancelled;

    // A draft or a rejected event can be published (sent to the admin).
    public static bool CanPublish(Event ev) =>
        ev.Status == EventStatus.Draft || ev.Status == EventStatus.Rejected;

    // A published event can be cancelled before it ends.
    public static bool CanCancel(Event ev, DateTime now) =>
        (ev.Status == EventStatus.Pending || ev.Status == EventStatus.Approved) && ev.EndDate > now;

    // The admin approves or rejects events that were published.
    public static bool CanApprove(Event ev) =>
        ev.Status == EventStatus.Pending || ev.Status == EventStatus.Rejected;

    public static bool CanReject(Event ev) =>
        ev.Status == EventStatus.Pending || ev.Status == EventStatus.Approved;

    // The capacity can't be smaller than the students already registered.
    public static string? CheckCapacity(int newCapacity, int registered) =>
        newCapacity < registered ? $"{registered} students are already registered." : null;

    // Returns null if the student can register, otherwise the reason.
    public static string? CheckCanRegister(Event ev, string studentId, DateTime now)
    {
        if (ev.Status == EventStatus.Cancelled) return "This event was cancelled.";
        if (ev.Status != EventStatus.Approved) return "This event is not open for registration.";
        if (ev.EndDate <= now) return "This event has already ended.";
        if (ev.StartDate <= now) return "Registration is closed for this event.";
        if (ev.Registrations.Any(r => r.StudentId == studentId)) return "You are already registered in this event.";
        if (ev.Registrations.Count >= ev.Capacity) return "Sorry, this event is full.";
        return null;
    }

    // Returns null if the student can cancel the registration, otherwise the reason.
    public static string? CheckCanCancelRegistration(Event ev, DateTime now) =>
        ev.StartDate <= now ? "You can't cancel after the event has started." : null;
}
