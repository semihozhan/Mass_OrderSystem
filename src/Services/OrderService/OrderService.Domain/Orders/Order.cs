using OrderService.Domain.Abstractions;
using OrderService.Domain.Orders.Enums;
using OrderService.Domain.Orders.Events;
using OrderService.Domain.Shared;

namespace OrderService.Domain.Orders;

public sealed class Order : AggregateRoot
{
    private readonly List<OrderItem> _items = [];

    private Order()
    {
    }

    private Order(
        Guid id,
        Guid customerId,
        string currency,
        DateTime createdAtUtc)
        : base(id)
    {
        if (customerId == Guid.Empty)
        {
            throw new DomainException(
                "Customer id cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(currency))
        {
            throw new DomainException(
                "Currency cannot be empty.");
        }

        CustomerId = customerId;
        Currency = currency.Trim().ToUpperInvariant();
        Status = OrderStatus.Pending;
        CreatedAtUtc = createdAtUtc;
    }

    public Guid CustomerId { get; private set; }

    public OrderStatus Status { get; private set; }

    public string Currency { get; private set; } = null!;

    public decimal TotalAmount { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime? UpdatedAtUtc { get; private set; }

    public IReadOnlyCollection<OrderItem> Items =>
        _items.AsReadOnly();

    public static Order Create(
        Guid customerId,
        string currency,
        DateTime createdAtUtc)
    {
        return new Order(
            Guid.NewGuid(),
            customerId,
            currency,
            createdAtUtc);
    }

    public void AddItem(
        Guid productId,
        string productName,
        decimal unitPrice,
        int quantity)
    {
        EnsureOrderCanBeModified();

        OrderItem? existingItem = _items.FirstOrDefault(
            item => item.ProductId == productId);

        if (existingItem is not null)
        {
            throw new DomainException(
                $"Product '{productId}' already exists in the order.");
        }

        OrderItem orderItem = OrderItem.Create(
        Id,
        productId,
        productName,
        unitPrice,
        quantity);

        _items.Add(orderItem);

        CalculateTotalAmount();
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Submit()
    {
        if (Status != OrderStatus.Pending)
        {
            throw new DomainException(
                $"Only pending orders can be submitted. Current status: {Status}.");
        }

        if (_items.Count == 0)
        {
            throw new DomainException(
                "An order must contain at least one item.");
        }

        Status = OrderStatus.Submitted;
        UpdatedAtUtc = DateTime.UtcNow;

        RaiseDomainEvent(
            new OrderCreatedDomainEvent(
                Id,
                CustomerId,
                TotalAmount,
                Currency,
                DateTime.UtcNow));
    }

    public void MarkAsProcessing()
    {
        if (Status != OrderStatus.Submitted)
        {
            throw new DomainException(
                "Only submitted orders can be marked as processing.");
        }

        Status = OrderStatus.Processing;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Complete()
    {
        if (Status != OrderStatus.Processing)
        {
            throw new DomainException(
                "Only processing orders can be completed.");
        }

        Status = OrderStatus.Completed;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Reject()
    {
        if (Status is OrderStatus.Completed or OrderStatus.Cancelled)
        {
            throw new DomainException(
                $"Order cannot be rejected when its status is {Status}.");
        }

        Status = OrderStatus.Rejected;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (Status is OrderStatus.Completed or OrderStatus.Cancelled)
        {
            throw new DomainException(
                $"Order cannot be cancelled when its status is {Status}.");
        }

        Status = OrderStatus.Cancelled;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    private void CalculateTotalAmount()
    {
        TotalAmount = _items.Sum(item => item.TotalPrice);
    }

    private void EnsureOrderCanBeModified()
    {
        if (Status != OrderStatus.Pending)
        {
            throw new DomainException(
                "Only pending orders can be modified.");
        }
    }
}