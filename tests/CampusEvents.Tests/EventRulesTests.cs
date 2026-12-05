using CampusEvents.Models;
using CampusEvents.Services;

namespace CampusEvents.Tests;

// Tests for the business rules in EventRules.
public class EventRulesTests
{
    private static readonly DateTime Now = new(2027, 1, 10, 12, 0, 0);

    private static Event MakeEvent(EventStatus status = EventStatus.Approved, int capacity = 2) => new()
    {
        Id = 1,
        Title = "Test event",
        OrganizerId = "org1",
        Status = status,
        Capacity = capacity,
        StartDate = Now.AddDays(1),
        EndDate = Now.AddDays(1).AddHours(2)
    };

    [Fact]
    public void Owner_can_modify_own_event()
    {
        Assert.True(EventRules.CanModify(MakeEvent(), "org1", isAdmin: false));
    }

    [Fact]
    public void Other_organizer_cannot_modify_event()
    {
        Assert.False(EventRules.CanModify(MakeEvent(), "org2", isAdmin: false));
    }

    [Fact]
    public void Admin_can_modify_any_event()
    {
        Assert.True(EventRules.CanModify(MakeEvent(), "admin", isAdmin: true));
    }

    [Theory]
    [InlineData(EventStatus.Draft, true)]
    [InlineData(EventStatus.Rejected, true)]
    [InlineData(EventStatus.Pending, false)]
    [InlineData(EventStatus.Approved, false)]
    [InlineData(EventStatus.Cancelled, false)]
    public void Only_draft_or_rejected_can_be_published(EventStatus status, bool expected)
    {
        Assert.Equal(expected, EventRules.CanPublish(MakeEvent(status)));
    }

    [Fact]
    public void Cancelled_event_cannot_be_edited()
    {
        Assert.False(EventRules.CanEdit(MakeEvent(EventStatus.Cancelled)));
        Assert.True(EventRules.CanEdit(MakeEvent(EventStatus.Approved)));
    }

    [Fact]
    public void Approved_event_can_be_cancelled_before_it_ends()
    {
        Assert.True(EventRules.CanCancel(MakeEvent(EventStatus.Approved), Now));
    }

    [Fact]
    public void Ended_or_draft_event_cannot_be_cancelled()
    {
        var ended = MakeEvent(EventStatus.Approved);
        Assert.False(EventRules.CanCancel(ended, Now.AddDays(5)));
        Assert.False(EventRules.CanCancel(MakeEvent(EventStatus.Draft), Now));
    }

    [Theory]
    [InlineData(EventStatus.Pending, true, true)]
    [InlineData(EventStatus.Approved, false, true)]
    [InlineData(EventStatus.Rejected, true, false)]
    [InlineData(EventStatus.Draft, false, false)]
    [InlineData(EventStatus.Cancelled, false, false)]
    public void Admin_approve_and_reject_rules(EventStatus status, bool canApprove, bool canReject)
    {
        var ev = MakeEvent(status);
        Assert.Equal(canApprove, EventRules.CanApprove(ev));
        Assert.Equal(canReject, EventRules.CanReject(ev));
    }

    [Fact]
    public void Capacity_cannot_be_less_than_registered_students()
    {
        Assert.NotNull(EventRules.CheckCapacity(newCapacity: 3, registered: 5));
        Assert.Null(EventRules.CheckCapacity(newCapacity: 5, registered: 5));
    }

    [Fact]
    public void Student_can_register_in_open_event()
    {
        Assert.Null(EventRules.CheckCanRegister(MakeEvent(), "s1", Now));
    }

    [Fact]
    public void Cannot_register_in_cancelled_event()
    {
        Assert.Equal("This event was cancelled.", EventRules.CheckCanRegister(MakeEvent(EventStatus.Cancelled), "s1", Now));
    }

    [Fact]
    public void Cannot_register_in_event_that_is_not_approved()
    {
        Assert.NotNull(EventRules.CheckCanRegister(MakeEvent(EventStatus.Pending), "s1", Now));
    }

    [Fact]
    public void Cannot_register_after_event_ended()
    {
        Assert.Equal("This event has already ended.", EventRules.CheckCanRegister(MakeEvent(), "s1", Now.AddDays(5)));
    }

    [Fact]
    public void Cannot_register_twice()
    {
        var ev = MakeEvent();
        ev.Registrations.Add(new Registration { StudentId = "s1" });
        Assert.Equal("You are already registered in this event.", EventRules.CheckCanRegister(ev, "s1", Now));
    }

    [Fact]
    public void Cannot_register_when_event_is_full()
    {
        var ev = MakeEvent(capacity: 1);
        ev.Registrations.Add(new Registration { StudentId = "s2" });
        Assert.Equal("Sorry, this event is full.", EventRules.CheckCanRegister(ev, "s1", Now));
    }

    [Fact]
    public void Cannot_cancel_registration_after_start()
    {
        var ev = MakeEvent();
        Assert.Null(EventRules.CheckCanCancelRegistration(ev, Now));
        Assert.NotNull(EventRules.CheckCanCancelRegistration(ev, ev.StartDate.AddMinutes(1)));
    }
}
