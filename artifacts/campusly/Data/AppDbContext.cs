using Campusly.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Campusly.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<EventRegistration> Registrations => Set<EventRegistration>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(u => u.RequestedRole).HasMaxLength(30).HasDefaultValue(Models.Roles.Student);
            entity.Property(u => u.ApprovalStatus).HasConversion<string>().HasMaxLength(30).HasDefaultValue(OrganizerApprovalStatus.NotRequired);
        });
        builder.Entity<Event>(entity =>
        {
            entity.Ignore(e => e.RemainingSeats);
            entity.HasOne(e => e.Organizer).WithMany().HasForeignKey(e => e.OrganizerId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Category).WithMany(c => c.Events).HasForeignKey(e => e.CategoryId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.Status, e.StartDate });
            entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(30);
            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Events_Capacity", "[Capacity] > 0");
                t.HasCheckConstraint("CK_Events_Dates", "[EndDate] > [StartDate]");
            });
        });
        builder.Entity<Category>().HasIndex(c => c.Name).IsUnique();
        builder.Entity<EventRegistration>(entity =>
        {
            entity.HasOne(r => r.Student).WithMany().HasForeignKey(r => r.StudentId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(r => r.Event).WithMany(e => e.Registrations).HasForeignKey(r => r.EventId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(r => new { r.StudentId, r.EventId }).IsUnique();
            entity.Property(r => r.Status).HasConversion<string>().HasMaxLength(30);
        });
    }
}

public record DatabaseConfiguration(bool IsConfigured);
public class DatabaseUnavailableException : Exception;
