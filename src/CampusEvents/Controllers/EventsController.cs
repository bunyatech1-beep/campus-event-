using CampusEvents.Data;
using CampusEvents.Models;
using CampusEvents.Models.ViewModels;
using CampusEvents.Services;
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
    private readonly RegistrationService _registrations;

    public EventsController(ApplicationDbContext db, UserManager<ApplicationUser> users, RegistrationService registrations)
    {
        _db = db;
        _users = users;
        _registrations = registrations;
    }

    public async Task<IActionResult> Index(EventFilterViewModel filter)
    {
        var userId = _users.GetUserId(User)!;
        var query = _db.Events.Include(e => e.Category)
            .Where(e => e.Status == EventStatus.Approved && e.EndDate >= DateTime.Now);

        if (!string.IsNullOrWhiteSpace(filter.Search))
            query = query.Where(e => e.Title.Contains(filter.Search) || e.Location.Contains(filter.Search));
        if (filter.CategoryId.HasValue)
            query = query.Where(e => e.CategoryId == filter.CategoryId);
        if (filter.From.HasValue)
            query = query.Where(e => e.StartDate >= filter.From.Value.Date);
        if (filter.OnlyAvailable)
            query = query.Where(e => e.Registrations.Count < e.Capacity);

        var items = await query.OrderBy(e => e.StartDate)
            .Select(e => new EventListItemViewModel
            {
                Event = e,
                RegisteredCount = e.Registrations.Count,
                IsRegistered = e.Registrations.Any(r => r.StudentId == userId)
            }).ToListAsync();

        ViewBag.Categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync();
        ViewBag.Filter = filter;
        return View(items);
    }

    public async Task<IActionResult> Details(int id)
    {
        var userId = _users.GetUserId(User)!;
        // cancelled events are still shown, so registered students can see the news
        var item = await _db.Events.Include(e => e.Organizer).Include(e => e.Category)
            .Where(e => e.Id == id && (e.Status == EventStatus.Approved || e.Status == EventStatus.Cancelled))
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
        var result = await _registrations.RegisterAsync(id, _users.GetUserId(User)!);
        if (!result.Succeeded)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction(nameof(Details), new { id });
        }
        TempData["Success"] = "Registered successfully! Here is your ticket.";
        return RedirectToAction(nameof(Ticket), new { id = result.Registration!.Id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var error = await _registrations.CancelAsync(id, _users.GetUserId(User)!);
        if (error != null) TempData["Error"] = error;
        else TempData["Success"] = "Your registration was cancelled.";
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
}
