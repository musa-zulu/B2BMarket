namespace B2B.Domain.Exceptions;

public sealed class InvalidOrderDataException(string message) : DomainException(message)
{
}
