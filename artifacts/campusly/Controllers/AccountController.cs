
using Campusly.Data;
using Campusly.Models;
using Campusly.Services.Interfaces;
using Campusly.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Encodings.Web;

namespace Campusly.Controllers;

public class AccountController(
    UserManager<ApplicationUser> users,
    SignInManager<ApplicationUser> signIn,
    DatabaseConfiguration configuration,
    AppDbContext db,
    IWebHostEnvironment environment,
    IEmailService email,
    ILogger<AccountController> logger) : Controller
{
    [HttpGet, AllowAnonymous]
    public IActionResult Register() => View(new RegisterViewModel());

    [HttpPost, AllowAnonymous]
    public async Task<IActionResult> Register(RegisterViewModel form)
    {
        if (form.AccountType is not (Roles.Student or Roles.Organizer))
        {
            ModelState.AddModelError(nameof(form.AccountType), "Please choose either Student or Organizer.");
        }

        if (!ModelState.IsValid) return View(form);

        RequireDatabase();

        var isOrganizerRequest = form.AccountType == Roles.Organizer;

        await using var transaction = await db.Database.BeginTransactionAsync();

        var user = new ApplicationUser
        {
            FullName = form.FullName.Trim(),
            Email = form.Email.Trim(),
            UserName = form.Email.Trim(),
            RequestedRole = isOrganizerRequest ? Roles.Organizer : Roles.Student,
            ApprovalStatus = isOrganizerRequest
                ? OrganizerApprovalStatus.Pending
                : OrganizerApprovalStatus.NotRequired
        };

        var result = await users.CreateAsync(user, form.Password);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(form);
        }

        // Public registration NEVER grants Organizer or Administrator permissions directly.
        // Organizer applicants receive Student permissions until an Administrator approves their request.
        var roleResult = await users.AddToRoleAsync(user, Roles.Student);

        if (!roleResult.Succeeded)
            throw new InvalidOperationException(
                "Student role must be initialized before public registration.");

        await transaction.CommitAsync();

        await signIn.SignInAsync(user, false);

        TempData["Success"] = isOrganizerRequest
            ? "Account created. Your Organizer application is waiting for Admin approval."
            : "Welcome to Campusly. Your next experience starts here.";

        return RedirectToAction("Index", "Dashboard");
    }

    [HttpGet, AllowAnonymous]
    public IActionResult Login(string? returnUrl = null) =>
        View(new LoginViewModel { ReturnUrl = returnUrl });

    [HttpPost, AllowAnonymous]
    public async Task<IActionResult> Login(LoginViewModel form)
    {
        if (!ModelState.IsValid) return View(form);

        RequireDatabase();

        var user = await users.FindByEmailAsync(form.Email.Trim());

        if (user is not { IsActive: true })
        {
            ModelState.AddModelError("",
                "The email or password is incorrect, or this account is unavailable.");

            return View(form);
        }

        var result = await signIn.PasswordSignInAsync(
            user,
            form.Password,
            form.RememberMe,
            lockoutOnFailure: true);

        if (!result.Succeeded)
        {
            ModelState.AddModelError("",
                result.IsLockedOut
                    ? "Too many attempts. Try again in 15 minutes."
                    : "The email or password is incorrect, or this account is unavailable.");

            return View(form);
        }

        if (!string.IsNullOrEmpty(form.ReturnUrl) &&
            Url.IsLocalUrl(form.ReturnUrl))
        {
            return LocalRedirect(form.ReturnUrl);
        }

        if (await users.IsInRoleAsync(user, Roles.Administrator))
            return RedirectToAction("Index", "Admin");

        return RedirectToAction("Index", "Dashboard");
    }

    // FORGOT PASSWORD

    [HttpGet, AllowAnonymous]
    public IActionResult ForgotPassword()
    {
        return View(new ForgotPasswordViewModel());
    }

    [HttpPost, AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(
        ForgotPasswordViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        RequireDatabase();

        var user = await users.FindByEmailAsync(model.Email.Trim());

        // Do not reveal whether an account exists.
        if (user is { IsActive: true })
        {
            try
            {
                var token =
                    await users.GeneratePasswordResetTokenAsync(user);

                var resetLink = Url.Action(
                    nameof(ResetPassword),
                    "Account",
                    new
                    {
                        email = user.Email,
                        token = token
                    },
                    Request.Scheme);

                if (string.IsNullOrWhiteSpace(resetLink))
                    throw new InvalidOperationException(
                        "Could not generate password reset link.");

                var safeLink = HtmlEncoder.Default.Encode(resetLink);

                var emailMessage = $"""
                    <div style="font-family:Arial,sans-serif;line-height:1.7;">
                        <h2>Reset your Campusly password</h2>

                        <p>
                            We received a request to reset your Campusly password.
                        </p>

                        <p>
                            Click the button below to choose a new password.
                        </p>

                        <p>
                            <a href="{safeLink}"
                               style="background:#2563eb;color:white;
                                      padding:12px 20px;text-decoration:none;
                                      border-radius:6px;display:inline-block;">
                                Reset Password
                            </a>
                        </p>

                        <p>
                            If you did not request this, you can ignore this email.
                        </p>
                    </div>
                    """;

                await email.SendEmailAsync(
                    user.Email!,
                    "Reset your Campusly password",
                    emailMessage);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Password reset email could not be sent.");
            }
        }

        TempData["StatusMessage"] =
            "If an account with that email exists, a password reset link has been sent.";

        return RedirectToAction(nameof(ForgotPassword));
    }

    // RESET PASSWORD

    [HttpGet, AllowAnonymous]
    public IActionResult ResetPassword(string? email, string? token)
    {
        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(token))
        {
            TempData["Error"] =
                "This password reset link is invalid or incomplete.";

            return RedirectToAction(nameof(ForgotPassword));
        }

        var model = new ResetPasswordViewModel
        {
            Email = email,
            Token = token
        };

        return View(model);
    }

    [HttpPost, AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(
        ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        RequireDatabase();

        var user = await users.FindByEmailAsync(model.Email.Trim());

        if (user is not { IsActive: true })
        {
            TempData["Error"] =
                "This password reset link is invalid or has expired.";

            return RedirectToAction(nameof(ForgotPassword));
        }

        var result = await users.ResetPasswordAsync(
            user,
            model.Token,
            model.Password);

        if (result.Succeeded)
        {
            TempData["Success"] =
                "Your password has been reset successfully. You can now log in.";

            return RedirectToAction(nameof(Login));
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError("", error.Description);
        }

        return View(model);
    }

    [Authorize, HttpPost]
    public async Task<IActionResult> Logout()
    {
        await signIn.SignOutAsync();

        return RedirectToAction("Index", "Home");
    }

    [Authorize, HttpGet]
    public async Task<IActionResult> Profile()
    {
        var user = (await users.GetUserAsync(User))!;

        var roles = await users.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? "Student";

        var model = new ProfileViewModel
        {
            FullName = user.FullName,
            Email = user.Email!,
            PhoneNumber = user.PhoneNumber,

            University = role == Roles.Student || role == Roles.Organizer
                ? user.University : null,

            Faculty = role == Roles.Student || role == Roles.Organizer
                ? user.Faculty : null,

            Department = role == Roles.Student || role == Roles.Organizer
                ? user.Department : null,

            AcademicYear = role == Roles.Student
                ? user.AcademicYear : null,

            Bio = user.Bio,
            ProfileImagePath = user.ProfileImagePath,
            Role = role,
            RequestedRole = user.RequestedRole,
            ApprovalStatus = user.ApprovalStatus
        };

        if (role == Roles.Student)
        {
            model.RegisteredEvents = await db.Registrations
                .CountAsync(r => r.StudentId == user.Id &&
                                 r.Status == RegistrationStatus.Registered);

            model.AttendedEvents = await db.Registrations
                .CountAsync(r => r.StudentId == user.Id &&
                                 r.Status == RegistrationStatus.Attended);

            model.UpcomingEvents = await db.Registrations
                .CountAsync(r => r.StudentId == user.Id &&
                                 r.Status == RegistrationStatus.Registered &&
                                 r.Event.Status == EventStatus.Published &&
                                 r.Event.StartDate > DateTime.UtcNow);
        }

        return View(model);
    }

    [Authorize, HttpPost]
    public async Task<IActionResult> Profile(ProfileViewModel form)
    {
        var user = (await users.GetUserAsync(User))!;

        var roles = await users.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? "Student";

        // Never trust role, approval status, or email values submitted by the browser.
        form.Email = user.Email!;
        form.Role = role;
        form.RequestedRole = user.RequestedRole;
        form.ApprovalStatus = user.ApprovalStatus;
        form.ProfileImagePath = user.ProfileImagePath;

        if (!ModelState.IsValid)
            return View(form);

        user.FullName = form.FullName.Trim();
        user.PhoneNumber = form.PhoneNumber?.Trim();
        user.Bio = form.Bio?.Trim();

        // Only update academic information for eligible roles.
        if (role == Roles.Student || role == Roles.Organizer)
        {
            user.University = form.University?.Trim();
            user.Faculty = form.Faculty?.Trim();
            user.Department = form.Department?.Trim();
        }

        if (role == Roles.Student)
            user.AcademicYear = form.AcademicYear?.Trim();

        string? previousImagePath = null;
        if (form.ProfileImage != null)
        {
            var imagePath =
                await SaveProfileImageAsync(form.ProfileImage);

            if (imagePath == null)
            {
                ModelState.AddModelError(
                    nameof(form.ProfileImage),
                    "Please upload a valid JPG, PNG, or WEBP image (maximum 2 MB).");

                return View(form);
            }

            previousImagePath = user.ProfileImagePath;
            user.ProfileImagePath = imagePath;
            form.ProfileImagePath = imagePath;
        }

        var result = await users.UpdateAsync(user);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(form);
        }

        if (!string.IsNullOrWhiteSpace(previousImagePath))
        {
            await TryDeleteOldProfileImageAsync(previousImagePath, user.Id);
        }

        TempData["Success"] = "Your profile has been updated.";

        return RedirectToAction(nameof(Profile));
    }

    [Authorize, HttpPost]
    public async Task<IActionResult> RemoveProfileImage()
    {
        var user = await users.GetUserAsync(User);
        if (user is null) return Challenge();

        if (string.IsNullOrWhiteSpace(user.ProfileImagePath))
        {
            TempData["Error"] = "You do not have a custom profile picture to remove.";
            return RedirectToAction(nameof(Profile));
        }

        var oldImagePath = user.ProfileImagePath;
        user.ProfileImagePath = null;

        var result = await users.UpdateAsync(user);
        if (!result.Succeeded)
        {
            TempData["Error"] = "Could not remove your profile picture. Please try again.";
            return RedirectToAction(nameof(Profile));
        }

        await TryDeleteOldProfileImageAsync(oldImagePath, user.Id);

        TempData["Success"] = "Your profile picture has been removed.";
        return RedirectToAction(nameof(Profile));
    }

    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        Response.StatusCode = 403;
        return View();
    }

    private async Task<string?> SaveProfileImageAsync(IFormFile image)
    {
        const long maxFileSize = 2 * 1024 * 1024;

        if (image.Length == 0 || image.Length > maxFileSize)
            return null;

        var extension =
            Path.GetExtension(image.FileName).ToLowerInvariant();

        var allowedExtensions =
            new[] { ".jpg", ".jpeg", ".png", ".webp" };

        if (!allowedExtensions.Contains(extension))
            return null;

        // Check the actual file signature, not just its extension.
        await using var input = image.OpenReadStream();

        var header = new byte[12];

        var bytesRead =
            await input.ReadAsync(header.AsMemory(0, header.Length));

        var isJpeg = bytesRead >= 3 &&
                     header[0] == 0xFF &&
                     header[1] == 0xD8 &&
                     header[2] == 0xFF;

        var isPng = bytesRead >= 8 &&
                    header.Take(8).SequenceEqual(
                        new byte[]
                        {
                            0x89, 0x50, 0x4E, 0x47,
                            0x0D, 0x0A, 0x1A, 0x0A
                        });

        var isWebp = bytesRead >= 12 &&
                     header.Take(4).SequenceEqual("RIFF"u8.ToArray()) &&
                     header.Skip(8).Take(4).SequenceEqual("WEBP"u8.ToArray());

        if ((extension is ".jpg" or ".jpeg") && !isJpeg ||
            extension == ".png" && !isPng ||
            extension == ".webp" && !isWebp)
        {
            return null;
        }

        var webRoot = environment.WebRootPath
                      ?? Path.Combine(environment.ContentRootPath, "wwwroot");

        var folder = Path.Combine(webRoot, "uploads", "profiles");

        Directory.CreateDirectory(folder);

        var fileName = $"{Guid.NewGuid():N}{extension}";
        var filePath = Path.Combine(folder, fileName);

        await using var output =
            new FileStream(filePath, FileMode.CreateNew);

        await image.CopyToAsync(output);

        return $"/uploads/profiles/{fileName}";
    }

    private async Task TryDeleteOldProfileImageAsync(string? imagePath, string currentUserId)
    {
        if (string.IsNullOrWhiteSpace(imagePath))
            return;

        const string prefix = "/uploads/profiles/";
        if (!imagePath.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            return;

        var fileName = Path.GetFileName(imagePath);
        if (string.IsNullOrWhiteSpace(fileName))
            return;

        // Never delete a file if another account references the same path.
        var stillReferenced = await db.Users
            .AsNoTracking()
            .AnyAsync(u => u.Id != currentUserId && u.ProfileImagePath == imagePath);

        if (stillReferenced)
            return;

        var webRoot = environment.WebRootPath
                      ?? Path.Combine(environment.ContentRootPath, "wwwroot");
        var folder = Path.GetFullPath(Path.Combine(webRoot, "uploads", "profiles"));
        var fullPath = Path.GetFullPath(Path.Combine(folder, fileName));

        if (!fullPath.StartsWith(folder + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            return;

        try
        {
            if (System.IO.File.Exists(fullPath))
                System.IO.File.Delete(fullPath);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Could not delete old profile image at {Path}", fullPath);
        }
    }

    private void RequireDatabase()
    {
        if (!configuration.IsConfigured)
            throw new DatabaseUnavailableException();
    }
}
