using System.Collections.ObjectModel;

namespace OrderFlow.Core.Models;

/// <summary>
/// A stored order. Instances are immutable: the line collection is copied on construction
/// and exposed read-only, so callers cannot change an order after it has been stored.
/// </summary>
public sealed class Order
{
    public Order(
        Guid id,
        string customerEmail,
        CustomerTier customerTier,
        OrderStatus status,
        IEnumerable<OrderLine> lines,
        decimal subtotal,
        decimal discountAmount,
        decimal total)
    {
        ArgumentNullException.ThrowIfNull(customerEmail);
        ArgumentNullException.ThrowIfNull(lines);

        Id = id;
        CustomerEmail = customerEmail;
        CustomerTier = customerTier;
        Status = status;
        Lines = new ReadOnlyCollection<OrderLine>(lines.ToArray());
        Subtotal = subtotal;
        DiscountAmount = discountAmount;
        Total = total;
    }

    public Guid Id { get; }

    public string CustomerEmail { get; }

    public CustomerTier CustomerTier { get; }

    public OrderStatus Status { get; }

    public IReadOnlyList<OrderLine> Lines { get; }

    public decimal Subtotal { get; }

    public decimal DiscountAmount { get; }

    public decimal Total { get; }
}
