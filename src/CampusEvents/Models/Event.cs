using System.ComponentModel.DataAnnotations;

namespace CampusEvents.Models;

public enum EventStatus
{
    Pending = 0,    // published by the organizer, waiting for admin review
    Approved = 1,   // visible to students
    Rejected = 2,   // refused by the admin
    Cancelled = 3,  // cancelled by the organizer, registration is closed
    Draft = 4       // saved by the organizer, not published yet
}

public class Event
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string Location { get; set; } = string.Empty;

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    [Display(Name = "Start date")]
    public DateTime StartDate { get; set; }

    [Display(Name = "End date")]
    public DateTime EndDate { get; set; }

    [Range(1, 100000)]
    public int Capacity { get; set; }

    public EventStatus Status { get; set; } = EventStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [Required]
    public string OrganizerId { get; set; } = string.Empty;
    public ApplicationUser? Organizer { get; set; }

    public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
}
