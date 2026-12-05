using CampusEvents.Data;
using CampusEvents.Models;
using CampusEvents.Models.ViewModels;
using CampusEvents.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusEvents.Controllers;

// Organizer side: create, edit, publish, cancel and delete own events, and see who registered.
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
        var events = await _db.Events.Include(e => e.Registrations).Include(e => e.Category)
            .Where(e => e.OrganizerId == UserId)
            .OrderByDescending(e => e.StartDate).ToListAsync();
        return View(events);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadCategories();
        return View("Form", new EventFormViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EventFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadCategories();
            return View("Form", model);
        }

        var ev = new Event { OrganizerId = UserId, Status = model.Publish ? EventStatus.Pending : EventStatus.Draft };
        model.ApplyTo(ev);
        _db.Events.Add(ev);
        await _db.SaveChangesAsync();
        TempData["Success"] = model.Publish
            ? "Event published. It will be visible to students after the admin approves it."
            : "Event saved as a draft. Press Publish when it is ready.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var ev = await FindOwnEvent(id);
        if (ev == null) return NotFound();
        if (!EventRules.CanEdit(ev)) return CantEdit();
        await LoadCategories();
        return View("Form", EventFormViewModel.FromEvent(ev));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EventFormViewModel model)
    {
        var ev = await FindOwnEvent(id);
        if (ev == null) return NotFound();
        if (!EventRules.CanEdit(ev)) return CantEdit();

        var registered = await _db.Registrations.CountAsync(r => r.EventId == id);
        var capacityError = EventRules.CheckCapacity(model.Capacity, registered);
        if (capacityError != null) ModelState.AddModelError(nameof(model.Capacity), capacityError);
        if (!ModelState.IsValid)
        {
            await LoadCategories();
            return View("Form", model);
        }

        model.ApplyTo(ev);
        // A rejected event goes back to review after editing.
        if (ev.Status == EventStatus.Rejected) ev.Status = EventStatus.Pending;
        await _db.SaveChangesAsync();
        TempData["Success"] = "Event updated.";
        return RedirectToAction(nameof(Index));
    }

    // Draft (or rejected) -> sent to the admin for review.
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Publish(int id)
    {
        var ev = await FindOwnEvent(id);
        if (ev == null) return NotFound();
        if (!EventRules.CanPublish(ev))
        {
            TempData["Error"] = "This event can't be published.";
            return RedirectToAction(nameof(Index));
        }
        ev.Status = EventStatus.Pending;
        await _db.SaveChangesAsync();
        TempData["Success"] = $"\"{ev.Title}\" was published and is waiting for the admin's approval.";
        return RedirectToAction(nameof(Index));
    }

    // The event is kept (with its registrations), but registration is closed.
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelEvent(int id)
    {
        var ev = await FindOwnEvent(id);
        if (ev == null) return NotFound();
        if (!EventRules.CanCancel(ev, DateTime.Now))
        {
            TempData["Error"] = "This event can't be cancelled.";
            return RedirectToAction(nameof(Index));
        }
        ev.Status = EventStatus.Cancelled;
        await _db.SaveChangesAsync();
        TempData["Success"] = $"\"{ev.Title}\" was cancelled.";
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
            .FirstOrDefaultAsync(e => e.Id == id);
        if (ev == null || !EventRules.CanModify(ev, UserId, isAdmin: false)) return NotFound();
        return View(ev);
    }

    // Returns the event only if it belongs to the logged-in organizer.
    private async Task<Event?> FindOwnEvent(int id)
    {
        var ev = await _db.Events.FirstOrDefaultAsync(e => e.Id == id);
        return ev != null && EventRules.CanModify(ev, UserId, isAdmin: false) ? ev : null;
    }

    private IActionResult CantEdit()
    {
        TempData["Error"] = "A cancelled event can't be edited.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadCategories()
    {
        ViewBag.Categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync();
    }
}
