namespace B2B.Application.Orders.Commands.DTOs;

public sealed record OrderItemDto(Guid ProductId, int Quantity, decimal UnitPrice, decimal LineTotal);