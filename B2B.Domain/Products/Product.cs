using B2B.Domain.Common;
using B2B.Domain.Exceptions;

namespace B2B.Domain.Products;

public sealed class Product : Entity<Guid>
{
    public string Name { get; private set; } = default!;
    public Sku Sku { get; private set; } = default!;
    public Money UnitPrice { get; private set; } = default!;
    public int AvailableQuantity { get; private set; }
    public string? Category { get; private set; }

    public byte[] RowVersion { get; private set; } = default!;

    private Product() { }

    private Product(
        Guid id,
        string name,
        Sku sku,
        Money unitPrice,
        int availableQuantity,
        string? category) : base(id)
    {
        Name = name;
        Sku = sku;
        UnitPrice = unitPrice;
        AvailableQuantity = availableQuantity;
        Category = category;
    }

    public static Product Create(
        string name,
        string sku,
        decimal unitPrice,
        int availableQuantity,
        string? category = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidProductDataException("Product name cannot be empty or whitespace.");

        if (availableQuantity < 0)
            throw new InvalidProductDataException(
                $"Available quantity cannot be negative. Received: {availableQuantity}.");

        if (string.IsNullOrWhiteSpace(sku))
            throw new InvalidProductDataException("SKU is required.");

        if (unitPrice <= 0)
            throw new InvalidProductDataException("Unit price must be greater than zero.");

        return new Product(
            id: Guid.NewGuid(),
            name: name.Trim(),
            sku: Sku.Of(sku),
            unitPrice: Money.Of(unitPrice),
            availableQuantity: availableQuantity,
            category: category?.Trim());
    }

    public void DeductStock(int quantity)
    {
        if (quantity <= 0)
            throw new InvalidProductDataException(
                $"Quantity to deduct must be greater than zero. Received: {quantity}.");

        if (AvailableQuantity < quantity)
            throw new InsufficientStockException(Id, Name, quantity, AvailableQuantity);

        AvailableQuantity -= quantity;
    }

    public void RestoreStock(int quantity)
    {
        if (quantity <= 0)
            throw new InvalidProductDataException(
                $"Quantity to restore must be greater than zero. Received: {quantity}.");

        AvailableQuantity += quantity;
    }

    public void UpdatePrice(decimal newPrice) =>
        UnitPrice = Money.Of(newPrice);
}