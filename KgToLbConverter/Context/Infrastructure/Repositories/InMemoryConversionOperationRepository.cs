using System.Collections.Concurrent;
using KgToLbConverter.Context.Domain.Model.Entities;
using KgToLbConverter.Context.Domain.Repositories;

namespace KgToLbConverter.Context.Infrastructure.Repositories;

public class InMemoryConversionOperationRepository : IConversionOperationRepository
{
    private readonly ConcurrentDictionary<Guid, ConversionOperation> _storage = new();

    public Task AddAsync(ConversionOperation operation)
    {
        _storage[operation.Id] = operation;
        return Task.CompletedTask;
    }

    public Task<IReadOnlyCollection<ConversionOperation>> ListAsync()
    {
        IReadOnlyCollection<ConversionOperation> list = _storage.Values.ToList();
        return Task.FromResult(list);
    }

    public Task<ConversionOperation?> FindByIdAsync(Guid id)
    {
        _storage.TryGetValue(id, out var op);
        return Task.FromResult(op);
    }

    public Task DeleteAsync(ConversionOperation operation)
    {
        _storage.TryRemove(operation.Id, out _);
        return Task.CompletedTask;
    }
}