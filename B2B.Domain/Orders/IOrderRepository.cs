namespace B2B.Domain.Orders;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Order>> GetByCustomerRefAsync(string customerRef, CancellationToken ct = default);
    Task AddAsync(Order order, CancellationToken cancellationToken = default);
}
