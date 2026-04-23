namespace B2B.Application.Orders.Commands.DTOs;

public sealed record OrderLineItem(Guid ProductId, int Quantity);