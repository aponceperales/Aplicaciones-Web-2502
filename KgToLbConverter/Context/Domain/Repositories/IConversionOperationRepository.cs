using KgToLbConverter.Context.Domain.Model.Entities;

namespace KgToLbConverter.Context.Domain.Repositories;

public interface IConversionOperationRepository
{
    Task AddAsync(ConversionOperation operation);
    Task<IReadOnlyCollection<ConversionOperation>> ListAsync();
    Task<ConversionOperation?> FindByIdAsync(Guid id);
    Task DeleteAsync(ConversionOperation operation);
}