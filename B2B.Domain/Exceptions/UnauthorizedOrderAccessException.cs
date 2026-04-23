namespace B2B.Domain.Exceptions;

public sealed class UnauthorizedOrderAccessException(Guid orderId) : DomainException($"Access to order '{orderId}' is denied for the current user.")
{
}