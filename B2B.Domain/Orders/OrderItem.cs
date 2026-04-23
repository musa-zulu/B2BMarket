using B2B.Domain.Common;

namespace B2B.Domain.Orders;

public sealed class OrderItem : Entity<Guid>
{
    public Guid OrderId { get; private set; }
    public Guid ProductId { get; private set; }
    public int Quantity { get; private set; }

    public Money UnitPrice { get; private set; } = default!;

    public Money LineTotal => UnitPrice.Multiply(Quantity);

    private OrderItem() { }

    private OrderItem(Guid id, Guid orderId, Guid productId, int quantity, Money unitPrice)
        : base(id)
    {
        OrderId = orderId;
        ProductId = productId;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    internal static OrderItem Create(Guid orderId, Guid productId, int quantity, Money unitPrice)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Order item quantity must be positive.");
        if (unitPrice.Amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(unitPrice), "Unit price must be positive.");

        return new(Guid.NewGuid(), orderId, productId, quantity, unitPrice);
    }
}