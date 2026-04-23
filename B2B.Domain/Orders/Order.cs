using B2B.Domain.Common;

namespace B2B.Domain.Orders;

public sealed class Order : Entity<Guid>
{
    private readonly List<OrderItem> _items = new();
    public string CustomerRef { get; private set; } = default!;
    public DateTime CreatedDate { get; private set; }

    public IReadOnlyList<OrderItem> Items => _items;

    public Money TotalAmount => _items.Aggregate(Money.Zero, (sum, item) => sum.Add(item.LineTotal));

    private Order() { }

    private Order(Guid id, string customerRef) : base(id)
    {
        CustomerRef = customerRef;
        CreatedDate = DateTime.UtcNow;
    }

    public static Order Create(string customerRef,
        IEnumerable<(Guid ProductId, int Quantity, decimal UnitPrice)> lineItems)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(customerRef, nameof(customerRef));

        var order = new Order(Guid.NewGuid(), customerRef.Trim());

        foreach (var (productId, qty, price) in lineItems)
            order._items.Add(OrderItem.Create(order.Id, productId, qty, Money.Of(price)));

        if (order._items.Count == 0)
            throw new ArgumentException("An order must contain at least one item.", nameof(lineItems));

        return order;
    }
}