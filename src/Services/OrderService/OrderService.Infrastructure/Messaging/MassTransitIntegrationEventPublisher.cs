using MassTransit;
using OrderService.Application.Abstractions.Messaging;

namespace OrderService.Infrastructure.Messaging;

internal sealed class MassTransitIntegrationEventPublisher(
    IPublishEndpoint publishEndpoint)
    : IIntegrationEventPublisher
{
    public Task PublishAsync<T>(
        T message,
        CancellationToken cancellationToken = default)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(message);

        return publishEndpoint.Publish(
            message,
            cancellationToken);
    }
}