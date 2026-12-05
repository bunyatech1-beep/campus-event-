using CampusEvents.Data;
using CampusEvents.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusEvents.Services;

public class RegistrationResult
{
    public bool Succeeded { get; set; }
    public string? Error { get; set; }
    public Registration? Registration { get; set; }

    public static RegistrationResult Ok(Registration reg) => new() { Succeeded = true, Registration = reg };
    public static RegistrationResult Fail(string error) => new() { Error = error };
}

// Registers a student in an event, or cancels the registration.
public class RegistrationService
{
    private readonly ApplicationDbContext _db;

    public RegistrationService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<RegistrationResult> RegisterAsync(int eventId, string studentId)
    {
        var ev = await _db.Events.Include(e => e.Registrations).FirstOrDefaultAsync(e => e.Id == eventId);
        if (ev == null) return RegistrationResult.Fail("Event not found.");

        var error = EventRules.CheckCanRegister(ev, studentId, DateTime.Now);
        if (error != null) return RegistrationResult.Fail(error);

        var reg = new Registration { EventId = eventId, StudentId = studentId, TicketCode = NewTicketCode() };
        _db.Registrations.Add(reg);
        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // the button was clicked twice, the database refused the second one
            return RegistrationResult.Fail("You are already registered in this event.");
        }
        return RegistrationResult.Ok(reg);
    }

    // Returns null if it worked, otherwise the reason.
    public async Task<string?> CancelAsync(int eventId, string studentId)
    {
        var reg = await _db.Registrations.Include(r => r.Event)
            .FirstOrDefaultAsync(r => r.EventId == eventId && r.StudentId == studentId);
        if (reg == null) return "You are not registered in this event.";

        var error = EventRules.CheckCanCancelRegistration(reg.Event!, DateTime.Now);
        if (error != null) return error;

        _db.Registrations.Remove(reg);
        await _db.SaveChangesAsync();
        return null;
    }

    public static string NewTicketCode() =>
        "CE-" + Convert.ToHexString(Guid.NewGuid().ToByteArray())[..8];
}
