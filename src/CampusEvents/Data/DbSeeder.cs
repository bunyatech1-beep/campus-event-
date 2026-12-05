using CampusEvents.Models;
using CampusEvents.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CampusEvents.Data;

// Creates the roles, a default admin and some demo data on first run.
public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration config)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        if (db.Database.IsRelational())
            await db.Database.MigrateAsync();
        else
            await db.Database.EnsureCreatedAsync();

        foreach (var role in Roles.All)
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));

        var adminEmail = config["Seed:AdminEmail"] ?? "admin@campus.local";
        var adminPassword = config["Seed:AdminPassword"] ?? "Admin@123";
        await EnsureUserAsync(userManager, adminEmail, adminPassword, "System Admin", Roles.Admin);

        // the first categories (the admin can add more)
        foreach (var name in new[] { "Career", "Culture", "Sports", "Technology", "Workshop" })
        {
            if (!await db.Categories.AnyAsync(c => c.Name == name))
                db.Categories.Add(new Category { Name = name });
        }
        await db.SaveChangesAsync();

        if (!config.GetValue("Seed:DemoData", true) || await db.Events.AnyAsync())
            return;

        var organizer = await EnsureUserAsync(userManager, "organizer@campus.local", "Organizer@123", "Student Activities Office", Roles.Organizer);
        var student = await EnsureUserAsync(userManager, "student@campus.local", "Student@123", "Demo Student", Roles.Student);

        var categories = await db.Categories.ToDictionaryAsync(c => c.Name, c => c.Id);
        var today = DateTime.Today;
        var workshop = new Event { Title = "Workshop: Build Your First Website", Description = "A hands-on workshop on HTML, CSS and JavaScript for beginners. Bring your laptop.", Location = "Main Hall", CategoryId = categories["Workshop"], StartDate = today.AddDays(5).AddHours(11), EndDate = today.AddDays(5).AddHours(13), Capacity = 120, Status = EventStatus.Approved, OrganizerId = organizer.Id };
        db.Events.AddRange(workshop,
            new Event { Title = "Career Fair 2027", Description = "Meet companies hiring fresh graduates and interns.", Location = "Sports Complex", CategoryId = categories["Career"], StartDate = today.AddDays(12).AddHours(9), EndDate = today.AddDays(12).AddHours(16), Capacity = 500, Status = EventStatus.Approved, OrganizerId = organizer.Id },
            new Event { Title = "Football Tournament", Description = "Inter-faculty football tournament. Form your team!", Location = "Stadium", CategoryId = categories["Sports"], StartDate = today.AddDays(20).AddHours(15), EndDate = today.AddDays(20).AddHours(19), Capacity = 80, Status = EventStatus.Pending, OrganizerId = organizer.Id });
        await db.SaveChangesAsync();

        // the demo student is already registered in the workshop
        db.Registrations.Add(new Registration { EventId = workshop.Id, StudentId = student.Id, TicketCode = RegistrationService.NewTicketCode() });
        await db.SaveChangesAsync();
    }

    private static async Task<ApplicationUser> EnsureUserAsync(UserManager<ApplicationUser> users, string email, string password, string name, string role)
    {
        var user = await users.FindByEmailAsync(email);
        if (user == null)
        {
            user = new ApplicationUser { UserName = email, Email = email, FullName = name, EmailConfirmed = true };
            var result = await users.CreateAsync(user, password);
            if (!result.Succeeded)
                throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
        }
        if (!await users.IsInRoleAsync(user, role))
            await users.AddToRoleAsync(user, role);
        return user;
    }
}
