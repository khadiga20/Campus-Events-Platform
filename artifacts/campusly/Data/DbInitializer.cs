using Campusly.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Campusly.Data;

public class DbInitializer(AppDbContext db, UserManager<ApplicationUser> users, RoleManager<IdentityRole> roles, IConfiguration configuration)
{
    public async Task SeedAsync()
    {
        var password = configuration["Seed:Password"];
        if (string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException("Set Seed:Password in local .NET User Secrets (Visual Studio: Manage User Secrets) or appsettings.Development.json before seeding. Use at least 10 characters, uppercase, lowercase, a digit, and a symbol. No cloud secret is required.");
        await using var transaction = await db.Database.BeginTransactionAsync();
        foreach (var role in new[] { Roles.Administrator, Roles.Organizer, Roles.Student })
            if (!await roles.RoleExistsAsync(role)) Ensure(await roles.CreateAsync(new IdentityRole(role)));
        await User("admin@campusly.example", "Campus Administrator", Roles.Administrator, password);
        var organizer1 = await User("tech@campusly.example", "Campus Tech Society", Roles.Organizer, password);
        var organizer2 = await User("community@campusly.example", "Student Activities Union", Roles.Organizer, password);
        var students = new List<ApplicationUser>();
        for (var i = 1; i <= 4; i++) students.Add(await User($"student{i}@campusly.example", $"Demo Student {i}", Roles.Student, password));
        var names = new[] { "Technology", "Arts & Culture", "Sports & Wellness", "Career & Growth", "Community", "Academic" };
        foreach (var name in names)
            if (!await db.Categories.AnyAsync(c => c.Name == name))
                db.Categories.Add(new Category { Name = name, Description = $"Explore campus {name.ToLowerInvariant()} events and experiences." });
        await db.SaveChangesAsync();
        var categories = await db.Categories.ToDictionaryAsync(c => c.Name);
        var samples = new (string Title, string Category, string Venue, string Image)[]
        {
            ("Build Your First .NET App", "Technology", "Innovation Lab · Building A", "workshop.jpg"),
            ("Campus Sounds: Live Music Night", "Arts & Culture", "Open-air Amphitheatre", "community.jpg"),
            ("The Future of AI: Student Summit", "Technology", "Main Conference Hall", "conference.jpg"),
            ("Run Together: Campus 5K", "Sports & Wellness", "University Sports Track", "sports.jpg"),
            ("Design Thinking, Real Problems", "Academic", "Creative Studio · Room 204", "workshop.jpg"),
            ("Your Career Starts Here", "Career & Growth", "Student Centre", "conference.jpg"),
            ("Photography Walk: A New Perspective", "Arts & Culture", "Library Courtyard", "hero.jpg"),
            ("Meet Your Community", "Community", "Central Campus Lawn", "community.jpg"),
            ("Startup Pitch Challenge", "Career & Growth", "Entrepreneurship Hub", "conference.jpg"),
            ("Study Together: Algorithms", "Academic", "Library · Study Room 3", "workshop.jpg"),
            ("Basketball Open Court", "Sports & Wellness", "Indoor Sports Complex", "sports.jpg"),
            ("A Greener Campus", "Community", "Botanical Garden", "hero.jpg")
        };
        for (var i = 0; i < samples.Length; i++)
        {
            var sample = samples[i];
            if (await db.Events.AnyAsync(e => e.Title == sample.Title)) continue;
            var start = DateTime.UtcNow.Date.AddDays(i == 11 ? -7 : i + 5).AddHours(10 + i % 6);
            var item = new Event
            {
                Title = sample.Title,
                ShortDescription = $"Meet like-minded students and explore something new at {sample.Title}.",
                Description = $"Make room for your next campus experience. {sample.Title} brings students together for hands-on learning, real conversations, and a chance to connect beyond the classroom.\n\nNo prior experience is required. Bring your curiosity and your student ID. Our student organizers will welcome you, introduce the session, and help everyone get involved.\n\nArrive 15 minutes early. All event times shown on Campusly are UTC.",
                CategoryId = categories[sample.Category].Id, Venue = sample.Venue, ImagePath = "/images/" + sample.Image,
                StartDate = start, EndDate = start.AddHours(2), Capacity = 30 + i * 10,
                OrganizerId = i % 2 == 0 ? organizer1.Id : organizer2.Id,
                Status = i switch { 8 => EventStatus.PendingApproval, 9 => EventStatus.Draft, 10 => EventStatus.Cancelled, 11 => EventStatus.Completed, _ => EventStatus.Published }
            };
            if (item.Status == EventStatus.Published)
                foreach (var student in students.Take(i % 4 + 1)) item.Registrations.Add(new EventRegistration { StudentId = student.Id });
            db.Events.Add(item);
        }
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    private async Task<ApplicationUser> User(string email, string name, string role, string password)
    {
        var user = await users.FindByEmailAsync(email);
        if (user is null)
        {
            user = new ApplicationUser
            {
                Email = email,
                UserName = email,
                FullName = name,
                EmailConfirmed = true,
                RequestedRole = role,
                ApprovalStatus = role == Roles.Organizer ? OrganizerApprovalStatus.Approved : OrganizerApprovalStatus.NotRequired
            };
            Ensure(await users.CreateAsync(user, password));
        }
        if (!await users.IsInRoleAsync(user, role)) Ensure(await users.AddToRoleAsync(user, role));
        return user;
    }
    private static void Ensure(IdentityResult result)
    {
        if (!result.Succeeded) throw new InvalidOperationException(string.Join(" ", result.Errors.Select(e => e.Description)));
    }
}
