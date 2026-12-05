using System.ComponentModel.DataAnnotations;
using CampusEvents.Models.ViewModels;

namespace CampusEvents.Tests;

// Tests for the validation of the event form (required fields, dates, capacity).
public class EventFormValidationTests
{
    private static List<ValidationResult> Validate(EventFormViewModel model)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true);
        return results;
    }

    private static EventFormViewModel ValidModel() => new()
    {
        Title = "Robotics day",
        Description = "Robots everywhere",
        Location = "Lab 3",
        CategoryId = 1,
        StartDate = DateTime.Now.AddDays(2),
        EndDate = DateTime.Now.AddDays(2).AddHours(3),
        Capacity = 40
    };

    [Fact]
    public void Valid_form_has_no_errors()
    {
        Assert.Empty(Validate(ValidModel()));
    }

    [Fact]
    public void Title_description_and_venue_are_required()
    {
        var model = ValidModel();
        model.Title = "";
        model.Description = "";
        model.Location = "";

        var fields = Validate(model).SelectMany(r => r.MemberNames).ToList();

        Assert.Contains("Title", fields);
        Assert.Contains("Description", fields);
        Assert.Contains("Location", fields);
    }

    [Fact]
    public void Category_must_be_chosen()
    {
        var model = ValidModel();
        model.CategoryId = 0;
        Assert.Contains(Validate(model), r => r.MemberNames.Contains("CategoryId"));
    }

    [Fact]
    public void End_date_must_be_after_start_date()
    {
        var model = ValidModel();
        model.EndDate = model.StartDate.AddHours(-1);
        Assert.Contains(Validate(model), r => r.MemberNames.Contains("EndDate"));
    }

    [Fact]
    public void New_event_cannot_start_in_the_past()
    {
        var model = ValidModel();
        model.StartDate = DateTime.Now.AddDays(-1);
        Assert.Contains(Validate(model), r => r.MemberNames.Contains("StartDate"));
    }

    [Fact]
    public void Capacity_must_be_at_least_one()
    {
        var model = ValidModel();
        model.Capacity = 0;
        Assert.Contains(Validate(model), r => r.MemberNames.Contains("Capacity"));
    }
}
