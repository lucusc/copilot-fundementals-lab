namespace OrderFlow.Core.Models;

/// <summary>One product line on an order. Immutable once created.</summary>
public sealed record OrderLine(string ProductName, int Quantity, decimal UnitPrice);
