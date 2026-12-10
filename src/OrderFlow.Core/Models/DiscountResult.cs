namespace OrderFlow.Core.Models;

/// <summary>Money calculated for a set of order lines.</summary>
/// <param name="Subtotal">Sum of quantity multiplied by unit price for every line.</param>
/// <param name="DiscountRate">Applied discount rate as a fraction (0.05m means 5%).</param>
/// <param name="DiscountAmount">Subtotal multiplied by the rate, rounded once to two decimal places.</param>
/// <param name="Total">Subtotal minus the discount amount.</param>
public sealed record DiscountResult(decimal Subtotal, decimal DiscountRate, decimal DiscountAmount, decimal Total);
