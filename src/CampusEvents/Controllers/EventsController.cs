using CampusEvents.Data;
using CampusEvents.Models;
using CampusEvents.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusEvents.Controllers;

// Student side: browse available events, register / cancel, see my tickets.
[Authorize(Roles = Roles.Student)]
public class EventsController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _users;

    public EventsController(ApplicationDbContext db, UserManager<ApplicationUser> users)
    {
        _db = db;
        _users = users;
    }

    public async Task<IActionResult> Index(string? search, string? category)
    {
        var userId = _users.GetUserId(User)!;
        var query = _db.Events.Include(e => e.Organizer)
            .Where(e => e.Status == EventStatus.Approved && e.EndDate >= DateTime.Now);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(e => e.Title.Contains(search) || e.Location.Contains(search));
        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(e => e.Category == category);

        var items = await query.OrderBy(e => e.StartDate)
            .Select(e => new EventListItemViewModel
            {
                Event = e,
                RegisteredCount = e.Registrations.Count,
                IsRegistered = e.Registrations.Any(r => r.StudentId == userId)
            }).ToListAsync();

        ViewBag.Categories = await _db.Events
            .Where(e => e.Status == EventStatus.Approved && e.EndDate >= DateTime.Now && e.Category != null)
            .Select(e => e.Category!).Distinct().OrderBy(c => c).ToListAsync();
        ViewBag.Search = search;
        ViewBag.Category = category;
        return View(items);
    }

    public async Task<IActionResult> Details(int id)
    {
        var userId = _users.GetUserId(User)!;
        var item = await _db.Events.Include(e => e.Organizer)
            .Where(e => e.Id == id && e.Status == EventStatus.Approved)
            .Select(e => new EventListItemViewModel
            {
                Event = e,
                RegisteredCount = e.Registrations.Count,
                IsRegistered = e.Registrations.Any(r => r.StudentId == userId)
            }).FirstOrDefaultAsync();
        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(int id)
    {
        var userId = _users.GetUserId(User)!;
        var ev = await _db.Events.Include(e => e.Registrations)
            .FirstOrDefaultAsync(e => e.Id == id && e.Status == EventStatus.Approved);
        if (ev == null) return NotFound();

        if (ev.StartDate <= DateTime.Now)
            TempData["Error"] = "Registration is closed for this event.";
        else if (ev.Registrations.Any(r => r.StudentId == userId))
            TempData["Error"] = "You are already registered in this event.";
        else if (ev.Registrations.Count >= ev.Capacity)
            TempData["Error"] = "Sorry, this event is full.";
        else
        {
            var reg = new Registration { EventId = id, StudentId = userId, TicketCode = NewTicketCode() };
            _db.Registrations.Add(reg);
            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                // the button was clicked twice, the database refused the second one
                TempData["Error"] = "You are already registered in this event.";
                return RedirectToAction(nameof(Details), new { id });
            }
            TempData["Success"] = "Registered successfully! Here is your ticket.";
            return RedirectToAction(nameof(Ticket), new { id = reg.Id });
        }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var userId = _users.GetUserId(User)!;
        var reg = await _db.Registrations.Include(r => r.Event)
            .FirstOrDefaultAsync(r => r.EventId == id && r.StudentId == userId);
        if (reg == null) return NotFound();

        if (reg.Event!.StartDate <= DateTime.Now)
        {
            TempData["Error"] = "You can't cancel after the event has started.";
        }
        else
        {
            _db.Registrations.Remove(reg);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Your registration was cancelled.";
        }
        return RedirectToAction(nameof(MyEvents));
    }

    public async Task<IActionResult> MyEvents()
    {
        var userId = _users.GetUserId(User)!;
        var regs = await _db.Registrations.Include(r => r.Event)
            .Where(r => r.StudentId == userId)
            .OrderBy(r => r.Event!.StartDate).ToListAsync();
        return View(regs);
    }

    public async Task<IActionResult> Ticket(int id)
    {
        var userId = _users.GetUserId(User)!;
        var reg = await _db.Registrations.Include(r => r.Event).Include(r => r.Student)
            .FirstOrDefaultAsync(r => r.Id == id && r.StudentId == userId);
        return reg == null ? NotFound() : View(reg);
    }

    private static string NewTicketCode() =>
        "CE-" + Convert.ToHexString(Guid.NewGuid().ToByteArray())[..8];
}
