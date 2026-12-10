namespace OrderFlow.Core.Models;

/// <summary>The baseline discount rate for a customer tier. Rates are fractions: 0.05m means 5%.</summary>
public sealed record DiscountRule(CustomerTier Tier, decimal Rate)
{
    public static DiscountRule ForTier(CustomerTier tier) => tier switch
    {
        CustomerTier.Standard => new DiscountRule(tier, 0.00m),
        CustomerTier.Silver => new DiscountRule(tier, 0.05m),
        CustomerTier.Gold => new DiscountRule(tier, 0.10m),
        _ => throw new ArgumentOutOfRangeException(nameof(tier), tier, "Unknown customer tier."),
    };
}
