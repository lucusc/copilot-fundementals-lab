using OrderFlow.Core.Models;
using OrderFlow.Core.Services;

namespace OrderFlow.Tests;

// Characterization tests: they record what the legacy engine does today, including quirks,
// so analysis and future refactoring can be checked against real behavior.
public class LegacyPricingEngineTests
{
    private readonly LegacyPricingEngine _engine = new();

    [Fact]
    public void StandardOrderBelowFreeShipping_AddsShippingAndNorthTax()
    {
        OrderLine[] lines = [new("Notebook", 2, 12.50m), new("Gel pen", 3, 3.25m)];

        var quote = _engine.CalculateQuote(CustomerTier.Standard, lines, "NORTH", express: false);

        Assert.Equal(43.21m, quote);
    }

    [Fact]
    public void GoldExpressOrderInWest_TaxesShipping()
    {
        OrderLine[] lines = [new("Monitor stand", 1, 54.00m)];

        var quote = _engine.CalculateQuote(CustomerTier.Gold, lines, "WEST", express: true);

        Assert.Equal(62.79m, quote);
    }

    [Fact]
    public void SilverOrderOver500InSouth_UsesHigherDiscountAndNoTax()
    {
        OrderLine[] lines = [new("Monitor stand", 10, 54.00m)];

        var quote = _engine.CalculateQuote(CustomerTier.Silver, lines, "SOUTH", express: false);

        Assert.Equal(502.20m, quote);
    }

    [Fact]
    public void GoldOrderWithMoreThan20Items_UsesElevenPercentDiscount()
    {
        OrderLine[] lines = [new("Gel pen", 21, 3.25m)];

        var quote = _engine.CalculateQuote(CustomerTier.Gold, lines, "SOUTH", express: false);

        Assert.Equal(60.74m, quote);
    }

    [Fact]
    public void LowercaseRegionCode_FallsBackToDefaultTaxRate()
    {
        OrderLine[] lines = [new("Notebook", 2, 12.50m), new("Gel pen", 3, 3.25m)];

        var quote = _engine.CalculateQuote(CustomerTier.Standard, lines, "north", express: false);

        Assert.Equal(42.69m, quote);
    }

    [Fact]
    public void FinalRounding_UsesBankersRounding()
    {
        // 75.30 plus 5% default-region tax is 79.065; rounding half to even gives 79.06, not 79.07.
        OrderLine[] lines = [new("Monitor stand", 1, 75.30m)];

        var quote = _engine.CalculateQuote(CustomerTier.Standard, lines, "EAST", express: false);

        Assert.Equal(79.06m, quote);
    }
}
