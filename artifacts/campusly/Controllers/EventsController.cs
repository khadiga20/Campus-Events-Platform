using System.Security.Claims;
using Campusly.Data;
using Campusly.Models;
using Campusly.Services.Implementations;
using Campusly.Services.Interfaces;
using Campusly.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Campusly.Controllers;

public class EventsController(DiscoveryService discovery, AppDbContext db, IRegistrationService registrations, DatabaseConfiguration configuration) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] DiscoveryViewModel filter) =>
        View(await discovery.GetAsync(new DiscoveryViewModel
        {
            Search = filter.Search, CategoryId = filter.CategoryId, Date = filter.Date,
            AvailableOnly = filter.AvailableOnly, Upcoming = filter.Upcoming, Sort = filter.Sort
        }));

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        if (!configuration.IsConfigured) throw new DatabaseUnavailableException();
        var item = await db.Events.AsNoTracking().Include(e => e.Category).Include(e => e.Organizer).Include(e => e.Registrations).SingleOrDefaultAsync(e => e.Id == id);
        if (item is null) return NotFound();
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var ownRegistration = item.Registrations.SingleOrDefault(r => r.StudentId == userId);
        if (item.Status != EventStatus.Published && !User.IsInRole(Roles.Administrator) && item.OrganizerId != userId && ownRegistration is null) return NotFound();
        return View(new EventDetailsViewModel { Event = item, Registration = ownRegistration });
    }

    [Authorize(Roles = Roles.Student), HttpPost]
    public async Task<IActionResult> Register(int id)
    {
        var result = await registrations.RegisterAsync(id, User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Roles = Roles.Student), HttpPost]
    public async Task<IActionResult> CancelRegistration(int id)
    {
        var result = await registrations.CancelAsync(id, User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction("Index", "Dashboard");
    }
}
