using B2B.Domain.Orders;
using Microsoft.EntityFrameworkCore;

namespace B2B.Infrastructure.Persistence.Repositories;

public sealed class OrderRepository(AppDbContext context) : IOrderRepository
{
    public async Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await context.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id, ct);

    public async Task<List<Order>> GetByCustomerRefAsync(string customerRef, CancellationToken ct = default)
    {
        var orders = await context.Orders
            .Include(o => o.Items)
            .Where(o => o.CustomerRef == customerRef)
            .OrderByDescending(o => o.CreatedDate)
            .ToListAsync(ct);

        return orders;
    }

    public async Task AddAsync(Order order, CancellationToken ct = default)
    {
        await context.Orders.AddAsync(order, ct);
        await context.SaveChangesAsync(ct);
    }
}