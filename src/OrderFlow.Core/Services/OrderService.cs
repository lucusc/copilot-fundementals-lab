using OrderFlow.Core.Models;
using OrderFlow.Core.Repositories;

namespace OrderFlow.Core.Services;

/// <summary>Creates and reads orders.</summary>
public sealed class OrderService(InMemoryOrderRepository repository, DiscountCalculator calculator)
{
    public IReadOnlyList<Order> GetOrders() => repository.GetAll();

    public Order? GetOrder(Guid id) => repository.GetById(id);

    /// <summary>Validates the request, calculates its money, and stores it as a new Pending order.</summary>
    /// <exception cref="OrderValidationException">The request breaks a business rule.</exception>
    public Order CreateOrder(CreateOrderRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var errors = Validate(request);
        if (errors.Count > 0)
        {
            throw new OrderValidationException(errors);
        }

        var tier = request.CustomerTier!.Value;
        var lines = request.Lines!
            .Select(line => new OrderLine(line!.ProductName!.Trim(), line.Quantity, line.UnitPrice))
            .ToArray();
        var pricing = calculator.Calculate(tier, lines);

        var order = new Order(
            Guid.NewGuid(),
            request.CustomerEmail!.Trim(),
            tier,
            OrderStatus.Pending,
            lines,
            pricing.Subtotal,
            pricing.DiscountAmount,
            pricing.Total);

        return repository.Add(order);
    }

    private static Dictionary<string, string[]> Validate(CreateOrderRequest request)
    {
        var errors = new Dictionary<string, List<string>>();

        void AddError(string field, string message)
        {
            if (!errors.TryGetValue(field, out var messages))
            {
                errors[field] = messages = [];
            }

            messages.Add(message);
        }

        if (string.IsNullOrWhiteSpace(request.CustomerEmail))
        {
            AddError("customerEmail", "Customer email is required.");
        }

        if (request.CustomerTier is null)
        {
            AddError("customerTier", "Customer tier is required.");
        }
        else if (!Enum.IsDefined(request.CustomerTier.Value))
        {
            AddError("customerTier", "Customer tier must be Standard, Silver, or Gold.");
        }

        if (request.Lines is null || request.Lines.Count == 0)
        {
            AddError("lines", "An order must contain at least one line.");
        }
        else
        {
            for (var i = 0; i < request.Lines.Count; i++)
            {
                var line = request.Lines[i];
                var path = $"lines[{i}]";

                if (line is null)
                {
                    AddError(path, "Order line is required.");
                    continue;
                }

                if (string.IsNullOrWhiteSpace(line.ProductName))
                {
                    AddError($"{path}.productName", "Product name is required.");
                }

                if (line.UnitPrice < 0)
                {
                    AddError($"{path}.unitPrice", "Unit price cannot be negative.");
                }
                else if (decimal.Round(line.UnitPrice, 2) != line.UnitPrice)
                {
                    AddError($"{path}.unitPrice", "Unit price can have at most two decimal places.");
                }
            }
        }

        return errors.ToDictionary(pair => pair.Key, pair => pair.Value.ToArray());
    }
}
