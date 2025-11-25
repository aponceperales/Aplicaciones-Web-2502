using KgToLbConverter.Context.Domain.Model.Entities;
using KgToLbConverter.Context.Application.Queries;

namespace KgToLbConverter.Context.Application.Services;

public interface IConversionQueryService
{
    Task<IReadOnlyCollection<ConversionOperation>> HandleAsync(GetAllConversionOperationQuery query);
}