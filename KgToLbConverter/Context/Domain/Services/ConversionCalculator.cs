namespace KgToLbConverter.Context.Domain.Services;

public class ConversionCalculator : IConversionCalculator
{
    private const decimal KgToLbFactor = 2.20462m;

    public decimal ConvertKgToPounds(decimal? kilograms)
    {
        if (!kilograms.HasValue)
            throw new ArgumentNullException(nameof(kilograms), "Kilograms value is required.");

        if (kilograms.Value < 0)
            throw new ArgumentOutOfRangeException(nameof(kilograms),
                "Kilograms must be a non-negative number.");

        return kilograms.Value * KgToLbFactor;
    }
}