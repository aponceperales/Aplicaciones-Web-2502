using KgToLbConverter.Context.Domain.Services;
using Xunit;

namespace KgToLbConverter.Tests.Conversion;

public class ConversionCalculatorTests
{
    private readonly ConversionCalculator _calculator = new();

    [Theory]
    [InlineData(1.0, 2.20462)]
    [InlineData(5.5, 5.5 * 2.20462)]
    [InlineData(0.0, 0.0)]
    public void ConvertKgToPounds_ValidValues_ReturnExpected(decimal kg, double expected)
    {
        // Act
        var result = _calculator.ConvertKgToPounds(kg);

        // Assert (precision 5 para tolerar pequeñas diferencias)
        var expectedDecimal = (decimal)expected;
        Assert.Equal(expectedDecimal, result, precision: 5);
    }

    [Fact]
    public void ConvertKgToPounds_NegativeValue_ThrowsArgumentOutOfRange()
    {
        decimal kg = -1m;
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _calculator.ConvertKgToPounds(kg));
    }

    [Fact]
    public void ConvertKgToPounds_NullValue_ThrowsArgumentNull()
    {
        decimal? kg = null;
        Assert.Throws<ArgumentNullException>(() =>
            _calculator.ConvertKgToPounds(kg));
    }
}