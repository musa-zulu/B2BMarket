using B2B.Application.Common.Models;
using B2B.Application.Products.Commands.DTOs;
using MediatR;

namespace B2B.Application.Products.Commands.Queries.BrowseProducts;

public sealed record BrowseProductsQuery(
    string? SearchTerm,
    string? Category,
    string SortBy,
    bool Ascending,
    int Page = 1,
    int PageSize = 20) : IRequest<PagedResult<ProductDto>>;