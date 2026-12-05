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

    [Range(1, int.MaxValue, ErrorMessage = "Choose a category."), Display(Name = "Category")]
    public int CategoryId { get; set; }

    [Required, Display(Name = "Start date"), DataType(DataType.DateTime)]
    public DateTime StartDate { get; set; } = DateTime.Today.AddDays(7).AddHours(10);

    [Required, Display(Name = "End date"), DataType(DataType.DateTime)]
    public DateTime EndDate { get; set; } = DateTime.Today.AddDays(7).AddHours(12);

    [Range(1, 100000), Display(Name = "Capacity (max attendees)")]
    public int Capacity { get; set; } = 50;

    // true = "Publish" button (send to the admin), false = "Save as draft"
    public bool Publish { get; set; } = true;

    public static EventFormViewModel FromEvent(Event ev) => new()
    {
        Id = ev.Id, Title = ev.Title, Description = ev.Description, Location = ev.Location,
        CategoryId = ev.CategoryId, StartDate = ev.StartDate, EndDate = ev.EndDate, Capacity = ev.Capacity
    };

    public void ApplyTo(Event ev)
    {
        ev.Title = Title.Trim();
        ev.Description = Description.Trim();
        ev.Location = Location.Trim();
        ev.CategoryId = CategoryId;
        ev.StartDate = StartDate;
        ev.EndDate = EndDate;
        ev.Capacity = Capacity;
    }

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

// The search and filters on the student's events page.
public class EventFilterViewModel
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }

    [DataType(DataType.Date)]
    public DateTime? From { get; set; }

    // only events that still have free seats
    public bool OnlyAvailable { get; set; }
}

public class AdminDashboardViewModel
{
    public int Students { get; set; }
    public int Organizers { get; set; }
    public int TotalEvents { get; set; }
    public int PendingEvents { get; set; }
    public int Categories { get; set; }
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
