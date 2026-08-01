namespace OrderService.Domain.Orders.Repositories;

public interface IOrderRepository
{
    Task AddAsync(
        Order order,
        CancellationToken cancellationToken = default);

    Task<Order?> GetByIdAsync(
        Guid orderId,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(
        Guid orderId,
        CancellationToken cancellationToken = default);
}