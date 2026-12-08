using System.ComponentModel.DataAnnotations;
using System.Text.Encodings.Web;
using Campusly.Data;
using Campusly.Models;
using Campusly.Services.Interfaces;
using Campusly.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Campusly.Controllers;

[Authorize(Roles = Roles.Administrator)]
public class AdminController(
    AppDbContext db,
    UserManager<ApplicationUser> users,
    IEventService events,
    IDashboardService dashboards,
    IEmailService email,
    ILogger<AdminController> logger) : Controller
{
    public async Task<IActionResult> Index()
    {
        var model = await dashboards.GetAsync(
            users.GetUserId(User)!,
            User.Identity?.Name ?? "",
            Roles.Administrator
        );

        return View("Dashboard", model);
    }

    public async Task<IActionResult> Users()
    {
        var rows = await (from u in db.Users.AsNoTracking()
                          join ur in db.UserRoles on u.Id equals ur.UserId
                          join role in db.Roles on ur.RoleId equals role.Id
                          orderby u.CreatedAt descending
                          select new UserRowViewModel
                          {
                              Id = u.Id,
                              FullName = u.FullName,
                              Email = u.Email!,
                              IsActive = u.IsActive,
                              Role = role.Name!,
                              RequestedRole = u.RequestedRole,
                              ApprovalStatus = u.ApprovalStatus
                          }).ToListAsync();
        return View(rows);
    }

    [HttpPost]
    public async Task<IActionResult> ApproveOrganizer(string id)
    {
        var user = await users.FindByIdAsync(id);
        if (user is null) return NotFound();

        if (await users.IsInRoleAsync(user, Roles.Administrator))
        {
            TempData["Error"] = "Administrator accounts cannot be modified here.";
            return RedirectToAction(nameof(Index));
        }

        if (user.RequestedRole != Roles.Organizer || user.ApprovalStatus != OrganizerApprovalStatus.Pending)
        {
            TempData["Error"] = "This organizer application is no longer pending review.";
            return RedirectToAction(nameof(Index));
        }

        await using var transaction = await db.Database.BeginTransactionAsync();
        var previous = await users.GetRolesAsync(user);
        user.ApprovalStatus = OrganizerApprovalStatus.Approved;

        var update = await users.UpdateAsync(user);
        var remove = previous.Count > 0 ? await users.RemoveFromRolesAsync(user, previous) : IdentityResult.Success;
        var add = await users.AddToRoleAsync(user, Roles.Organizer);
        var stamp = await users.UpdateSecurityStampAsync(user);

        if (!update.Succeeded || !remove.Succeeded || !add.Succeeded || !stamp.Succeeded)
        {
            TempData["Error"] = "The organizer application could not be approved. No changes were saved.";
            return RedirectToAction(nameof(Index));
        }

        await transaction.CommitAsync();

        await TrySendOrganizerDecisionEmailAsync(user, approved: true);

        TempData["Success"] = $"{user.FullName}'s Organizer application has been approved.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> RejectOrganizer(string id)
    {
        var user = await users.FindByIdAsync(id);
        if (user is null) return NotFound();

        if (await users.IsInRoleAsync(user, Roles.Administrator))
        {
            TempData["Error"] = "Administrator accounts cannot be modified here.";
            return RedirectToAction(nameof(Index));
        }

        if (user.RequestedRole != Roles.Organizer || user.ApprovalStatus != OrganizerApprovalStatus.Pending)
        {
            TempData["Error"] = "This organizer application is no longer pending review.";
            return RedirectToAction(nameof(Index));
        }

        user.ApprovalStatus = OrganizerApprovalStatus.Rejected;
        var update = await users.UpdateAsync(user);
        if (!update.Succeeded)
        {
            TempData["Error"] = "The organizer application could not be rejected. No changes were saved.";
            return RedirectToAction(nameof(Index));
        }

        await TrySendOrganizerDecisionEmailAsync(user, approved: false);

        TempData["Success"] = $"{user.FullName}'s Organizer application has been rejected.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> UpdateUser(string id, string role, bool isActive)
    {
        var user = await users.FindByIdAsync(id);
        if (user is null) return NotFound();
        if (await users.IsInRoleAsync(user, Roles.Administrator))
        {
            TempData["Error"] = "Administrator accounts are protected. Use the authorized seed process to provision administrators.";
            return RedirectToAction(nameof(Users));
        }
        if (role is not (Roles.Student or Roles.Organizer)) return BadRequest();
        var previous = await users.GetRolesAsync(user);
        if (previous.Contains(Roles.Organizer) && role == Roles.Student && await db.Events.AnyAsync(e => e.OrganizerId == id))
        {
            TempData["Error"] = "An organizer with event history cannot be demoted. Deactivate the account instead.";
            return RedirectToAction(nameof(Users));
        }
        await using var transaction = await db.Database.BeginTransactionAsync();
        user.IsActive = isActive;
        if (role == Roles.Organizer)
        {
            user.ApprovalStatus = OrganizerApprovalStatus.Approved;
        }
        else if (user.ApprovalStatus == OrganizerApprovalStatus.Approved)
        {
            user.ApprovalStatus = OrganizerApprovalStatus.NotRequired;
        }
        var update = await users.UpdateAsync(user);
        var remove = await users.RemoveFromRolesAsync(user, previous);
        var add = await users.AddToRoleAsync(user, role);
        var stamp = await users.UpdateSecurityStampAsync(user);
        if (!update.Succeeded || !remove.Succeeded || !add.Succeeded || !stamp.Succeeded)
        {
            TempData["Error"] = "The user could not be updated. No changes were saved.";
            return RedirectToAction(nameof(Users));
        }
        await transaction.CommitAsync();
        TempData["Success"] = "User access updated. Existing sessions must sign in again.";
        return RedirectToAction(nameof(Users));
    }

    public async Task<IActionResult> Moderation() => View(await db.Events.AsNoTracking().Include(e => e.Category).Include(e => e.Organizer).Include(e => e.Registrations)
        .Where(e => e.Status == EventStatus.PendingApproval).OrderBy(e => e.CreatedAt).ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Moderate(int id, bool approve)
    {
        var result = await events.TransitionAsync(id, approve ? EventStatus.Published : EventStatus.Rejected, users.GetUserId(User)!, true);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Moderation));
    }

    public async Task<IActionResult> Categories() => View(await db.Categories.AsNoTracking().Include(c => c.Events).OrderBy(c => c.Name).ToListAsync());

    [HttpPost]
    public async Task<IActionResult> SaveCategory(CategoryInput input)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Enter a category name (2–60 characters) and a description up to 250 characters.";
            return RedirectToAction(nameof(Categories));
        }
        var name = input.Name.Trim();
        if (await db.Categories.AnyAsync(c => c.Name == name && c.Id != input.Id))
        {
            TempData["Error"] = "A category with this name already exists.";
            return RedirectToAction(nameof(Categories));
        }
        var item = input.Id == 0 ? new Category() : await db.Categories.FindAsync(input.Id);
        if (item is null) return NotFound();
        item.Name = name; item.Description = input.Description?.Trim() ?? ""; item.IsActive = input.IsActive;
        if (input.Id == 0) db.Categories.Add(item);
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException) { TempData["Error"] = "This category could not be saved. The name may already be in use."; return RedirectToAction(nameof(Categories)); }
        TempData["Success"] = "Category saved.";
        return RedirectToAction(nameof(Categories));
    }

    [HttpPost]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var item = await db.Categories.Include(c => c.Events).SingleOrDefaultAsync(c => c.Id == id);
        if (item is null) return NotFound();
        if (item.Events.Count > 0) { TempData["Error"] = "This category has event history. Deactivate it instead."; return RedirectToAction(nameof(Categories)); }
        db.Categories.Remove(item);
        try { await db.SaveChangesAsync(); TempData["Success"] = "Category deleted."; }
        catch (DbUpdateException) { TempData["Error"] = "Category is in use. Deactivate it instead."; }
        return RedirectToAction(nameof(Categories));
    }

    private async Task TrySendOrganizerDecisionEmailAsync(ApplicationUser user, bool approved)
    {
        if (string.IsNullOrWhiteSpace(user.Email)) return;
        try
        {
            var safeName = HtmlEncoder.Default.Encode(user.FullName);
            var subject = approved
                ? "Your Campusly Organizer application has been approved"
                : "Update on your Campusly Organizer application";
            var body = approved
                ? $"<div style=\"font-family:Arial,sans-serif;line-height:1.7;\"><h2>Organizer application approved</h2><p>Hi {safeName},</p><p>Your Organizer account has been approved. Sign in to Campusly to start creating and managing events.</p></div>"
                : $"<div style=\"font-family:Arial,sans-serif;line-height:1.7;\"><h2>Organizer application update</h2><p>Hi {safeName},</p><p>Your Organizer application was rejected. You can continue using Campusly with your Student account.</p></div>";

            await email.SendEmailAsync(user.Email, subject, body);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Could not send organizer decision email to user {UserId}.", user.Id);
        }
    }
}

public class CategoryInput
{
    public int Id { get; set; }
    [Required, StringLength(60, MinimumLength = 2)] public string Name { get; set; } = "";
    [StringLength(250)] public string? Description { get; set; }
    public bool IsActive { get; set; }
}
