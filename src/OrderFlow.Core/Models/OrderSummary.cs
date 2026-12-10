namespace OrderFlow.Core.Models;

// Reserved response shapes for the Lab 4 summary endpoint.
// The starter does not calculate or return these yet; Lab 4 adds that behavior.

/// <summary>Aggregate totals across orders, with one entry per customer tier.</summary>
public sealed record OrderSummary(
    int OrderCount,
    decimal Subtotal,
    decimal DiscountAmount,
    decimal Total,
    IReadOnlyList<TierSummary> Tiers);

/// <summary>Aggregate totals for the orders of one customer tier.</summary>
public sealed record TierSummary(
    CustomerTier Tier,
    int OrderCount,
    decimal Subtotal,
    decimal DiscountAmount,
    decimal Total);
