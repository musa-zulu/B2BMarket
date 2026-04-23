namespace B2B.Domain.Exceptions;

public sealed class InsufficientStockException(Guid productId, string productName, int requested, int available) 
    : DomainException($"Insufficient stock for product '{productName}' (id: {productId}). " +
               $"Requested: {requested}, Available: {available}.")
{
}