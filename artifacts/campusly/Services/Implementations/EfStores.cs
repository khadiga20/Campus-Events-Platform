using System.Data;
using Campusly.Data;
using Campusly.Models;
using Campusly.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Campusly.Services.Implementations;

// All capacity-changing operations lock the SAME parent event row first.
// This serializes writers across app processes, not just within one server.
public class EfRegistrationStore(AppDbContext db, DatabaseConfiguration configuration) : IRegistrationStore
{
    public async Task<OperationResult> WithEventLockAsync(int eventId, Func<Event?, Task<OperationResult>> action)
    {
        if (!configuration.IsConfigured) throw new DatabaseUnavailableException();
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var item = await db.Events.FromSqlInterpolated($"SELECT * FROM [Events] WITH (UPDLOCK, HOLDLOCK) WHERE [Id] = {eventId}").SingleOrDefaultAsync();
        if (item != null) await db.Entry(item).Collection(e => e.Registrations).LoadAsync();
        var result = await action(item);
        if (result.Success)
        {
            await db.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        return result;
    }
}

public class EfEventRepository(AppDbContext db, IRegistrationStore store) : IEventRepository
{
    public Task<bool> CategoryActiveAsync(int categoryId) => db.Categories.AnyAsync(c => c.Id == categoryId && c.IsActive);
    public async Task AddAsync(Event item) { db.Events.Add(item); await db.SaveChangesAsync(); }
    public Task<OperationResult> MutateAsync(int id, Func<Event?, Task<OperationResult>> action) => store.WithEventLockAsync(id, action);
    public void Remove(Event item) => db.Events.Remove(item);
}
