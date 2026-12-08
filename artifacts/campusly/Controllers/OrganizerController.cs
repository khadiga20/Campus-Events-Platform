
using System.Security.Claims;
using Campusly.Data;
using Campusly.Models;
using Campusly.Services.Interfaces;
using Campusly.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Campusly.Controllers;

[Authorize(Roles = Roles.Organizer + "," + Roles.Administrator)]
public class OrganizerController(
    AppDbContext db,
    IEventService events,
    IRegistrationService registrations,
    IWebHostEnvironment environment) : Controller
{
    private string UserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    private bool IsAdmin => User.IsInRole(Roles.Administrator);

    public IActionResult Index() =>
        RedirectToAction("Index", "Dashboard");

    [HttpGet]
    public async Task<IActionResult> Events()
    {
        var query = db.Events
            .AsNoTracking()
            .Include(e => e.Category)
            .Include(e => e.Organizer)
            .Include(e => e.Registrations)
            .AsQueryable();

        if (!IsAdmin)
            query = query.Where(e => e.OrganizerId == UserId);

        return View(
            await query
                .OrderByDescending(e => e.CreatedAt)
                .ToListAsync());
    }

    [Authorize(Roles = Roles.Organizer)]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        return View("EventForm", new EventFormViewModel
        {
            Categories = await Categories()
        });
    }

    [Authorize(Roles = Roles.Organizer)]
    [HttpPost]
    public async Task<IActionResult> Create(EventFormViewModel form, string? submitAction = null)
    {
        var submitForReview = string.Equals(submitAction, "submit", StringComparison.OrdinalIgnoreCase);

        if (ModelState.IsValid)
        {
            var uploadedImagePath = await SaveEventImageAsync(form.UploadImage);

            if (!ModelState.IsValid)
            {
                form.Categories = await Categories();
                return View("EventForm", form);
            }

            if (uploadedImagePath != null)
                form.ImagePath = uploadedImagePath;
            else if (form.RemoveImage)
                form.ImagePath = "/images/event-default.svg";

            var result = await events.CreateAsync(form, UserId, submitForReview);

            if (result.Success)
            {
                TempData["Success"] = result.Message;
                return RedirectToAction(nameof(Events));
            }

            ModelState.AddModelError("", result.Message);
        }

        form.Categories = await Categories();

        return View("EventForm", form);
    }


    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await db.Events
            .AsNoTracking()
            .SingleOrDefaultAsync(e => e.Id == id);

        if (item is null)
            return NotFound();

        if (!IsAdmin && item.OrganizerId != UserId)
            return Forbid();

        var activeRegistrations = await db.Registrations
            .CountAsync(r =>
                r.EventId == item.Id &&
                (r.Status == RegistrationStatus.Registered ||
                 r.Status == RegistrationStatus.Attended));

        return View("EventForm", new EventFormViewModel
        {
            Id = item.Id,
            Title = item.Title,
            ShortDescription = item.ShortDescription,
            Description = item.Description,
            Venue = item.Venue,
            Capacity = item.Capacity,
            CategoryId = item.CategoryId,
            ImagePath = item.ImagePath,
            StartDate = item.StartDate,
            EndDate = item.EndDate,
            ActiveRegistrations = activeRegistrations,
            Categories = await Categories()
        });
    }


    [HttpPost]
    public async Task<IActionResult> Edit(EventFormViewModel form)
    {
        var existingEvent = await db.Events
            .AsNoTracking()
            .SingleOrDefaultAsync(e => e.Id == form.Id);

        if (existingEvent is null)
            return NotFound();

        if (!IsAdmin && existingEvent.OrganizerId != UserId)
            return Forbid();

        var libraryImageSelected = Request.Form.TryGetValue(nameof(EventFormViewModel.ImagePath), out var postedImagePath)
            && ImagePolicy.IsAllowed(postedImagePath.ToString());

        if (form.RemoveImage)
        {
            form.ImagePath = libraryImageSelected && postedImagePath.ToString() != "/images/event-default.svg"
                ? postedImagePath.ToString()
                : "/images/event-default.svg";
        }
        else if (libraryImageSelected)
        {
            form.ImagePath = postedImagePath.ToString();
        }
        else
        {
            // Preserve existing image (including custom uploads) unless replaced or removed
            form.ImagePath = existingEvent.ImagePath;
        }

        if (ModelState.IsValid)
        {
            var uploadedImagePath = await SaveEventImageAsync(form.UploadImage);

            if (!ModelState.IsValid)
            {
                form.ActiveRegistrations = await db.Registrations.CountAsync(r =>
                    r.EventId == form.Id &&
                    (r.Status == RegistrationStatus.Registered ||
                     r.Status == RegistrationStatus.Attended));

                form.Categories = await Categories();
                return View("EventForm", form);
            }

            if (uploadedImagePath != null)
                form.ImagePath = uploadedImagePath;

            var result = await events.UpdateAsync(form, UserId, IsAdmin);

            if (result.Success)
            {
                TempData["Success"] = result.Message;
                return RedirectToAction(nameof(Events));
            }

            ModelState.AddModelError("", result.Message);
        }

        form.ActiveRegistrations = await db.Registrations.CountAsync(r =>
            r.EventId == form.Id &&
            (r.Status == RegistrationStatus.Registered ||
             r.Status == RegistrationStatus.Attended));

        form.Categories = await Categories();

        return View("EventForm", form);
    }

    [HttpPost]
    public async Task<IActionResult> ChangeStatus(int id, EventStatus status)
    {
        if (!ModelState.IsValid)
            return BadRequest();

        var result = await events.TransitionAsync(
            id, status, UserId, IsAdmin);

        TempData[result.Success ? "Success" : "Error"] =
            result.Message;

        return RedirectToAction(nameof(Events));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await events.DeleteAsync(id, UserId, IsAdmin);

        TempData[result.Success ? "Success" : "Error"] =
            result.Message;

        return RedirectToAction(nameof(Events));
    }

    [HttpGet]
    public async Task<IActionResult> Attendees(int id, string? returnUrl = null)
    {
        var item = await db.Events
            .AsNoTracking()
            .Include(e => e.Registrations)
            .ThenInclude(r => r.Student)
            .SingleOrDefaultAsync(e => e.Id == id);

        if (item is null)
            return NotFound();

        if (!IsAdmin && item.OrganizerId != UserId)
            return Forbid();

        ViewData["ReturnUrl"] = NavigationHelper.ResolveReturnUrl(
            this,
            returnUrl,
            Url.Action(nameof(Events), "Organizer")!);

        return View(item);
    }

    [HttpGet]
    public async Task<IActionResult> Registrations()
    {
        var query = db.Registrations
            .AsNoTracking()
            .Include(r => r.Event)
            .Include(r => r.Student)
            .AsQueryable();

        if (!IsAdmin)
            query = query.Where(r => r.Event.OrganizerId == UserId);

        return View(
            await query
                .OrderByDescending(r => r.RegistrationDate)
                .ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Attend(int id, int registrationId, string? returnUrl = null)
    {
        var result = await registrations.MarkAttendanceAsync(
            id, registrationId, UserId, IsAdmin);

        TempData[result.Success ? "Success" : "Error"] =
            result.Message;

        return RedirectToAction(nameof(Attendees), new { id, returnUrl = Url.IsLocalUrl(returnUrl) ? returnUrl : null });
    }


    private async Task<string?> SaveEventImageAsync(IFormFile? file)
    {
        if (file == null || file.Length == 0)
            return null;

        const long maxFileSize = 5 * 1024 * 1024;

        if (file.Length > maxFileSize)
        {
            ModelState.AddModelError(
                nameof(EventFormViewModel.UploadImage),
                "Image size must not exceed 5 MB.");

            return null;
        }

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        if (!allowedExtensions.Contains(extension))
        {
            ModelState.AddModelError(
                nameof(EventFormViewModel.UploadImage),
                "Only JPG, JPEG, PNG and WEBP images are allowed.");

            return null;
        }

        var allowedContentTypes = new[]
        {
            "image/jpeg",
            "image/png",
            "image/webp"
        };

        if (!allowedContentTypes.Contains(file.ContentType.ToLowerInvariant()))
        {
            ModelState.AddModelError(
                nameof(EventFormViewModel.UploadImage),
                "The uploaded file is not a supported image.");

            return null;
        }

        // Validate file signature to prevent spoofed extensions/content-types
        await using (var input = file.OpenReadStream())
        {
            var header = new byte[12];
            var bytesRead = await input.ReadAsync(header.AsMemory(0, header.Length));
            var isJpeg = bytesRead >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
            var isPng = bytesRead >= 8 && header.Take(8).SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A });
            var isWebp = bytesRead >= 12 && header.Take(4).SequenceEqual("RIFF"u8.ToArray()) && header.Skip(8).Take(4).SequenceEqual("WEBP"u8.ToArray());

            if (((extension is ".jpg" or ".jpeg") && !isJpeg) ||
                (extension == ".png" && !isPng) ||
                (extension == ".webp" && !isWebp))
            {
                ModelState.AddModelError(
                    nameof(EventFormViewModel.UploadImage),
                    "The uploaded file is not a valid JPG, PNG, or WEBP image.");

                return null;
            }
        }

        var webRoot = environment.WebRootPath
                      ?? Path.Combine(environment.ContentRootPath, "wwwroot");

        var folder = Path.Combine(
            webRoot,
            "images",
            "events");

        Directory.CreateDirectory(folder);

        var fileName = $"{Guid.NewGuid():N}{extension}";
        var filePath = Path.Combine(folder, fileName);

        await using var stream = new FileStream(filePath, FileMode.CreateNew);
        await file.CopyToAsync(stream);

        return $"/images/events/{fileName}";
    }


    private Task<List<Category>> Categories() =>
        db.Categories
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .ToListAsync();
}
