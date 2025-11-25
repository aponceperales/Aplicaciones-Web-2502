namespace KgToLbConverter.Context.Domain.Services;

public interface IConversionCalculator
{
    decimal ConvertKgToPounds(decimal? kilograms);
}