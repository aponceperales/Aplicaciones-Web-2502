using KgToLbConverter.Context.Application.Queries;
using KgToLbConverter.Context.Domain.Model.Entities;
using KgToLbConverter.Context.Domain.Repositories;

namespace KgToLbConverter.Context.Application.Services;

public class ConversionQueryService : IConversionQueryService
{
    private readonly IConversionOperationRepository _repository;

    public ConversionQueryService(IConversionOperationRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyCollection<ConversionOperation>> HandleAsync(GetAllConversionOperationQuery query)
    {
        return await _repository.ListAsync();
    }
}