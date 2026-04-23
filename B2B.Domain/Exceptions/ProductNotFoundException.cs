namespace B2B.Domain.Exceptions;

public sealed class ProductNotFoundException(Guid productId) : DomainException($"Product with id '{productId}' was not found.")
{
}