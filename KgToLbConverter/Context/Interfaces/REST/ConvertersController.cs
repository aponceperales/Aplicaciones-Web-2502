using KgToLbConverter.Context.Application.Commands;
using KgToLbConverter.Context.Application.Queries;
using KgToLbConverter.Context.Application.Services;
using KgToLbConverter.Context.Interfaces.REST.Resources;
using Microsoft.AspNetCore.Mvc;

namespace KgToLbConverter.Context.Interfaces.REST;

[ApiController]
[Route("convert")]
public class ConvertersController : ControllerBase
{
     private readonly IConversionCommandService _commandService;
    private readonly IConversionQueryService _queryService;

    public ConvertersController(
        IConversionCommandService commandService,
        IConversionQueryService queryService)
    {
        _commandService = commandService;
        _queryService = queryService;
    }

    /// <summary>
    /// Crea una nueva operación de conversión kg -> lb.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> ConvertAsync([FromBody] ConvertRequestResource request)
    {
        try
        {
            var command = new CreateConversionOperationCommand
            {
                Kilograms = request.Kilograms
            };

            var op = await _commandService.HandleAsync(command);

            var response = new ConvertResponseResource
            {
                OperationId = op.Id,
                Kilograms = op.Kilograms,
                Pounds = op.Pounds,
                CreatedAt = op.CreatedAt
            };

            return Ok(response);
        }
        catch (ArgumentNullException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Lista todas las operaciones de conversión realizadas.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
    {
        var query = new GetAllConversionOperationQuery();
        var operations = await _queryService.HandleAsync(query);

        var result = operations.Select(op => new ConvertResponseResource
        {
            OperationId = op.Id,
            Kilograms = op.Kilograms,
            Pounds = op.Pounds,
            CreatedAt = op.CreatedAt
        });

        return Ok(result);
    }

  
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteAsync(Guid id)
    {
        try
        {
            var command = new DeleteConversionOperationCommand
            {
                OperationId = id
            };

            await _commandService.HandleAsync(command);

            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = "Conversion operation not found." });
        }
    }
}