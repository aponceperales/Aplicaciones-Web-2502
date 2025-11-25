namespace KgToLbConverter.Context.Domain.Model.Entities;

public class ConversionOperation
{
    public Guid Id { get; private set; }
    public decimal Kilograms { get; private set; }
    public decimal Pounds { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private ConversionOperation() { }

    public ConversionOperation(decimal kilograms, decimal pounds)
    {
        Id = Guid.NewGuid();
        Kilograms = kilograms;
        Pounds = pounds;
        CreatedAt = DateTime.UtcNow;
    }
}