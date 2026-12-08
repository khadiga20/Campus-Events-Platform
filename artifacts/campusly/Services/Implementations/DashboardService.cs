using Campusly.Data;
using Campusly.Models;
using Campusly.Services.Interfaces;
using Campusly.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Campusly.Services.Implementations;

public class DashboardService(AppDbContext db, DatabaseConfiguration configuration) : IDashboardService
{
    public async Task<DashboardViewModel> GetAsync(string userId, string name, string role)
    {
        if (!configuration.IsConfigured) throw new DatabaseUnavailableException();
        var model = new DashboardViewModel { Role = role, Name = name };
        var currentUser = await db.Users.AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => new { u.FullName, u.RequestedRole, u.ApprovalStatus })
            .SingleOrDefaultAsync();
        if (currentUser != null)
        {
            if (!string.IsNullOrWhiteSpace(currentUser.FullName))
                model.Name = currentUser.FullName;
            model.RequestedRole = currentUser.RequestedRole;
            model.ApprovalStatus = currentUser.ApprovalStatus;
        }
        if (role == Roles.Student)
        {
            model.Registrations = await db.Registrations.AsNoTracking().Where(r => r.StudentId == userId)
                .Include(r => r.Event).ThenInclude(e => e.Category).OrderByDescending(r => r.RegistrationDate).ToListAsync();
            model.Statistics = new()
            {
                ["My registrations"] = model.Registrations.Count,
                ["Upcoming events"] = model.Registrations.Count(r => r.Status == RegistrationStatus.Registered && r.Event.StartDate > DateTime.UtcNow && r.Event.Status != EventStatus.Cancelled),
                ["Completed events"] = model.Registrations.Count(r => r.Status != RegistrationStatus.Cancelled && r.Event.EndDate < DateTime.UtcNow),
                ["Cancelled registrations"] = model.Registrations.Count(r => r.Status == RegistrationStatus.Cancelled)
            };
        }
        else
        {
            var events = db.Events.AsNoTracking().Include(e => e.Category).Include(e => e.Organizer).Include(e => e.Registrations).AsQueryable();
            if (role != Roles.Administrator) events = events.Where(e => e.OrganizerId == userId);
            model.Events = await events.OrderByDescending(e => e.CreatedAt).ToListAsync();
            model.Statistics = new()
            {
                ["Total events"] = model.Events.Count,
                ["Published events"] = model.Events.Count(e => e.Status == EventStatus.Published),
                ["Pending approval"] = model.Events.Count(e => e.Status == EventStatus.PendingApproval),
                ["Cancelled events"] = model.Events.Count(e => e.Status == EventStatus.Cancelled),
                ["Active registrations"] = model.Events.Sum(e => e.Registrations.Count(r => r.Status != RegistrationStatus.Cancelled)),
                ["Upcoming events"] = model.Events.Count(e => e.Status == EventStatus.Published && e.StartDate > DateTime.UtcNow)
            };
            if (role == Roles.Administrator)
            {
                model.OrganizerRequests = await db.Users.AsNoTracking()
                    .Where(u => u.RequestedRole == Roles.Organizer && u.ApprovalStatus == OrganizerApprovalStatus.Pending)
                    .OrderBy(u => u.CreatedAt)
                    .Select(u => new OrganizerRequestViewModel
                    {
                        Id = u.Id,
                        FullName = u.FullName,
                        Email = u.Email!,
                        RequestedRole = u.RequestedRole,
                        RegisteredAt = u.CreatedAt,
                        ApprovalStatus = u.ApprovalStatus
                    })
                    .ToListAsync();
                model.Statistics["Pending organizer requests"] = model.OrganizerRequests.Count;
                model.Statistics["Total users"] = await db.Users.CountAsync();
                model.Statistics["Total students"] = await (from ur in db.UserRoles join r in db.Roles on ur.RoleId equals r.Id where r.Name == Roles.Student select ur).CountAsync();
                model.Statistics["Total organizers"] = await (from ur in db.UserRoles join r in db.Roles on ur.RoleId equals r.Id where r.Name == Roles.Organizer select ur).CountAsync();
                model.Statistics["Total registrations"] = await db.Registrations.CountAsync();
                model.Registrations = await db.Registrations.AsNoTracking().Include(r => r.Student).Include(r => r.Event).OrderByDescending(r => r.RegistrationDate).Take(10).ToListAsync();
            }
        }
        return model;
    }
}
