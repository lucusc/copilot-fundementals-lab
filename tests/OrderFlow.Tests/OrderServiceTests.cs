using OrderFlow.Core.Models;
using OrderFlow.Core.Repositories;
using OrderFlow.Core.Services;

namespace OrderFlow.Tests;

public class OrderServiceTests
{
    private readonly InMemoryOrderRepository _repository = new();
    private readonly OrderService _service;

    public OrderServiceTests()
    {
        _service = new OrderService(_repository, new DiscountCalculator());
    }

    [Fact]
    public void CreateOrder_WithValidRequest_ReturnsPendingOrderWithCalculatedMoney()
    {
        // Arrange
        var request = new CreateOrderRequest(
            "learner@example.test",
            CustomerTier.Silver,
            [new CreateOrderLineRequest("Notebook", 2, 12.50m)]);

        // Act
        var order = _service.CreateOrder(request);

        // Assert
        Assert.NotEqual(Guid.Empty, order.Id);
        Assert.Equal("learner@example.test", order.CustomerEmail);
        Assert.Equal(CustomerTier.Silver, order.CustomerTier);
        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.Equal(25.00m, order.Subtotal);
        Assert.Equal(1.25m, order.DiscountAmount);
        Assert.Equal(23.75m, order.Total);
        var line = Assert.Single(order.Lines);
        Assert.Equal(new OrderLine("Notebook", 2, 12.50m), line);
    }

    [Fact]
    public void CreateOrder_StoresOrderSoItCanBeRead()
    {
        // Arrange
        var request = new CreateOrderRequest(
            "learner@example.test",
            CustomerTier.Gold,
            [new CreateOrderLineRequest("Desk lamp", 1, 39.99m)]);

        // Act
        var created = _service.CreateOrder(request);

        // Assert
        Assert.Same(created, _service.GetOrder(created.Id));
        Assert.Contains(created, _service.GetOrders());
    }

    [Fact]
    public void CreateOrder_TrimsCustomerEmailAndProductNames()
    {
        // Arrange
        var request = new CreateOrderRequest(
            "  learner@example.test  ",
            CustomerTier.Standard,
            [new CreateOrderLineRequest("  Stapler ", 1, 14.75m)]);

        // Act
        var order = _service.CreateOrder(request);

        // Assert
        Assert.Equal("learner@example.test", order.CustomerEmail);
        Assert.Equal("Stapler", Assert.Single(order.Lines).ProductName);
    }

    [Fact]
    public void CreateOrder_AssignsDifferentIdsToEachOrder()
    {
        // Arrange
        var request = new CreateOrderRequest(
            "learner@example.test",
            CustomerTier.Standard,
            [new CreateOrderLineRequest("Gel pen", 3, 3.25m)]);

        // Act
        var first = _service.CreateOrder(request);
        var second = _service.CreateOrder(request);

        // Assert
        Assert.NotEqual(first.Id, second.Id);
        Assert.Equal(2, _service.GetOrders().Count);
    }

    [Fact]
    public void GetOrder_WithUnknownId_ReturnsNull()
    {
        // Act
        var order = _service.GetOrder(Guid.NewGuid());

        // Assert
        Assert.Null(order);
    }
}
