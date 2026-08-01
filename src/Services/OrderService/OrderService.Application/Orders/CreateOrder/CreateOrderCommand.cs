using MediatR;

namespace OrderService.Application.Orders.CreateOrder;

public sealed record CreateOrderCommand(
    Guid CustomerId,
    string Currency,
    IReadOnlyCollection<CreateOrderItemCommand> Items)
    : IRequest<CreateOrderResult>;

public sealed record CreateOrderItemCommand(
    Guid ProductId,
    string ProductName,
    decimal UnitPrice,
    int Quantity);