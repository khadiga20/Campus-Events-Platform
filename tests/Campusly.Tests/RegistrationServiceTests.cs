using Campusly.Models;
using Campusly.Services;
using Campusly.Services.Interfaces;
using Xunit;
using Campusly.Services.Implementations;
namespace Campusly.Tests;

public class RegistrationServiceTests
{
    private static Event OpenEvent() => new() { Id = 1, OrganizerId = "owner", Capacity = 1, StartDate = DateTime.UtcNow.AddDays(3), EndDate = DateTime.UtcNow.AddDays(3).AddHours(2), Status = EventStatus.Published };

    [Fact]
    public async Task RegistersSuccessfully()
    {
        var item = OpenEvent();
        var result = await new RegistrationService(new StubStore(item)).RegisterAsync(1, "student");
        Assert.True(result.Success);
        Assert.Single(item.Registrations);
        Assert.Equal(0, item.RemainingSeats);
    }

    [Fact]
    public async Task PreventsDuplicateRegistration()
    {
        var item = OpenEvent();
        item.Registrations.Add(new() { StudentId = "student" });
        var result = await new RegistrationService(new StubStore(item)).RegisterAsync(1, "student");
        Assert.False(result.Success);
        Assert.Single(item.Registrations);
    }

    [Fact]
    public async Task RejectsFullEvent()
    {
        var item = OpenEvent();
        item.Registrations.Add(new() { StudentId = "another" });
        Assert.False((await new RegistrationService(new StubStore(item)).RegisterAsync(1, "student")).Success);
    }

    [Theory]
    [InlineData(EventStatus.Cancelled)]
    [InlineData(EventStatus.Draft)]
    [InlineData(EventStatus.PendingApproval)]
    [InlineData(EventStatus.Rejected)]
    [InlineData(EventStatus.Completed)]
    public async Task RejectsUnpublishedEvent(EventStatus status)
    {
        var item = OpenEvent(); item.Status = status;
        Assert.False((await new RegistrationService(new StubStore(item)).RegisterAsync(1, "student")).Success);
        Assert.Empty(item.Registrations);
    }

    [Fact]
    public async Task RejectsEndedEvent()
    {
        var item = OpenEvent(); item.StartDate = DateTime.UtcNow.AddDays(-2); item.EndDate = DateTime.UtcNow.AddDays(-1);
        Assert.False((await new RegistrationService(new StubStore(item)).RegisterAsync(1, "student")).Success);
    }

    [Fact]
    public async Task RejectsAlreadyStartedEvent()
    {
        var item = OpenEvent(); item.StartDate = DateTime.UtcNow.AddMinutes(-1);
        Assert.False((await new RegistrationService(new StubStore(item)).RegisterAsync(1, "student")).Success);
    }

    [Fact]
    public async Task CancelsAndReleasesSeat()
    {
        var item = OpenEvent(); item.Registrations.Add(new() { StudentId = "student" });
        Assert.True((await new RegistrationService(new StubStore(item)).CancelAsync(1, "student")).Success);
        Assert.Equal(RegistrationStatus.Cancelled, item.Registrations.Single().Status);
        Assert.Equal(1, item.RemainingSeats);
    }

    [Fact]
    public async Task PreventsUnauthorizedCancellation()
    {
        var item = OpenEvent(); item.Registrations.Add(new() { StudentId = "owner" });
        Assert.False((await new RegistrationService(new StubStore(item)).CancelAsync(1, "attacker")).Success);
        Assert.Equal(RegistrationStatus.Registered, item.Registrations.Single().Status);
    }

    [Fact]
    public async Task ReactivatesCancelledRegistrationWithoutDuplicateRow()
    {
        var item = OpenEvent(); item.Registrations.Add(new() { StudentId = "student", Status = RegistrationStatus.Cancelled });
        Assert.True((await new RegistrationService(new StubStore(item)).RegisterAsync(1, "student")).Success);
        Assert.Single(item.Registrations);
        Assert.Equal(RegistrationStatus.Registered, item.Registrations.Single().Status);
    }

    [Fact]
    public async Task RejectsMissingEvent()
    {
        Assert.False((await new RegistrationService(new StubStore(null)).RegisterAsync(9, "student")).Success);
    }

    [Fact]
    public async Task PreventsCancellationAfterStart()
    {
        var item = OpenEvent(); item.StartDate = DateTime.UtcNow.AddMinutes(-1); item.Registrations.Add(new() { StudentId = "student" });
        Assert.False((await new RegistrationService(new StubStore(item)).CancelAsync(1, "student")).Success);
    }

    [Fact]
    public async Task PreventsAnotherOrganizerFromMarkingAttendance()
    {
        var item = OpenEvent(); item.StartDate = DateTime.UtcNow.AddMinutes(-1); item.Registrations.Add(new() { Id = 2, StudentId = "student" });
        Assert.False((await new RegistrationService(new StubStore(item)).MarkAttendanceAsync(1, 2, "attacker", false)).Success);
    }

    [Fact]
    public async Task RecordsAttendanceWithoutReleasingSeat()
    {
        var item = OpenEvent(); item.StartDate = DateTime.UtcNow.AddMinutes(-1); item.Registrations.Add(new() { Id = 2, StudentId = "student" });
        Assert.True((await new RegistrationService(new StubStore(item)).MarkAttendanceAsync(1, 2, "owner", false)).Success);
        Assert.Equal(0, item.RemainingSeats);
    }
}

internal class StubStore(Event? item) : IRegistrationStore
{
    public Task<OperationResult> WithEventLockAsync(int id, Func<Event?, Task<OperationResult>> action) => action(item);
}
