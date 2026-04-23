using B2B.Application.Common.Constants;
using B2B.Application.Common.Interfaces;
using B2B.Domain.Common;
using B2B.Domain.Exceptions;
using B2B.Domain.Orders;
using B2B.Domain.Products;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace B2B.Application.Orders.Commands.SubmitOrder.SubmitOrderCommand;

public sealed class SubmitOrderCommandHandler(
    IProductRepository _productRepository,
    IOrderRepository _orderRepository,
    IUnitOfWork _unitOfWork,
    ICacheService _cache,
    ILogger<SubmitOrderCommandHandler> _logger)
    : IRequestHandler<SubmitOrderCommand, Guid>
{
    private const int MaxRetries = 3;

    public async Task<Guid> Handle(SubmitOrderCommand request, CancellationToken cancellationToken)
    {
        for (var attempt = 1; attempt <= MaxRetries; attempt++)
        {
            try
            {
                return await ExecuteAsync(request, cancellationToken);
            }
            catch (DbUpdateConcurrencyException ex) when (attempt < MaxRetries)
            {
                _logger.LogWarning(
                    "Concurrency conflict on order submission attempt {Attempt}/{Max}. Retrying…",
                    attempt, MaxRetries);

                // Reload the stale entities so the next attempt reads fresh stock values.
                foreach (var entry in ex.Entries)
                    await entry.ReloadAsync(cancellationToken);
            }
        }

        throw new InvalidOperationException(
            "Order could not be submitted after maximum retries due to concurrent stock modifications.");
    }

    private async Task<Guid> ExecuteAsync(SubmitOrderCommand request, CancellationToken ct)
    {
        var productIds = request.Items.Select(i => i.ProductId).Distinct().ToList();
        var products = await _productRepository.GetByIdsAsync(productIds, ct);

        var missing = productIds.Except(products.Select(p => p.Id)).ToList();
        if (missing.Count > 0)
            throw new ProductNotFoundException(missing[0]);

        var productMap = products.ToDictionary(p => p.Id);

        var lineItems = request.Items
            .Select(i =>
            {
                var product = productMap[i.ProductId];
                product.DeductStock(i.Quantity);
                return (i.ProductId, i.Quantity, product.UnitPrice.Amount);
            })
            .ToList();

        var order = Order.Create(request.CustomerRef, lineItems);

        await _orderRepository.AddAsync(order, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        foreach (var productId in productIds)
        {
            await _cache.RemoveAsync(CacheKeys.Product(productId), ct);
        }
        await _cache.RemoveByPrefixAsync(CacheKeys.ProductBrowsePrefix, ct);

        return order.Id;
    }
}