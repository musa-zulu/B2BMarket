using B2B.Application.Common.Interfaces;
using B2B.Application.Orders.Commands.DTOs;
using B2B.Application.Orders.Commands.SubmitOrder.SubmitOrderCommand;
using B2B.Domain.Common;
using B2B.Domain.Exceptions;
using B2B.Domain.Orders;
using B2B.Domain.Products;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace B2B.UnitTests.Orders.Commands;

public class SubmitOrderCommandHandlerTests
{
    private readonly IProductRepository _productRepo = Substitute.For<IProductRepository>();
    private readonly IOrderRepository _orderRepo = Substitute.For<IOrderRepository>();
    private readonly IUnitOfWork _uow = Substitute.For<IUnitOfWork>();
    private readonly ICacheService _cache = Substitute.For<ICacheService>();
    private readonly SubmitOrderCommandHandler _handler;

    public SubmitOrderCommandHandlerTests()
        => _handler = new SubmitOrderCommandHandler(
            _productRepo, _orderRepo, _uow, _cache,
            NullLogger<SubmitOrderCommandHandler>.Instance);

    [Fact]
    public async Task Handle_InsufficientStock_ThrowsInsufficientStockException()
    {
        // Arrange
        var product = Product.Create("Bolt", "B1", 1.0m, 5);

        _productRepo.GetByIdsAsync(Arg.Any<IEnumerable<Guid>>(), Arg.Any<CancellationToken>())
                    .Returns([product]);
        // Act
        var act = async () => await _handler.Handle(
            new SubmitOrderCommand("cust-001", [new(product.Id, 10)]), default);
        // Assert
        await act.Should().ThrowAsync<InsufficientStockException>();
    }

    [Fact]
    public async Task Handle_ProductNotFound_ThrowsProductNotFoundException()
    {
        // Arrange
        _productRepo.GetByIdsAsync(Arg.Any<IEnumerable<Guid>>(), Arg.Any<CancellationToken>())
                    .Returns([]);
        // Act
        var act = async () => await _handler.Handle(
            new SubmitOrderCommand("cust-001", [new(Guid.NewGuid(), 1)]), default);
        // Assert
        await act.Should().ThrowAsync<ProductNotFoundException>();
    }

    [Fact]
    public async Task Handle_ValidOrder_InvalidatesCacheForAllProducts()
    {
        // Arrange
        var p1 = Product.Create("Bolt", "B1", 1m, 100);
        var p2 = Product.Create("Nut", "N1", 0.5m, 100);

        _productRepo.GetByIdsAsync(Arg.Any<IEnumerable<Guid>>(), Arg.Any<CancellationToken>())
                    .Returns([p1, p2]);

        // Act
        await _handler.Handle(new SubmitOrderCommand("cust-001", new List<OrderLineItem>
        {
            new(p1.Id, 1),
            new(p2.Id, 1)
        }), TestContext.Current.CancellationToken);

        // Assert
        await _cache.Received(1).RemoveAsync(
            Arg.Is<string>(k => k.Contains(p1.Id.ToString())), Arg.Any<CancellationToken>());
        await _cache.Received(1).RemoveAsync(
            Arg.Is<string>(k => k.Contains(p2.Id.ToString())), Arg.Any<CancellationToken>());
    }
}
