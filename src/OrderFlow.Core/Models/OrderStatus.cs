namespace OrderFlow.Core.Models;

/// <summary>Order lifecycle status. New orders always start as <see cref="Pending"/>.</summary>
public enum OrderStatus
{
    Pending,
    Processing,
    Completed,
    Cancelled,
}
