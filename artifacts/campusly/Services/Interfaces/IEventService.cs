using Campusly.Models;
using Campusly.ViewModels;

namespace Campusly.Services.Interfaces;

public interface IEventService
{
    Task<OperationResult> CreateAsync(EventFormViewModel form, string organizerId, bool submitForReview = false);
    Task<OperationResult> UpdateAsync(EventFormViewModel form, string actorId, bool isAdmin);
    Task<OperationResult> TransitionAsync(int id, EventStatus target, string actorId, bool isAdmin);
    Task<OperationResult> DeleteAsync(int id, string actorId, bool isAdmin);
}
