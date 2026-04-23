using B2B.Application.Common.Constants;
using B2B.Application.Common.Interfaces;
using B2B.Domain.Common;
using B2B.Domain.Exceptions;
using B2B.Domain.Products;
using MediatR;

namespace B2B.Application.Products.Commands.CreateProduct;

public sealed class CreateProductCommandHandler(
    IProductRepository _productRepository,
    IUnitOfWork _unitOfWork,
    ICacheService _cache) 
    : IRequestHandler<CreateProductCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateProductCommand request,
        CancellationToken cancellationToken)
    {
        var normalizedSku = request.Sku.Trim().ToUpperInvariant();

        var skuExists = await _productRepository.SkuExistsAsync(normalizedSku, cancellationToken);
        if (skuExists)
            throw new DuplicateSkuException(request.Sku);

        var product = Product.Create(
            request.Name,
            request.Sku,
            request.UnitPrice,
            request.AvailableQuantity,
            request.Category);

        await _productRepository.AddAsync(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _cache.RemoveByPrefixAsync(CacheKeys.ProductBrowsePrefix, cancellationToken);

        return product.Id;
    }
}