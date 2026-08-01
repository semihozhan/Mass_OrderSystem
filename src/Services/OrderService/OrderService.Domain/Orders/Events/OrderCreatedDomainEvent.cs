using OrderService.Domain.Abstractions;

namespace OrderService.Domain.Orders.Events;

public sealed record OrderCreatedDomainEvent(
    Guid OrderId,
    Guid CustomerId,
    decimal TotalAmount,
    string Currency,
    DateTime OccurredAtUtc)
    : IDomainEvent;