using OrderFlow.Core.Models;

namespace OrderFlow.Core.Services;

/// <summary>
/// Calculates the subtotal, discount, and total for order lines.
/// The discount amount is rounded once, to two decimal places, with midpoints rounded away from zero.
/// </summary>
public sealed class DiscountCalculator
{
    public DiscountResult Calculate(CustomerTier tier, IReadOnlyCollection<OrderLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);

        if (lines.Any(line => line is null))
        {
            throw new ArgumentException("Order lines cannot contain null entries.", nameof(lines));
        }

        var rate = DiscountRule.ForTier(tier).Rate;
        var subtotal = lines.Sum(line => line.Quantity * line.UnitPrice);
        var discountAmount = decimal.Round(subtotal * rate, 2, MidpointRounding.AwayFromZero);

        return new DiscountResult(subtotal, rate, discountAmount, subtotal - discountAmount);
    }
}
