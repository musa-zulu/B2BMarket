using B2B.Domain.Exceptions;

namespace B2B.Domain.Common;

public sealed class Money : ValueObject
{
    public decimal Amount { get; }

    private Money(decimal amount) => Amount = amount;

    public static Money Of(decimal amount)
    {
        if (amount < 0)
            throw new InvalidProductDataException(
                $"Monetary amount cannot be negative. Received: {amount}.");

        return new Money(Math.Round(amount, 2, MidpointRounding.AwayFromZero));
    }

    public static Money Zero => new(0m);

    public Money Add(Money other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return new Money(Amount + other.Amount);
    }

    public Money Multiply(int factor)
    {
        if (factor < 0)
            throw new InvalidProductDataException(
                $"Cannot multiply money by a negative factor ({factor}).");

        return new Money(Math.Round(Amount * factor, 2, MidpointRounding.AwayFromZero));
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Amount;
    }

    public override string ToString() => Amount.ToString("F2");
}
