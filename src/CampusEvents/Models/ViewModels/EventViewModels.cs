using System.ComponentModel.DataAnnotations;

namespace CampusEvents.Models.ViewModels;

public class EventFormViewModel : IValidatableObject
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string Location { get; set; } = string.Empty;

    [StringLength(50)]
    public string? Category { get; set; }

    [Required, Display(Name = "Start date"), DataType(DataType.DateTime)]
    public DateTime StartDate { get; set; } = DateTime.Today.AddDays(7).AddHours(10);

    [Required, Display(Name = "End date"), DataType(DataType.DateTime)]
    public DateTime EndDate { get; set; } = DateTime.Today.AddDays(7).AddHours(12);

    [Range(1, 100000), Display(Name = "Capacity (max attendees)")]
    public int Capacity { get; set; } = 50;

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (EndDate <= StartDate)
            yield return new ValidationResult("End date must be after start date.", new[] { nameof(EndDate) });
        if (Id == 0 && StartDate < DateTime.Now)
            yield return new ValidationResult("Start date must be in the future.", new[] { nameof(StartDate) });
    }
}

public class EventListItemViewModel
{
    public Event Event { get; set; } = null!;
    public int RegisteredCount { get; set; }
    public bool IsRegistered { get; set; }
    public int SeatsLeft => Math.Max(0, Event.Capacity - RegisteredCount);
}

public class AdminDashboardViewModel
{
    public int Students { get; set; }
    public int Organizers { get; set; }
    public int TotalEvents { get; set; }
    public int PendingEvents { get; set; }
    public int Registrations { get; set; }
    public List<Event> LatestPending { get; set; } = new();
    public List<ApplicationUser> WaitingOrganizers { get; set; } = new();
}

public class UserRowViewModel
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsLocked { get; set; }
    public bool IsApproved { get; set; }
    public DateTime CreatedAt { get; set; }
}
