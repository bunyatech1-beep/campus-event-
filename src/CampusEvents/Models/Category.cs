using System.ComponentModel.DataAnnotations;

namespace CampusEvents.Models;

// Event category, for example Workshop, Career or Sports. Managed by the admin.
public class Category
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string Name { get; set; } = string.Empty;

    public ICollection<Event> Events { get; set; } = new List<Event>();
}
