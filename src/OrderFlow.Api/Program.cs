using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using OrderFlow.Core.Models;
using OrderFlow.Core.Repositories;
using OrderFlow.Core.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));

// Unreadable request bodies (malformed JSON, unknown tier names) become 400 problem responses
// in every environment, whether the API is started by the debugger or from a terminal.
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = true);
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<BadRequestExceptionHandler>();

builder.Services.AddSingleton<DiscountCalculator>();
builder.Services.AddSingleton(services =>
    new InMemoryOrderRepository(SeedData.CreateOrders(services.GetRequiredService<DiscountCalculator>())));
builder.Services.AddSingleton<OrderService>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

app.MapGet("/health", () => TypedResults.Ok(new { status = "ok" }));

app.MapGet("/orders", (OrderService orders) => TypedResults.Ok(orders.GetOrders()));

app.MapGet("/orders/{id:guid}", Results<Ok<Order>, NotFound> (Guid id, OrderService orders) =>
    orders.GetOrder(id) is { } order ? TypedResults.Ok(order) : TypedResults.NotFound());

app.MapPost("/orders", Results<Created<Order>, ValidationProblem> (CreateOrderRequest request, OrderService orders) =>
{
    try
    {
        var order = orders.CreateOrder(request);
        return TypedResults.Created($"/orders/{order.Id}", order);
    }
    catch (OrderValidationException ex)
    {
        return TypedResults.ValidationProblem(ex.Errors.ToDictionary());
    }
});

app.Run();

/// <summary>Turns request-binding failures into a readable problem response instead of a server error.</summary>
internal sealed class BadRequestExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not BadHttpRequestException badRequest)
        {
            return false;
        }

        context.Response.StatusCode = badRequest.StatusCode;
        var problem = new ProblemDetails
        {
            Status = badRequest.StatusCode,
            Title = "The request could not be read.",
            Detail = "Send a JSON body with customerEmail, customerTier (Standard, Silver, or Gold), and lines. "
                + "Each line needs productName, a whole-number quantity, and a numeric unitPrice.",
        };

        if (exception.InnerException is JsonException { Path: { } path })
        {
            problem.Extensions["path"] = path;
        }

        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails = problem,
        });
    }
}
