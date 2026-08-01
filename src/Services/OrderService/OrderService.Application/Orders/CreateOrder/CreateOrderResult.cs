namespace OrderService.Application.Orders.CreateOrder;

public sealed record CreateOrderResult(
    Guid OrderId,
    Guid CustomerId,
    decimal TotalAmount,
    string Currency,
    string Status,
    DateTime CreatedAtUtc);