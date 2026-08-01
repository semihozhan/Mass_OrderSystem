using MediatR;
using OrderService.Application.Abstractions.Messaging;
using OrderService.Domain.Abstractions;
using OrderService.Domain.Orders;
using OrderService.Domain.Orders.Repositories;
using OrderSystem.Contracts.Orders.Events;

namespace OrderService.Application.Orders.CreateOrder;

internal sealed class CreateOrderCommandHandler(
    IOrderRepository orderRepository,
    IIntegrationEventPublisher integrationEventPublisher,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateOrderCommand, CreateOrderResult>
{
    public async Task<CreateOrderResult> Handle(
        CreateOrderCommand request,
        CancellationToken cancellationToken)
    {
        DateTime createdAtUtc = DateTime.UtcNow;

        Order order = Order.Create(
            request.CustomerId,
            request.Currency,
            createdAtUtc);

        foreach (CreateOrderItemCommand item in request.Items)
        {
            order.AddItem(
                item.ProductId,
                item.ProductName,
                item.UnitPrice,
                item.Quantity);
        }

        order.Submit();

        await orderRepository.AddAsync(
            order,
            cancellationToken);

        OrderCreatedIntegrationEvent integrationEvent = new()
        {
            EventId = Guid.NewGuid(),
            OrderId = order.Id,
            CustomerId = order.CustomerId,
            TotalAmount = order.TotalAmount,
            Currency = order.Currency,
            CreatedAtUtc = order.CreatedAtUtc
        };

        /*
         * UseBusOutbox aktif olduğu için bu çağrı mesajı hemen RabbitMQ'ya
         * göndermez. Mesaj aynı DbContext kapsamındaki outbox'a yazılır.
         */
        await integrationEventPublisher.PublishAsync(
            integrationEvent,
            cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new CreateOrderResult(
            order.Id,
            order.CustomerId,
            order.TotalAmount,
            order.Currency,
            order.Status.ToString(),
            order.CreatedAtUtc);
    }
}