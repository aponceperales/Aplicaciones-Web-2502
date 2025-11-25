using KgToLbConverter.Context.Application.Commands;
using KgToLbConverter.Context.Domain.Model.Entities;
using KgToLbConverter.Context.Domain.Repositories;
using KgToLbConverter.Context.Domain.Services;

namespace KgToLbConverter.Context.Application.Services;

public class ConversionCommandService : IConversionCommandService
{
    private readonly IConversionOperationRepository _repository;
    private readonly IConversionCalculator _calculator;

    public ConversionCommandService(
        IConversionOperationRepository repository,
        IConversionCalculator calculator)
    {
        _repository = repository;
        _calculator = calculator;
    }

    public async Task<ConversionOperation> HandleAsync(CreateConversionOperationCommand command)
    {
        var pounds = _calculator.ConvertKgToPounds(command.Kilograms);

        var operation = new ConversionOperation(command.Kilograms, pounds);
        await _repository.AddAsync(operation);

        return operation;
    }

    public async Task HandleAsync(DeleteConversionOperationCommand command)
    {
        var existing = await _repository.FindByIdAsync(command.OperationId);
        if (existing is null)
            throw new KeyNotFoundException("Conversion operation not found.");

        await _repository.DeleteAsync(existing);
    }
}