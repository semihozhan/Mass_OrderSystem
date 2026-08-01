namespace OrderSystem.Contracts.Orders.Events;

public sealed record OrderCreatedIntegrationEvent
{
    public required Guid EventId { get; init; }

    public required Guid OrderId { get; init; }

    public required Guid CustomerId { get; init; }

    public required decimal TotalAmount { get; init; }

    public required string Currency { get; init; }

    public required DateTime CreatedAtUtc { get; init; }
}