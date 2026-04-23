namespace B2B.Application.Orders.Commands.DTOs;

public sealed record OrderDto(
    Guid Id,
    string CustomerRef,
    DateTime CreatedAt,
    IReadOnlyList<OrderItemDto> Items,
    decimal OrderTotal);