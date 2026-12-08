using System.ComponentModel.DataAnnotations;
using Campusly.Models;
using Campusly.Services.Interfaces;
using Campusly.ViewModels;

namespace Campusly.Services.Implementations;

public class EventService(IEventRepository repository) : IEventService
{
    public async Task<OperationResult> CreateAsync(EventFormViewModel form, string organizerId, bool submitForReview = false)
    {
        var error = await ValidateAsync(form);
        if (error != null) return OperationResult.Fail(error);
        var item = new Event
        {
            OrganizerId = organizerId,
            Status = submitForReview ? EventStatus.PendingApproval : EventStatus.Draft
        };
        Copy(form, item);
        await repository.AddAsync(item);
        return OperationResult.Ok(submitForReview
            ? "Event submitted for administrator review. Students can register once it is approved."
            : "Event saved as a draft. Submit it when you're ready for review.");
    }

    public Task<OperationResult> UpdateAsync(EventFormViewModel form, string actorId, bool isAdmin) => repository.MutateAsync(form.Id, async item =>
    {
        if (item is null) return OperationResult.Fail("Event not found.");
        if (!isAdmin && item.OrganizerId != actorId) return OperationResult.Fail("You cannot edit another organizer's event.");
        if (item.Status is EventStatus.Cancelled or EventStatus.Completed || item.StartDate <= DateTime.UtcNow)
            return OperationResult.Fail("Cancelled, completed or started events cannot be edited.");
        if (!isAdmin && item.Status == EventStatus.PendingApproval) return OperationResult.Fail("This event is under review. Please wait for the administrator.");
        var error = await ValidateAsync(form);
        if (error != null) return OperationResult.Fail(error);
        if (form.Capacity < item.Registrations.Count(r => r.Status is RegistrationStatus.Registered or RegistrationStatus.Attended))
            return OperationResult.Fail("Capacity cannot be smaller than the number of active registrations.");
        Copy(form, item);
        if (!isAdmin && item.Status == EventStatus.Published) item.Status = EventStatus.PendingApproval;
        return OperationResult.Ok("Changes saved. Changes to a published event require administrator approval.");
    });

    public Task<OperationResult> TransitionAsync(int id, EventStatus target, string actorId, bool isAdmin) => repository.MutateAsync(id, item =>
    {
        if (item is null) return Result(false, "Event not found.");
        if (!isAdmin && item.OrganizerId != actorId) return Result(false, "You cannot manage another organizer's event.");
        var allowed = target switch
        {
            EventStatus.PendingApproval => item.Status is EventStatus.Draft or EventStatus.Rejected,
            EventStatus.Published => isAdmin && item.Status == EventStatus.PendingApproval,
            EventStatus.Rejected => isAdmin && item.Status == EventStatus.PendingApproval,
            EventStatus.Cancelled => item.Status is EventStatus.Published or EventStatus.PendingApproval or EventStatus.Draft or EventStatus.Rejected,
            EventStatus.Completed => isAdmin && item.Status == EventStatus.Published && item.EndDate <= DateTime.UtcNow,
            _ => false
        };
        if (!allowed) return Result(false, "This status change is not permitted.");
        if (target is EventStatus.PendingApproval or EventStatus.Published && item.StartDate <= DateTime.UtcNow)
            return Result(false, "Past or started events cannot be submitted or published.");
        item.Status = target;
        item.UpdatedAt = DateTime.UtcNow;
        return Result(true, $"Event status updated to {target}.");
    });

    public Task<OperationResult> DeleteAsync(int id, string actorId, bool isAdmin) => repository.MutateAsync(id, item =>
    {
        if (item is null) return Result(false, "Event not found.");
        if (!isAdmin && item.OrganizerId != actorId) return Result(false, "You cannot delete another organizer's event.");
        if (item.Status is not (EventStatus.Draft or EventStatus.Rejected) || item.Registrations.Count > 0)
            return Result(false, "Only drafts or rejected events without registrations can be deleted. Cancel other events to preserve history.");
        repository.Remove(item);
        return Result(true, "Draft deleted.");
    });

    private async Task<string?> ValidateAsync(EventFormViewModel form)
    {
        var results = new List<ValidationResult>();
        if (!Validator.TryValidateObject(form, new ValidationContext(form), results, true)) return results.First().ErrorMessage;
        if (!await repository.CategoryActiveAsync(form.CategoryId)) return "Choose an active category.";
        return null;
    }
    private static Task<OperationResult> Result(bool success, string message) => Task.FromResult(new OperationResult(success, message));
    private static void Copy(EventFormViewModel form, Event item)
    {
        item.Title = form.Title.Trim();
        item.Description = form.Description.Trim();
        item.ShortDescription = form.ShortDescription.Trim();
        item.Venue = form.Venue.Trim();
        item.CategoryId = form.CategoryId;
        item.Capacity = form.Capacity;
        item.StartDate = DateTime.SpecifyKind(form.StartDate, DateTimeKind.Utc);
        item.EndDate = DateTime.SpecifyKind(form.EndDate, DateTimeKind.Utc);
        item.ImagePath = form.ImagePath;
        item.UpdatedAt = DateTime.UtcNow;
    }
}
