using OrderFlow.Core.Models;
using OrderFlow.Core.Repositories;
using OrderFlow.Core.Services;

namespace OrderFlow.Tests;

public class InMemoryOrderRepositoryTests
{
    private static InMemoryOrderRepository CreateSeededRepository() =>
        new(SeedData.CreateOrders(new DiscountCalculator()));

    private static Order CreateOrder(Guid id) =>
        new(id, "learner@example.test", CustomerTier.Standard, OrderStatus.Pending,
            [new OrderLine("Stapler", 1, 14.75m)], 14.75m, 0m, 14.75m);

    [Fact]
    public void Seed_ContainsSixOrdersInDeterministicOrder()
    {
        // Act
        var orders = CreateSeededRepository().GetAll();

        // Assert
        Assert.Equal(
            [
                SeedData.StandardPendingOrderId,
                SeedData.SilverProcessingOrderId,
                SeedData.GoldCompletedOrderId,
                SeedData.StandardCancelledOrderId,
                SeedData.SilverCompletedOrderId,
                SeedData.GoldPendingOrderId,
            ],
            orders.Select(order => order.Id));
    }

    [Fact]
    public void Seed_CoversEveryTierAndStatus()
    {
        // Act
        var orders = CreateSeededRepository().GetAll();

        // Assert
        Assert.Equal(Enum.GetValues<CustomerTier>(), orders.Select(order => order.CustomerTier).Distinct().Order());
        Assert.Equal(Enum.GetValues<OrderStatus>(), orders.Select(order => order.Status).Distinct().Order());
        Assert.Contains(orders, order => order.Lines.Count > 1);
    }

    [Fact]
    public void Seed_UsesSyntheticEmailAddresses()
    {
        // Act
        var orders = CreateSeededRepository().GetAll();

        // Assert
        Assert.All(orders, order => Assert.EndsWith("@example.test", order.CustomerEmail));
    }

    [Fact]
    public void Seed_MoneyMatchesCalculator()
    {
        // Arrange
        var calculator = new DiscountCalculator();

        // Act
        var orders = CreateSeededRepository().GetAll();

        // Assert
        Assert.All(orders, order =>
        {
            var expected = calculator.Calculate(order.CustomerTier, order.Lines);
            Assert.Equal(expected.Subtotal, order.Subtotal);
            Assert.Equal(expected.DiscountAmount, order.DiscountAmount);
            Assert.Equal(expected.Total, order.Total);
        });
    }

    [Fact]
    public void GetById_ReturnsMatchingOrderOrNull()
    {
        // Arrange
        var repository = CreateSeededRepository();

        // Act
        var found = repository.GetById(SeedData.GoldCompletedOrderId);
        var missing = repository.GetById(Guid.NewGuid());

        // Assert
        Assert.NotNull(found);
        Assert.Equal("casey@example.test", found.CustomerEmail);
        Assert.Null(missing);
    }

    [Fact]
    public void Add_AppendsOrderAfterSeedOrders()
    {
        // Arrange
        var repository = CreateSeededRepository();
        var order = CreateOrder(Guid.NewGuid());

        // Act
        repository.Add(order);

        // Assert
        var orders = repository.GetAll();
        Assert.Equal(7, orders.Count);
        Assert.Same(order, orders[^1]);
    }

    [Fact]
    public void Add_WithDuplicateId_Throws()
    {
        // Arrange
        var repository = CreateSeededRepository();
        var duplicate = CreateOrder(SeedData.StandardPendingOrderId);

        // Act and assert
        Assert.Throws<InvalidOperationException>(() => repository.Add(duplicate));
        Assert.Equal(6, repository.GetAll().Count);
    }

    [Fact]
    public void GetAll_ReturnsSnapshotUnaffectedByLaterAdds()
    {
        // Arrange
        var repository = CreateSeededRepository();
        var snapshot = repository.GetAll();

        // Act
        repository.Add(CreateOrder(Guid.NewGuid()));

        // Assert
        Assert.Equal(6, snapshot.Count);
        Assert.Equal(7, repository.GetAll().Count);
    }

    [Fact]
    public void StoredOrderLines_CannotBeModified()
    {
        // Arrange
        var lines = new List<OrderLine> { new("Notebook", 1, 12.50m) };
        var order = new Order(Guid.NewGuid(), "learner@example.test", CustomerTier.Standard, OrderStatus.Pending,
            lines, 12.50m, 0m, 12.50m);

        // Act
        lines.Add(new OrderLine("Gel pen", 1, 3.25m));

        // Assert
        Assert.Single(order.Lines);
        var asList = Assert.IsAssignableFrom<IList<OrderLine>>(order.Lines);
        Assert.Throws<NotSupportedException>(() => asList.Add(new OrderLine("Gel pen", 1, 3.25m)));
    }

    [Fact]
    public async Task Add_FromManyThreads_KeepsEveryOrder()
    {
        // Arrange
        var repository = new InMemoryOrderRepository();
        var ids = Enumerable.Range(0, 500).Select(_ => Guid.NewGuid()).ToArray();

        // Act
        await Task.WhenAll(ids.Select(id => Task.Run(() => repository.Add(CreateOrder(id)))));

        // Assert
        var stored = repository.GetAll();
        Assert.Equal(ids.Length, stored.Count);
        Assert.Equal(ids.Order(), stored.Select(order => order.Id).Order());
    }

    [Fact]
    public void Instances_DoNotShareData()
    {
        // Arrange
        var first = CreateSeededRepository();
        var second = CreateSeededRepository();

        // Act
        first.Add(CreateOrder(Guid.NewGuid()));

        // Assert
        Assert.Equal(7, first.GetAll().Count);
        Assert.Equal(6, second.GetAll().Count);
    }
}
