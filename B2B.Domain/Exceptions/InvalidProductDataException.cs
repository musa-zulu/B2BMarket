namespace B2B.Domain.Exceptions;

public sealed class InvalidProductDataException(string message) : DomainException(message)
{
}
