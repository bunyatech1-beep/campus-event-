using CampusEvents.Models;
using CampusEvents.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CampusEvents.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly SignInManager<ApplicationUser> _signIn;

    public AccountController(UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn)
    {
        _users = users;
        _signIn = signIn;
    }

    [HttpGet]
    public IActionResult Register() => View(new RegisterViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (model.Role != Roles.Student && model.Role != Roles.Organizer)
            ModelState.AddModelError(nameof(model.Role), "Choose Student or Organizer.");
        if (!ModelState.IsValid) return View(model);

        var isOrganizer = model.Role == Roles.Organizer;
        var user = new ApplicationUser
        {
            UserName = model.Email, Email = model.Email, FullName = model.FullName,
            IsApproved = !isOrganizer
        };
        var result = await _users.CreateAsync(user, model.Password);
        if (!result.Succeeded)
        {
            foreach (var e in result.Errors) ModelState.AddModelError(string.Empty, e.Description);
            return View(model);
        }

        await _users.AddToRoleAsync(user, model.Role);

        if (isOrganizer)
        {
            TempData["Success"] = "Your organizer account was sent to the admin. You can log in after it is approved.";
            return RedirectToAction(nameof(Login));
        }

        await _signIn.SignInAsync(user, isPersistent: false);
        TempData["Success"] = $"Welcome, {user.FullName}!";
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid) return View(model);

        var waiting = await _users.FindByEmailAsync(model.Email);
        if (waiting != null && !waiting.IsApproved && await _users.CheckPasswordAsync(waiting, model.Password))
        {
            ModelState.AddModelError(string.Empty, "Your organizer account is waiting for the admin's approval.");
            return View(model);
        }

        var result = await _signIn.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: true);
        if (result.Succeeded)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)) return Redirect(returnUrl);
            return RedirectToAction("Index", "Home");
        }

        ModelState.AddModelError(string.Empty, result.IsLockedOut
            ? "This account is locked. Try again in 5 minutes, or contact the admin if it was blocked."
            : "Invalid email or password.");
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize]
    public async Task<IActionResult> Logout()
    {
        await _signIn.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    public IActionResult AccessDenied() => View();
}
