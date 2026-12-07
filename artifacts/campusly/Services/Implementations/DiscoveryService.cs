using Campusly.Data;
using Campusly.Models;
using Campusly.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Campusly.Services.Implementations;

public class DiscoveryService(AppDbContext db, DatabaseConfiguration configuration)
{
    public async Task<DiscoveryViewModel> GetAsync(DiscoveryViewModel model)
    {
        if (!configuration.IsConfigured) return model;
        try
        {
            if (!await db.Database.CanConnectAsync()) return model;
            model.Categories = await db.Categories.AsNoTracking().Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync();
            var query = db.Events.AsNoTracking().Include(e => e.Category).Include(e => e.Organizer).Include(e => e.Registrations)
                .Where(e => e.Status == EventStatus.Published);
            if (!string.IsNullOrWhiteSpace(model.Search))
            {
                var search = model.Search.Trim();
                query = query.Where(e => e.Title.Contains(search) || e.Description.Contains(search) || e.Venue.Contains(search));
            }
            if (model.CategoryId.HasValue) query = query.Where(e => e.CategoryId == model.CategoryId);
            if (model.Date.HasValue)
            {
                var day = model.Date.Value.Date;
                query = query.Where(e => e.StartDate >= day && e.StartDate < day.AddDays(1));
            }
            if (model.Upcoming) query = query.Where(e => e.StartDate > DateTime.UtcNow);
            if (model.AvailableOnly) query = query.Where(e => e.StartDate > DateTime.UtcNow && e.Capacity > e.Registrations.Count(r => r.Status != RegistrationStatus.Cancelled));
            model.Events = await (model.Sort == "newest" ? query.OrderByDescending(e => e.CreatedAt) : query.OrderBy(e => e.StartDate)).ToListAsync();
            model.Students = await (from userRole in db.UserRoles join role in db.Roles on userRole.RoleId equals role.Id where role.Name == Roles.Student select userRole).CountAsync();
            model.Organizers = await (from userRole in db.UserRoles join role in db.Roles on userRole.RoleId equals role.Id where role.Name == Roles.Organizer select userRole).CountAsync();
            model.PublishedEvents = await db.Events.CountAsync(e => e.Status == EventStatus.Published);
            model.DatabaseReady = true;
        }
        catch (Microsoft.Data.SqlClient.SqlException) { model.DatabaseReady = false; }
        return model;
    }
}
