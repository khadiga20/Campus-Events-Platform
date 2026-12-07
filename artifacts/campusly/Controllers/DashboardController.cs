using System.Security.Claims;
using Campusly.Models;
using Campusly.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Campusly.Controllers;

[Authorize]
public class DashboardController(IDashboardService dashboards) : Controller
{
    public async Task<IActionResult> Index()
    {
        var role = User.IsInRole(Roles.Administrator) ? Roles.Administrator : User.IsInRole(Roles.Organizer) ? Roles.Organizer : Roles.Student;
        return View(await dashboards.GetAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!, User.Identity!.Name!, role));
    }
}
