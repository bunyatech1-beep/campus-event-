using System.Diagnostics;
using CampusEvents.Models;
using Microsoft.AspNetCore.Mvc;

namespace CampusEvents.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        // Send each logged-in user to their own dashboard.
        if (User.IsInRole(Roles.Admin)) return RedirectToAction("Index", "Admin");
        if (User.IsInRole(Roles.Organizer)) return RedirectToAction("Index", "Organizer");
        if (User.IsInRole(Roles.Student)) return RedirectToAction("Index", "Events");
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
