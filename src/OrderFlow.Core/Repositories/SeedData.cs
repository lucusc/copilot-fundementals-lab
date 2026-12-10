using OrderFlow.Core.Models;
using OrderFlow.Core.Services;

namespace OrderFlow.Core.Repositories;

/// <summary>
/// Six deterministic, synthetic sample orders covering every customer tier and order status.
/// Money values are calculated with the supplied <see cref="DiscountCalculator"/> when the store is created.
/// </summary>
public static class SeedData
{
    public static readonly Guid StandardPendingOrderId = Guid.Parse("10000000-0000-0000-0000-000000000001");
    public static readonly Guid SilverProcessingOrderId = Guid.Parse("10000000-0000-0000-0000-000000000002");
    public static readonly Guid GoldCompletedOrderId = Guid.Parse("10000000-0000-0000-0000-000000000003");
    public static readonly Guid StandardCancelledOrderId = Guid.Parse("10000000-0000-0000-0000-000000000004");
    public static readonly Guid SilverCompletedOrderId = Guid.Parse("10000000-0000-0000-0000-000000000005");
    public static readonly Guid GoldPendingOrderId = Guid.Parse("10000000-0000-0000-0000-000000000006");

    public static IReadOnlyList<Order> CreateOrders(DiscountCalculator calculator)
    {
        ArgumentNullException.ThrowIfNull(calculator);

        return
        [
            Create(calculator, StandardPendingOrderId, "alex@example.test", CustomerTier.Standard, OrderStatus.Pending,
                new OrderLine("Notebook", 2, 12.50m),
                new OrderLine("Gel pen", 3, 3.25m)),
            Create(calculator, SilverProcessingOrderId, "blake@example.test", CustomerTier.Silver, OrderStatus.Processing,
                new OrderLine("Desk lamp", 1, 39.99m),
                new OrderLine("USB-C cable", 2, 9.99m)),
            Create(calculator, GoldCompletedOrderId, "casey@example.test", CustomerTier.Gold, OrderStatus.Completed,
                new OrderLine("Monitor stand", 1, 54.00m),
                new OrderLine("Notebook", 4, 12.50m),
                new OrderLine("Gel pen", 7, 3.25m)),
            Create(calculator, StandardCancelledOrderId, "devon@example.test", CustomerTier.Standard, OrderStatus.Cancelled,
                new OrderLine("Stapler", 1, 14.75m)),
            Create(calculator, SilverCompletedOrderId, "emery@example.test", CustomerTier.Silver, OrderStatus.Completed,
                new OrderLine("Sticky notes", 6, 4.10m),
                new OrderLine("Whiteboard markers", 4, 7.49m)),
            Create(calculator, GoldPendingOrderId, "finley@example.test", CustomerTier.Gold, OrderStatus.Pending,
                new OrderLine("Desk lamp", 2, 39.99m)),
        ];
    }

    private static Order Create(
        DiscountCalculator calculator,
        Guid id,
        string customerEmail,
        CustomerTier tier,
        OrderStatus status,
        params OrderLine[] lines)
    {
        var pricing = calculator.Calculate(tier, lines);
        return new Order(id, customerEmail, tier, status, lines, pricing.Subtotal, pricing.DiscountAmount, pricing.Total);
    }
}
