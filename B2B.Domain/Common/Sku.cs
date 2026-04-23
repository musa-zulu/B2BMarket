
using B2B.Domain.Exceptions;

namespace B2B.Domain.Common;

public sealed class Sku : ValueObject
{
    public string Value { get; }

    private Sku(string value) => Value = value;

    public static Sku Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidProductDataException("SKU cannot be empty or whitespace.");

        var normalised = value.Trim().ToUpperInvariant();

        if (normalised.Length > 50)
            throw new InvalidProductDataException(
                $"SKU cannot exceed 50 characters. Received length: {normalised.Length}.");

        return new Sku(normalised);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;
}
