using CampusEvents.Data;
using CampusEvents.Models;
using CampusEvents.Services;
using Microsoft.EntityFrameworkCore;

namespace CampusEvents.Tests;

// Tests for RegistrationService.
// The real database is replaced by an in-memory database (a fake), so the tests are fast
// and don't need SQL Server.
public class RegistrationServiceTests
{
    private static ApplicationDbContext NewDb()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()) // a new empty database for each test
            .Options;
        return new ApplicationDbContext(options);
    }

    private static Event AddEvent(ApplicationDbContext db, EventStatus status = EventStatus.Approved,
        int capacity = 10, int startsInDays = 3)
    {
        var ev = new Event
        {
            Title = "Test event", Description = "d", Location = "Hall", CategoryId = 1,
            OrganizerId = "org1", Status = status, Capacity = capacity,
            StartDate = DateTime.Now.AddDays(startsInDays),
            EndDate = DateTime.Now.AddDays(startsInDays).AddHours(2)
        };
        db.Events.Add(ev);
        db.SaveChanges();
        return ev;
    }

    [Fact]
    public async Task Register_saves_registration_with_ticket_code()
    {
        using var db = NewDb();
        var ev = AddEvent(db);
        var service = new RegistrationService(db);

        var result = await service.RegisterAsync(ev.Id, "s1");

        Assert.True(result.Succeeded);
        Assert.StartsWith("CE-", result.Registration!.TicketCode);
        Assert.Equal(1, await db.Registrations.CountAsync());
    }

    [Fact]
    public async Task Register_twice_is_refused()
    {
        using var db = NewDb();
        var ev = AddEvent(db);
        var service = new RegistrationService(db);

        await service.RegisterAsync(ev.Id, "s1");
        var second = await service.RegisterAsync(ev.Id, "s1");

        Assert.False(second.Succeeded);
        Assert.Equal(1, await db.Registrations.CountAsync());
    }

    [Fact]
    public async Task Register_in_full_event_is_refused()
    {
        using var db = NewDb();
        var ev = AddEvent(db, capacity: 1);
        var service = new RegistrationService(db);

        await service.RegisterAsync(ev.Id, "s1");
        var result = await service.RegisterAsync(ev.Id, "s2");

        Assert.False(result.Succeeded);
        Assert.Equal("Sorry, this event is full.", result.Error);
    }

    [Theory]
    [InlineData(EventStatus.Pending)]
    [InlineData(EventStatus.Draft)]
    [InlineData(EventStatus.Rejected)]
    [InlineData(EventStatus.Cancelled)]
    public async Task Register_in_event_that_is_not_approved_is_refused(EventStatus status)
    {
        using var db = NewDb();
        var ev = AddEvent(db, status);

        var result = await new RegistrationService(db).RegisterAsync(ev.Id, "s1");

        Assert.False(result.Succeeded);
        Assert.Equal(0, await db.Registrations.CountAsync());
    }

    [Fact]
    public async Task Register_in_event_that_started_is_refused()
    {
        using var db = NewDb();
        var ev = AddEvent(db);
        ev.StartDate = DateTime.Now.AddHours(-1);
        ev.EndDate = DateTime.Now.AddHours(1);
        db.SaveChanges();

        var result = await new RegistrationService(db).RegisterAsync(ev.Id, "s1");

        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task Register_in_missing_event_is_refused()
    {
        using var db = NewDb();
        var result = await new RegistrationService(db).RegisterAsync(999, "s1");
        Assert.Equal("Event not found.", result.Error);
    }

    [Fact]
    public async Task Cancel_removes_the_registration()
    {
        using var db = NewDb();
        var ev = AddEvent(db);
        var service = new RegistrationService(db);
        await service.RegisterAsync(ev.Id, "s1");

        var error = await service.CancelAsync(ev.Id, "s1");

        Assert.Null(error);
        Assert.Equal(0, await db.Registrations.CountAsync());
    }

    [Fact]
    public async Task Cancel_after_event_started_is_refused()
    {
        using var db = NewDb();
        var ev = AddEvent(db);
        var service = new RegistrationService(db);
        await service.RegisterAsync(ev.Id, "s1");
        ev.StartDate = DateTime.Now.AddMinutes(-5);
        db.SaveChanges();

        var error = await service.CancelAsync(ev.Id, "s1");

        Assert.NotNull(error);
        Assert.Equal(1, await db.Registrations.CountAsync());
    }

    [Fact]
    public async Task Cancel_when_not_registered_returns_error()
    {
        using var db = NewDb();
        var ev = AddEvent(db);
        var error = await new RegistrationService(db).CancelAsync(ev.Id, "s1");
        Assert.Equal("You are not registered in this event.", error);
    }

    [Fact]
    public void Ticket_codes_are_different()
    {
        Assert.NotEqual(RegistrationService.NewTicketCode(), RegistrationService.NewTicketCode());
    }
}
