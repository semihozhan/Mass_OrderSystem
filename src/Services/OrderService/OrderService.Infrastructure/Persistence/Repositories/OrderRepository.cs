using Microsoft.EntityFrameworkCore;
using OrderService.Domain.Orders;
using OrderService.Domain.Orders.Repositories;

namespace OrderService.Infrastructure.Persistence.Repositories;

internal sealed class OrderRepository(
    OrderDbContext dbContext)
    : IOrderRepository
{
    public async Task AddAsync(
        Order order,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(order);

        await dbContext.Orders.AddAsync(
            order,
            cancellationToken);
    }

    public Task<Order?> GetByIdAsync(
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        return dbContext.Orders
            .Include(order => order.Items)
            .FirstOrDefaultAsync(
                order => order.Id == orderId,
                cancellationToken);
    }

    public Task<bool> ExistsAsync(
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        return dbContext.Orders.AnyAsync(
            order => order.Id == orderId,
            cancellationToken);
    }
}