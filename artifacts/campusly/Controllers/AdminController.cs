using System.ComponentModel.DataAnnotations;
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
    IDashboardService dashboards) : Controller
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
                          select new UserRowViewModel { Id = u.Id, FullName = u.FullName, Email = u.Email!, IsActive = u.IsActive, Role = role.Name! }).ToListAsync();
        return View(rows);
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
}

public class CategoryInput
{
    public int Id { get; set; }
    [Required, StringLength(60, MinimumLength = 2)] public string Name { get; set; } = "";
    [StringLength(250)] public string? Description { get; set; }
    public bool IsActive { get; set; }
}
