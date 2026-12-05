using CampusEvents.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CampusEvents.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Registration> Registrations => Set<Registration>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Category>(c =>
        {
            // Two categories can't have the same name.
            c.HasIndex(x => x.Name).IsUnique();
        });

        builder.Entity<Event>(e =>
        {
            e.HasOne(x => x.Organizer)
             .WithMany(u => u.OrganizedEvents)
             .HasForeignKey(x => x.OrganizerId)
             .OnDelete(DeleteBehavior.Restrict);
            // A category that is used by events can't be deleted.
            e.HasOne(x => x.Category)
             .WithMany(c => c.Events)
             .HasForeignKey(x => x.CategoryId)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => x.StartDate);
        });

        builder.Entity<Registration>(r =>
        {
            r.HasOne(x => x.Event)
             .WithMany(ev => ev.Registrations)
             .HasForeignKey(x => x.EventId)
             .OnDelete(DeleteBehavior.Cascade);
            r.HasOne(x => x.Student)
             .WithMany(u => u.Registrations)
             .HasForeignKey(x => x.StudentId)
             .OnDelete(DeleteBehavior.Restrict);
            // A student can register only once per event.
            r.HasIndex(x => new { x.EventId, x.StudentId }).IsUnique();
            r.HasIndex(x => x.TicketCode).IsUnique();
            r.Property(x => x.TicketCode).HasMaxLength(12);
        });
    }
}
