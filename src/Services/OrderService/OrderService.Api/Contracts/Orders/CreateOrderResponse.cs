namespace OrderService.Api.Contracts.Orders;

public sealed record CreateOrderResponse(
    Guid OrderId,
    Guid CustomerId,
    decimal TotalAmount,
    string Currency,
    string Status,
    DateTime CreatedAtUtc);