using Campusly.Models;

namespace Campusly.Services.Interfaces;

public interface IEventRepository
{
    Task<bool> CategoryActiveAsync(int categoryId);
    Task AddAsync(Event item);
    Task<OperationResult> MutateAsync(int id, Func<Event?, Task<OperationResult>> action);
    void Remove(Event item);
}
