using OrderFlow.Core.Models;

namespace OrderFlow.Core.Repositories;

/// <summary>
/// Thread-safe in-memory order store. Orders are immutable, and every read returns a snapshot,
/// so concurrent API requests never observe a partially updated collection.
/// Data lives only for the lifetime of the instance: restarting the API restores the seed orders.
/// </summary>
public sealed class InMemoryOrderRepository
{
    private readonly Lock _gate = new();
    private readonly List<Order> _orders = [];
    private readonly Dictionary<Guid, Order> _ordersById = [];

    public InMemoryOrderRepository()
    {
    }

    public InMemoryOrderRepository(IEnumerable<Order> seedOrders)
    {
        ArgumentNullException.ThrowIfNull(seedOrders);

        foreach (var order in seedOrders)
        {
            Add(order);
        }
    }

    /// <summary>Returns all orders in insertion order: seed orders first, then created orders.</summary>
    public IReadOnlyList<Order> GetAll()
    {
        lock (_gate)
        {
            return _orders.ToArray();
        }
    }

    public Order? GetById(Guid id)
    {
        lock (_gate)
        {
            return _ordersById.GetValueOrDefault(id);
        }
    }

    public Order Add(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);

        lock (_gate)
        {
            if (!_ordersById.TryAdd(order.Id, order))
            {
                throw new InvalidOperationException($"An order with ID {order.Id} already exists.");
            }

            _orders.Add(order);
            return order;
        }
    }
}
