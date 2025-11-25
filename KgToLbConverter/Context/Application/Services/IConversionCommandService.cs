using KgToLbConverter.Context.Domain.Model.Entities;

namespace KgToLbConverter.Context.Application.Services;

public interface IConversionCommandService
{
    Task<ConversionOperation> HandleAsync(Commands.CreateConversionOperationCommand command);
    Task HandleAsync(Commands.DeleteConversionOperationCommand command);
}