using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using OrderFlow.Core.Repositories;

namespace OrderFlow.Tests;

// Each test starts its own in-process API, so orders created by one test never leak into another.
public sealed class OrdersApiTests : IDisposable
{
    private const string ValidOrderJson = """
        {
          "customerEmail": "learner@example.test",
          "customerTier": "Silver",
          "lines": [ { "productName": "Notebook", "quantity": 2, "unitPrice": 12.50 } ]
        }
        """;

    private readonly WebApplicationFactory<Program> _factory = new();
    private readonly HttpClient _client;

    public OrdersApiTests()
    {
        _client = _factory.CreateClient();
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    [Fact]
    public async Task Health_ReturnsOk()
    {
        var response = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var body = await ReadJsonAsync(response);
        Assert.Equal("ok", body.RootElement.GetProperty("status").GetString());
    }

    [Fact]
    public async Task ListOrders_ReturnsSixSeedOrdersWithReadableEnums()
    {
        var response = await _client.GetAsync("/orders");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var body = await ReadJsonAsync(response);
        var orders = body.RootElement.EnumerateArray().ToArray();
        Assert.Equal(6, orders.Length);
        Assert.Equal(SeedData.StandardPendingOrderId, orders[0].GetProperty("id").GetGuid());
        Assert.Equal("Standard", orders[0].GetProperty("customerTier").GetString());
        Assert.Equal("Pending", orders[0].GetProperty("status").GetString());
    }

    [Fact]
    public async Task GetOrder_WithSeedId_ReturnsOrder()
    {
        var response = await _client.GetAsync($"/orders/{SeedData.GoldCompletedOrderId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var body = await ReadJsonAsync(response);
        Assert.Equal(SeedData.GoldCompletedOrderId, body.RootElement.GetProperty("id").GetGuid());
        Assert.Equal("Gold", body.RootElement.GetProperty("customerTier").GetString());
        Assert.Equal(3, body.RootElement.GetProperty("lines").GetArrayLength());
        Assert.Equal(126.75m, body.RootElement.GetProperty("subtotal").GetDecimal());
    }

    [Theory]
    [InlineData("/orders/00000000-0000-0000-0000-000000000000")]
    [InlineData("/orders/not-a-guid")]
    public async Task GetOrder_WithUnknownOrInvalidId_ReturnsNotFound(string path)
    {
        var response = await _client.GetAsync(path);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateOrder_ReturnsCreatedOrderAndLocation()
    {
        var response = await PostJsonAsync(ValidOrderJson);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        using var body = await ReadJsonAsync(response);
        var id = body.RootElement.GetProperty("id").GetGuid();
        Assert.Equal($"/orders/{id}", response.Headers.Location?.OriginalString);
        Assert.Equal("Pending", body.RootElement.GetProperty("status").GetString());
        Assert.Equal(25.00m, body.RootElement.GetProperty("subtotal").GetDecimal());
        Assert.Equal(1.25m, body.RootElement.GetProperty("discountAmount").GetDecimal());
        Assert.Equal(23.75m, body.RootElement.GetProperty("total").GetDecimal());
    }

    [Fact]
    public async Task CreateOrder_ThenGetLocation_ReturnsSameOrder()
    {
        var created = await PostJsonAsync(ValidOrderJson);

        var response = await _client.GetAsync(created.Headers.Location);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var createdBody = await ReadJsonAsync(created);
        using var fetchedBody = await ReadJsonAsync(response);
        Assert.Equal(
            createdBody.RootElement.GetProperty("id").GetGuid(),
            fetchedBody.RootElement.GetProperty("id").GetGuid());
    }

    [Fact]
    public async Task CreateOrder_IgnoresCallerSuppliedStatusAndTotals()
    {
        var response = await PostJsonAsync("""
            {
              "customerEmail": "learner@example.test",
              "customerTier": "Standard",
              "status": "Completed",
              "total": 1.00,
              "lines": [ { "productName": "Stapler", "quantity": 1, "unitPrice": 14.75 } ]
            }
            """);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        using var body = await ReadJsonAsync(response);
        Assert.Equal("Pending", body.RootElement.GetProperty("status").GetString());
        Assert.Equal(14.75m, body.RootElement.GetProperty("total").GetDecimal());
    }

    [Fact]
    public async Task CreateOrder_WithNoLines_ReturnsValidationProblem()
    {
        var response = await PostJsonAsync("""
            { "customerEmail": "learner@example.test", "customerTier": "Silver", "lines": [] }
            """);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        using var body = await ReadJsonAsync(response);
        Assert.True(body.RootElement.GetProperty("errors").TryGetProperty("lines", out _));
    }

    [Fact]
    public async Task CreateOrder_WithInvalidFields_ReportsEachField()
    {
        var response = await PostJsonAsync("""
            {
              "customerEmail": " ",
              "lines": [ { "productName": "", "quantity": 1, "unitPrice": -1.00 },
                         { "productName": "Gel pen", "quantity": 1, "unitPrice": 3.255 } ]
            }
            """);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var body = await ReadJsonAsync(response);
        var errors = body.RootElement.GetProperty("errors");
        Assert.Equal(
            ["customerEmail", "customerTier", "lines[0].productName", "lines[0].unitPrice", "lines[1].unitPrice"],
            errors.EnumerateObject().Select(error => error.Name).Order(StringComparer.Ordinal));
    }

    [Theory]
    [InlineData("""{ "customerEmail": "learner@example.test", "customerTier": "Platinum", "lines": [] }""")]
    [InlineData("""{ "customerEmail": "learner@example.test", "customerTier": 1, "lines": [] }""")]
    [InlineData("""{ "customerEmail": "learner@example.test", """)]
    public async Task CreateOrder_WithUnreadableBody_ReturnsBadRequestProblem(string json)
    {
        var response = await PostJsonAsync(json);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task CreatedOrders_AreNotSharedBetweenApiInstances()
    {
        await PostJsonAsync(ValidOrderJson);
        using var otherFactory = new WebApplicationFactory<Program>();
        using var otherClient = otherFactory.CreateClient();

        var orders = await otherClient.GetFromJsonAsync<JsonElement>("/orders");

        Assert.Equal(6, orders.GetArrayLength());
    }

    private Task<HttpResponseMessage> PostJsonAsync(string json) =>
        _client.PostAsync("/orders", new StringContent(json, Encoding.UTF8, "application/json"));

    private static async Task<JsonDocument> ReadJsonAsync(HttpResponseMessage response) =>
        JsonDocument.Parse(await response.Content.ReadAsStringAsync());
}
