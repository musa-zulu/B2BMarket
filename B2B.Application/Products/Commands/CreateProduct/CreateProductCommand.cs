using MediatR;

namespace B2B.Application.Products.Commands.CreateProduct;

public sealed record CreateProductCommand(
    string Name,
    string Sku,
    decimal UnitPrice,
    int AvailableQuantity,
    string? Category) : IRequest<Guid>;
