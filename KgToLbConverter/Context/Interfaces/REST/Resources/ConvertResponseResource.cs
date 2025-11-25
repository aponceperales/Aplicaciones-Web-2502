using System;

namespace KgToLbConverter.Context.Interfaces.REST.Resources;

public class ConvertResponseResource
{
    public Guid OperationId { get; set; }
    public decimal Kilograms { get; set; }
    public decimal Pounds { get; set; }
    public DateTime CreatedAt { get; set; }
}