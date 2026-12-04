namespace CampusEvents.Models;

// A student's registration in an event (the "ticket").
public class Registration
{
    public int Id { get; set; }

    public int EventId { get; set; }
    public Event? Event { get; set; }

    public string StudentId { get; set; } = string.Empty;
    public ApplicationUser? Student { get; set; }

    public DateTime RegisteredAt { get; set; } = DateTime.Now;

    // Short unique code shown on the student's ticket.
    public string TicketCode { get; set; } = string.Empty;
}
