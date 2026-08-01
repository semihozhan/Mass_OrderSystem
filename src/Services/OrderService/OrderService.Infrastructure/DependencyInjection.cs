using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrderService.Application.Abstractions.Messaging;
using OrderService.Domain.Abstractions;
using OrderService.Domain.Orders.Repositories;
using OrderService.Infrastructure.Messaging;
using OrderService.Infrastructure.Persistence;
using OrderService.Infrastructure.Persistence.Repositories;

namespace OrderService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        string connectionString =
            configuration.GetConnectionString("OrderDatabase")
            ?? throw new InvalidOperationException(
                "Connection string 'OrderDatabase' was not found.");

        services.AddDbContext<OrderDbContext>(options =>
        {
            options.UseNpgsql(connectionString);
        });

        services.AddScoped<IUnitOfWork>(
            serviceProvider =>
                serviceProvider.GetRequiredService<OrderDbContext>());

        services.AddScoped<IOrderRepository, OrderRepository>();

        services.AddScoped<
            IIntegrationEventPublisher,
            MassTransitIntegrationEventPublisher>();

        services.AddMassTransit(configurator =>
        {
            configurator.AddEntityFrameworkOutbox<OrderDbContext>(
                outbox =>
                {
                    outbox.UsePostgres();

                    outbox.UseBusOutbox();

                    outbox.QueryDelay =
                        TimeSpan.FromSeconds(1);

                    outbox.DuplicateDetectionWindow =
                        TimeSpan.FromMinutes(30);
                });

            configurator.UsingRabbitMq(
                (context, rabbitMq) =>
                {
                    string host =
                        configuration[
                            "MessageBroker:Host"]
                        ?? throw new InvalidOperationException(
                            "MessageBroker:Host was not found.");

                    string virtualHost =
                        configuration[
                            "MessageBroker:VirtualHost"]
                        ?? "/";

                    string username =
                        configuration[
                            "MessageBroker:Username"]
                        ?? throw new InvalidOperationException(
                            "MessageBroker:Username was not found.");

                    string password =
                        configuration[
                            "MessageBroker:Password"]
                        ?? throw new InvalidOperationException(
                            "MessageBroker:Password was not found.");

                    rabbitMq.Host(
                        host,
                        virtualHost,
                        hostConfigurator =>
                        {
                            hostConfigurator.Username(username);
                            hostConfigurator.Password(password);
                        });

                    rabbitMq.ConfigureEndpoints(context);
                });
        });

        return services;
    }
}