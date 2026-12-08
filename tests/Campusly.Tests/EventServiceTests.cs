using Campusly.Models;
using Campusly.Services;
using Campusly.Services.Interfaces;
using Campusly.ViewModels;
using Xunit;
using Campusly.Services.Implementations;
namespace Campusly.Tests;

public class EventServiceTests
{
    private static EventFormViewModel ValidForm() => new()
    {
        Id = 1, Title = "A campus workshop", Description = "Learn something useful in our practical campus workshop.",
        ShortDescription = "A new skill and a new connection.", Venue = "Lab A", Capacity = 10, CategoryId = 1,
        StartDate = DateTime.UtcNow.AddDays(4), EndDate = DateTime.UtcNow.AddDays(4).AddHours(2)
    };

    [Fact]
    public async Task CreatesDraftWithServerAssignedOwner()
    {
        var repository = new FakeEvents();
        Assert.True((await new EventService(repository).CreateAsync(ValidForm(), "organizer")).Success);
        Assert.Equal("organizer", repository.Item!.OrganizerId);
        Assert.Equal(EventStatus.Draft, repository.Item.Status);
    }

    [Fact]
    public async Task CreatesAndSubmitsEventDirectlyForAdminReview()
    {
        var repository = new FakeEvents();
        var result = await new EventService(repository).CreateAsync(ValidForm(), "organizer", submitForReview: true);
        Assert.True(result.Success);
        Assert.Equal("organizer", repository.Item!.OrganizerId);
        Assert.Equal(EventStatus.PendingApproval, repository.Item.Status);
    }

    [Fact]
    public async Task DirectSubmissionRejectsInvalidEventData()
    {
        var form = ValidForm();
        form.EndDate = form.StartDate.AddHours(-1);
        var repository = new FakeEvents();
        var result = await new EventService(repository).CreateAsync(form, "organizer", submitForReview: true);
        Assert.False(result.Success);
        Assert.Null(repository.Item);
    }

    [Fact]
    public async Task RejectsInvalidEventData()
    {
        var form = ValidForm(); form.EndDate = form.StartDate.AddHours(-1);
        var repository = new FakeEvents();
        Assert.False((await new EventService(repository).CreateAsync(form, "organizer")).Success);
        Assert.Null(repository.Item);
    }

    [Fact]
    public async Task RejectsMissingEvent()
    {
        Assert.False((await new EventService(new FakeEvents()).UpdateAsync(ValidForm(), "owner", false)).Success);
    }

    [Fact]
    public async Task PreventsUnauthorizedModification()
    {
        var repository = new FakeEvents { Item = new() { OrganizerId = "owner", StartDate = DateTime.UtcNow.AddDays(3) } };
        Assert.False((await new EventService(repository).UpdateAsync(ValidForm(), "attacker", false)).Success);
    }

    [Fact]
    public async Task PreventsOrganizerApprovingOwnEvent()
    {
        var repository = new FakeEvents { Item = new() { OrganizerId = "owner", Status = EventStatus.PendingApproval, StartDate = DateTime.UtcNow.AddDays(3) } };
        Assert.False((await new EventService(repository).TransitionAsync(1, EventStatus.Published, "owner", false)).Success);
        Assert.Equal(EventStatus.PendingApproval, repository.Item.Status);
    }

    [Fact]
    public async Task AllowsAdminToApprovePendingEvent()
    {
        var repository = new FakeEvents { Item = new() { OrganizerId = "owner", Status = EventStatus.PendingApproval, StartDate = DateTime.UtcNow.AddDays(3) } };
        Assert.True((await new EventService(repository).TransitionAsync(1, EventStatus.Published, "admin", true)).Success);
    }

    [Fact]
    public async Task PublishedEditsRequireFreshApproval()
    {
        var repository = new FakeEvents { Item = new() { OrganizerId = "owner", Status = EventStatus.Published, StartDate = DateTime.UtcNow.AddDays(3) } };
        Assert.True((await new EventService(repository).UpdateAsync(ValidForm(), "owner", false)).Success);
        Assert.Equal(EventStatus.PendingApproval, repository.Item.Status);
    }

    [Fact]
    public async Task RejectsCapacityBelowExistingAttendees()
    {
        var repository = new FakeEvents { Item = new() { OrganizerId = "owner", StartDate = DateTime.UtcNow.AddDays(3), Registrations = [new() { StudentId = "a" }, new() { StudentId = "b" }] } };
        var form = ValidForm(); form.Capacity = 1;
        Assert.False((await new EventService(repository).UpdateAsync(form, "owner", false)).Success);
    }

    [Fact]
    public async Task RejectsInactiveCategory()
    {
        Assert.False((await new EventService(new FakeEvents { CategoryActive = false }).CreateAsync(ValidForm(), "owner")).Success);
    }

    [Fact]
    public async Task PreservesEventsWithRegistrationHistory()
    {
        var repository = new FakeEvents { Item = new() { OrganizerId = "owner", Registrations = [new() { StudentId = "student", Status = RegistrationStatus.Cancelled }] } };
        Assert.False((await new EventService(repository).DeleteAsync(1, "owner", false)).Success);
        Assert.NotNull(repository.Item);
    }

    [Fact]
    public async Task DeletesUnusedDraft()
    {
        var repository = new FakeEvents { Item = new() { OrganizerId = "owner", Status = EventStatus.Draft } };
        Assert.True((await new EventService(repository).DeleteAsync(1, "owner", false)).Success);
        Assert.Null(repository.Item);
    }
}

internal class FakeEvents : IEventRepository
{
    public Event? Item { get; set; }
    public bool CategoryActive { get; set; } = true;
    public Task<bool> CategoryActiveAsync(int id) => Task.FromResult(CategoryActive);
    public Task AddAsync(Event item) { Item = item; return Task.CompletedTask; }
    public Task<OperationResult> MutateAsync(int id, Func<Event?, Task<OperationResult>> action) => action(Item);
    public void Remove(Event item) => Item = null;
}
