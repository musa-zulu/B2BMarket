using B2B.Application.Common.Constants;
using B2B.Application.Common.Interfaces;
using B2B.Application.Products.Commands.DTOs;
using B2B.Domain.Exceptions;
using B2B.Domain.Products;
using MediatR;

namespace B2B.Application.Products.Commands.Queries.GetProductById;

public sealed class GetProductByIdQueryHandler(
    IProductRepository _productRepository,
    ICacheService _cache)
    : IRequestHandler<GetProductByIdQuery, ProductDto>
{
    public async Task<ProductDto> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = CacheKeys.Product(request.ProductId);

        var cached = await _cache.GetAsync<ProductDto>(cacheKey, cancellationToken);
        if (cached is not null)
            return cached;

        var product = await _productRepository.GetByIdAsync(request.ProductId, cancellationToken)
            ?? throw new ProductNotFoundException(request.ProductId);

        var dto = new ProductDto(
            product.Id,
            product.Name,
            product.Sku.Value,
            product.UnitPrice.Amount,
            product.AvailableQuantity,
            product.Category);

        await _cache.SetAsync(cacheKey, dto, TimeSpan.FromMinutes(5), cancellationToken);

        return dto;
    }
}
