using B2B.Application.Products.Commands.DTOs;
using MediatR;

namespace B2B.Application.Products.Commands.Queries.GetProductById;

public sealed record GetProductByIdQuery(Guid ProductId) : IRequest<ProductDto>;
