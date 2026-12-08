using Campusly.Services.Implementations;
using Campusly.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Campusly.Controllers;

public class HomeController(DiscoveryService discovery, IWebHostEnvironment environment) : Controller
{
    public async Task<IActionResult> Index() => View(await discovery.GetAsync(new DiscoveryViewModel()));
    public IActionResult Error() { Response.StatusCode = 500; return View("~/Views/Shared/Error.cshtml"); }
    public IActionResult Setup() => environment.IsDevelopment() ? View() : NotFound();
}
