using OrderFlow.Core.Models;
using OrderFlow.Core.Services;

namespace OrderFlow.Tests;

public class DiscountCalculatorTests
{
    private readonly DiscountCalculator _calculator = new();

    [Theory]
    [InlineData(CustomerTier.Standard, 0.00, 0.00, 25.00)]
    [InlineData(CustomerTier.Silver, 0.05, 1.25, 23.75)]
    [InlineData(CustomerTier.Gold, 0.10, 2.50, 22.50)]
    public void Calculate_AppliesTierRate(CustomerTier tier, decimal expectedRate, decimal expectedDiscount, decimal expectedTotal)
    {
        // Arrange
        OrderLine[] lines = [new("Notebook", 2, 12.50m)];

        // Act
        var result = _calculator.Calculate(tier, lines);

        // Assert
        Assert.Equal(25.00m, result.Subtotal);
        Assert.Equal(expectedRate, result.DiscountRate);
        Assert.Equal(expectedDiscount, result.DiscountAmount);
        Assert.Equal(expectedTotal, result.Total);
    }

    [Fact]
    public void Calculate_SumsEveryLine()
    {
        // Arrange
        OrderLine[] lines =
        [
            new("Desk lamp", 1, 39.99m),
            new("USB-C cable", 2, 9.99m),
        ];

        // Act
        var result = _calculator.Calculate(CustomerTier.Standard, lines);

        // Assert
        Assert.Equal(59.97m, result.Subtotal);
        Assert.Equal(59.97m, result.Total);
    }

    [Fact]
    public void Calculate_RoundsDiscountMidpointAwayFromZero()
    {
        // Arrange: 5% of 12.50 is 0.625, which banker's rounding would make 0.62.
        OrderLine[] lines = [new("Notebook", 1, 12.50m)];

        // Act
        var result = _calculator.Calculate(CustomerTier.Silver, lines);

        // Assert
        Assert.Equal(0.63m, result.DiscountAmount);
        Assert.Equal(11.87m, result.Total);
    }

    [Fact]
    public void Calculate_WithNoLines_ReturnsZeroAmounts()
    {
        // Arrange
        OrderLine[] lines = [];

        // Act
        var result = _calculator.Calculate(CustomerTier.Gold, lines);

        // Assert
        Assert.Equal(0m, result.Subtotal);
        Assert.Equal(0m, result.DiscountAmount);
        Assert.Equal(0m, result.Total);
    }

    [Fact]
    public void Calculate_WithNullLines_ThrowsArgumentNullException()
    {
        // Act
        var exception = Assert.Throws<ArgumentNullException>(() => _calculator.Calculate(CustomerTier.Silver, null!));

        // Assert
        Assert.Equal("lines", exception.ParamName);
    }

    [Fact]
    public void Calculate_WithNullLineEntry_ThrowsArgumentException()
    {
        // Arrange
        OrderLine[] lines = [new("Notebook", 1, 12.50m), null!];

        // Act
        var exception = Assert.Throws<ArgumentException>(() => _calculator.Calculate(CustomerTier.Silver, lines));

        // Assert
        Assert.Equal("lines", exception.ParamName);
    }
}
