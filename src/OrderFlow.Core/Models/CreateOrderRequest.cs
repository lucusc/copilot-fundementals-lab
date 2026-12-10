namespace OrderFlow.Core.Models;

/// <summary>
/// Input for creating an order. Callers cannot supply an ID, status, or money totals:
/// the service assigns the ID, starts every order as Pending, and calculates the money.
/// Reference-type and tier properties are nullable so missing JSON fields can be reported as validation errors.
/// </summary>
public sealed record CreateOrderRequest(
    string? CustomerEmail,
    CustomerTier? CustomerTier,
    IReadOnlyList<CreateOrderLineRequest?>? Lines);

/// <summary>Input for one order line.</summary>
public sealed record CreateOrderLineRequest(string? ProductName, int Quantity, decimal UnitPrice);
