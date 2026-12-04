using CampusEvents.Data;
using CampusEvents.Models;
using CampusEvents.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusEvents.Controllers;

// Organizer side: create / edit / delete own events and follow who registered.
[Authorize(Roles = Roles.Organizer)]
public class OrganizerController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _users;

    public OrganizerController(ApplicationDbContext db, UserManager<ApplicationUser> users)
    {
        _db = db;
        _users = users;
    }

    private string UserId => _users.GetUserId(User)!;

    public async Task<IActionResult> Index()
    {
        var events = await _db.Events.Include(e => e.Registrations)
            .Where(e => e.OrganizerId == UserId)
            .OrderByDescending(e => e.StartDate).ToListAsync();
        return View(events);
    }

    [HttpGet]
    public IActionResult Create() => View("Form", new EventFormViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EventFormViewModel model)
    {
        if (!ModelState.IsValid) return View("Form", model);

        var ev = new Event { OrganizerId = UserId, Status = EventStatus.Pending };
        Apply(model, ev);
        _db.Events.Add(ev);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Event created. It will be visible to students after the admin approves it.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var ev = await FindOwnEvent(id);
        if (ev == null) return NotFound();
        return View("Form", new EventFormViewModel
        {
            Id = ev.Id, Title = ev.Title, Description = ev.Description, Location = ev.Location,
            Category = ev.Category, StartDate = ev.StartDate, EndDate = ev.EndDate, Capacity = ev.Capacity
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EventFormViewModel model)
    {
        var ev = await FindOwnEvent(id);
        if (ev == null) return NotFound();

        var registered = await _db.Registrations.CountAsync(r => r.EventId == id);
        if (model.Capacity < registered)
            ModelState.AddModelError(nameof(model.Capacity), $"{registered} students are already registered.");
        if (!ModelState.IsValid) return View("Form", model);

        Apply(model, ev);
        // A rejected event goes back to review after editing.
        if (ev.Status == EventStatus.Rejected) ev.Status = EventStatus.Pending;
        await _db.SaveChangesAsync();
        TempData["Success"] = "Event updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var ev = await FindOwnEvent(id);
        if (ev == null) return NotFound();
        _db.Events.Remove(ev);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Event deleted.";
        return RedirectToAction(nameof(Index));
    }

    // List of students registered in one of my events.
    public async Task<IActionResult> Attendees(int id)
    {
        var ev = await _db.Events
            .Include(e => e.Registrations).ThenInclude(r => r.Student)
            .FirstOrDefaultAsync(e => e.Id == id && e.OrganizerId == UserId);
        return ev == null ? NotFound() : View(ev);
    }

    private Task<Event?> FindOwnEvent(int id) =>
        _db.Events.FirstOrDefaultAsync(e => e.Id == id && e.OrganizerId == UserId);

    private static void Apply(EventFormViewModel m, Event ev)
    {
        ev.Title = m.Title.Trim();
        ev.Description = m.Description.Trim();
        ev.Location = m.Location.Trim();
        ev.Category = string.IsNullOrWhiteSpace(m.Category) ? null : m.Category.Trim();
        ev.StartDate = m.StartDate;
        ev.EndDate = m.EndDate;
        ev.Capacity = m.Capacity;
    }
}
