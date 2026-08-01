using OrderService.Domain.Abstractions;
using OrderService.Domain.Shared;

namespace OrderService.Domain.Orders;

public sealed class OrderItem : BaseEntity
{
    private OrderItem()
    {
    }

    private OrderItem(
    Guid id,
    Guid orderId,
    Guid productId,
    string productName,
    decimal unitPrice,
    int quantity)
    : base(id)
    {
        if (orderId == Guid.Empty)
        {
            throw new DomainException(
                "Order id cannot be empty.");
        }

        OrderId = orderId;

        SetProduct(productId, productName);
        SetPrice(unitPrice);
        SetQuantity(quantity);
    }



    public Guid OrderId { get; private set; }

    public Guid ProductId { get; private set; }

    public string ProductName { get; private set; } = null!;

    public decimal UnitPrice { get; private set; }

    public int Quantity { get; private set; }

    public decimal TotalPrice => UnitPrice * Quantity;

    internal static OrderItem Create(
    Guid orderId,
    Guid productId,
    string productName,
    decimal unitPrice,
    int quantity)
    {
        return new OrderItem(
            Guid.NewGuid(),
            orderId,
            productId,
            productName,
            unitPrice,
            quantity);
    }

    private void SetProduct(
        Guid productId,
        string productName)
    {
        if (productId == Guid.Empty)
        {
            throw new DomainException(
                "Product id cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(productName))
        {
            throw new DomainException(
                "Product name cannot be empty.");
        }

        ProductId = productId;
        ProductName = productName.Trim();
    }

    private void SetPrice(decimal unitPrice)
    {
        if (unitPrice <= 0)
        {
            throw new DomainException(
                "Unit price must be greater than zero.");
        }

        UnitPrice = unitPrice;
    }

    private void SetQuantity(int quantity)
    {
        if (quantity <= 0)
        {
            throw new DomainException(
                "Quantity must be greater than zero.");
        }

        Quantity = quantity;
    }
}