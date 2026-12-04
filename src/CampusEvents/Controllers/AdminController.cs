using CampusEvents.Data;
using CampusEvents.Models;
using CampusEvents.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusEvents.Controllers;

// Admin side: overview, manage users, review & manage all events.
[Authorize(Roles = Roles.Admin)]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _users;

    public AdminController(ApplicationDbContext db, UserManager<ApplicationUser> users)
    {
        _db = db;
        _users = users;
    }

    public async Task<IActionResult> Index()
    {
        var model = new AdminDashboardViewModel
        {
            Students = (await _users.GetUsersInRoleAsync(Roles.Student)).Count,
            Organizers = (await _users.GetUsersInRoleAsync(Roles.Organizer)).Count,
            TotalEvents = await _db.Events.CountAsync(),
            PendingEvents = await _db.Events.CountAsync(e => e.Status == EventStatus.Pending),
            Registrations = await _db.Registrations.CountAsync(),
            LatestPending = await _db.Events.Include(e => e.Organizer)
                .Where(e => e.Status == EventStatus.Pending)
                .OrderBy(e => e.CreatedAt).Take(5).ToListAsync(),
            WaitingOrganizers = await _users.Users.Where(u => !u.IsApproved)
                .OrderBy(u => u.CreatedAt).ToListAsync()
        };
        return View(model);
    }

    // ---------- Users ----------
    public async Task<IActionResult> Users(string? role)
    {
        var rows = new List<UserRowViewModel>();
        foreach (var u in await _users.Users.OrderBy(u => u.FullName).ToListAsync())
        {
            var roles = await _users.GetRolesAsync(u);
            var r = roles.FirstOrDefault() ?? "-";
            if (!string.IsNullOrEmpty(role) && r != role) continue;
            rows.Add(new UserRowViewModel
            {
                Id = u.Id, FullName = u.FullName, Email = u.Email ?? "", Role = r, CreatedAt = u.CreatedAt,
                IsLocked = u.LockoutEnd.HasValue && u.LockoutEnd > DateTimeOffset.UtcNow,
                IsApproved = u.IsApproved
            });
        }
        ViewBag.Role = role;
        return View(rows);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveUser(string id)
    {
        var user = await _users.FindByIdAsync(id);
        if (user == null) return NotFound();
        user.IsApproved = true;
        await _users.UpdateAsync(user);
        TempData["Success"] = $"{user.FullName} can log in now.";
        return RedirectToAction(nameof(Users));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleLock(string id)
    {
        var user = await _users.FindByIdAsync(id);
        if (user == null) return NotFound();
        if (await _users.IsInRoleAsync(user, Roles.Admin))
        {
            TempData["Error"] = "An admin account can't be blocked.";
            return RedirectToAction(nameof(Users));
        }

        var locked = user.LockoutEnd.HasValue && user.LockoutEnd > DateTimeOffset.UtcNow;
        await _users.SetLockoutEnabledAsync(user, true);
        await _users.SetLockoutEndDateAsync(user, locked ? null : DateTimeOffset.MaxValue);
        await _users.ResetAccessFailedCountAsync(user);
        // log the user out if they are logged in right now
        await _users.UpdateSecurityStampAsync(user);
        TempData["Success"] = locked ? $"{user.FullName} was unblocked." : $"{user.FullName} was blocked.";
        return RedirectToAction(nameof(Users));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteUser(string id)
    {
        var user = await _users.FindByIdAsync(id);
        if (user == null) return NotFound();
        if (await _users.IsInRoleAsync(user, Roles.Admin))
        {
            TempData["Error"] = "An admin account can't be deleted.";
            return RedirectToAction(nameof(Users));
        }

        // Remove data that points to this user first.
        _db.Registrations.RemoveRange(_db.Registrations.Where(r => r.StudentId == id));
        _db.Events.RemoveRange(_db.Events.Where(e => e.OrganizerId == id));
        await _db.SaveChangesAsync();
        await _users.DeleteAsync(user);
        TempData["Success"] = "User deleted.";
        return RedirectToAction(nameof(Users));
    }

    // ---------- Events ----------
    public async Task<IActionResult> Events(EventStatus? status)
    {
        var query = _db.Events.Include(e => e.Organizer).Include(e => e.Registrations).AsQueryable();
        if (status.HasValue) query = query.Where(e => e.Status == status);
        ViewBag.Status = status;
        return View(await query.OrderByDescending(e => e.CreatedAt).ToListAsync());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SetStatus(int id, EventStatus status)
    {
        if (!ModelState.IsValid || !Enum.IsDefined(status)) return BadRequest();
        var ev = await _db.Events.FindAsync(id);
        if (ev == null) return NotFound();
        ev.Status = status;
        await _db.SaveChangesAsync();
        TempData["Success"] = $"\"{ev.Title}\" is now {status}.";
        return RedirectToAction(nameof(Events));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteEvent(int id)
    {
        var ev = await _db.Events.FindAsync(id);
        if (ev == null) return NotFound();
        _db.Events.Remove(ev);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Event deleted.";
        return RedirectToAction(nameof(Events));
    }
}
