using Campusly.Models;

namespace Campusly.Services.Interfaces;

public interface IRegistrationStore
{
    Task<OperationResult> WithEventLockAsync(int eventId, Func<Event?, Task<OperationResult>> action);
}
