namespace B2B.Domain.Exceptions;

public sealed class OrderNotFoundException(Guid id) : DomainException($"Order with ID '{id}' was not found.")
{
}