using B2B.Application.Common.Constants;
using B2B.Application.Common.Interfaces;
using B2B.Application.Common.Models;
using B2B.Application.Products.Commands.DTOs;
using B2B.Domain.Products;
using MediatR;
using System.Text.Json;

namespace B2B.Application.Products.Commands.Queries.BrowseProducts;

public sealed class BrowseProductsQueryHandler(
    IProductRepository _productRepository,
    ICacheService _cache)
    : IRequestHandler<BrowseProductsQuery, PagedResult<ProductDto>>
{
    public async Task<PagedResult<ProductDto>> Handle(
        BrowseProductsQuery request,
        CancellationToken cancellationToken)
    {
        var cacheKey = CacheKeys.ProductBrowse(
           JsonSerializer.Serialize(request));

        var cached = await _cache.GetAsync<PagedResult<ProductDto>>(cacheKey, cancellationToken);
        if (cached is not null)
            return cached;

        var (items, totalCount) = await _productRepository.BrowseAsync(
            request.SearchTerm,
            request.Category,
            request.SortBy,
            request.Ascending,
            request.Page,
            request.PageSize,
            cancellationToken);

        var dtos = items.Select(p => new ProductDto(
            p.Id,
            p.Name,
            p.Sku.Value,
            p.UnitPrice.Amount,
            p.AvailableQuantity,
            p.Category))
            .ToList();

        var result = new PagedResult<ProductDto>(dtos, totalCount, request.Page, request.PageSize);

        await _cache.SetAsync(cacheKey, result, TimeSpan.FromMinutes(2), cancellationToken);

        return result;
    }
}