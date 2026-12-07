using Campusly.Data;
using Campusly.Models;
using Campusly.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Campusly.Services.Implementations;
namespace Campusly.Tests;

public class SqlServerFactAttribute : FactAttribute
{
    public SqlServerFactAttribute()
    {
        if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("CAMPUSLY_TEST_SQLSERVER")))
            Skip = "Set CAMPUSLY_TEST_SQLSERVER securely to a dedicated migrated SQL Server test database. Never use production.";
    }
}

public class SqlServerConcurrencyTests
{
    [SqlServerFact]
    public async Task ParallelRegistrationsCannotExceedCapacity()
    {
        var connection = Environment.GetEnvironmentVariable("CAMPUSLY_TEST_SQLSERVER")!;
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection).Options;
        var prefix = "concurrency-" + Guid.NewGuid().ToString("N");
        var organizer = new ApplicationUser { Id = prefix + "-org", UserName = prefix + "-org", FullName = "Test Organizer" };
        var students = Enumerable.Range(0, 8).Select(i => new ApplicationUser { Id = prefix + "-" + i, UserName = prefix + "-" + i, FullName = "Test Student" }).ToList();
        var category = new Category { Name = prefix };
        var item = new Event { Title = "Concurrency test", Category = category, Organizer = organizer, StartDate = DateTime.UtcNow.AddDays(3), EndDate = DateTime.UtcNow.AddDays(3).AddHours(1), Capacity = 1, Status = EventStatus.Published };
        await using var setup = new AppDbContext(options);
        setup.Users.AddRange(students);
        setup.Events.Add(item);
        await setup.SaveChangesAsync();
        try
        {
            var results = await Task.WhenAll(students.Select(async student =>
            {
                await using var db = new AppDbContext(options);
                return await new RegistrationService(new EfRegistrationStore(db, new(true))).RegisterAsync(item.Id, student.Id);
            }));
            Assert.Single(results.Where(r => r.Success));
            Assert.Equal(1, await setup.Registrations.CountAsync(r => r.EventId == item.Id && r.Status == RegistrationStatus.Registered));
        }
        finally
        {
            await setup.Registrations.Where(r => r.EventId == item.Id).ExecuteDeleteAsync();
            await setup.Events.Where(e => e.Id == item.Id).ExecuteDeleteAsync();
            await setup.Categories.Where(c => c.Id == category.Id).ExecuteDeleteAsync();
            await setup.Users.Where(u => u.Id.StartsWith(prefix)).ExecuteDeleteAsync();
        }
    }
}
