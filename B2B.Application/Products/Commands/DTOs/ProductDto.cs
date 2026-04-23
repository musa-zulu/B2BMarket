namespace B2B.Application.Products.Commands.DTOs;

public sealed record ProductDto(
    Guid Id,
    string Name,
    string Sku,
    decimal UnitPrice,
    int AvailableQuantity,
    string? Category);
