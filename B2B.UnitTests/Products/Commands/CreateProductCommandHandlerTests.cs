using B2B.Application.Common.Interfaces;
using B2B.Application.Products.Commands.CreateProduct;
using B2B.Domain.Common;
using B2B.Domain.Exceptions;
using B2B.Domain.Products;
using FluentAssertions;
using NSubstitute;

namespace B2B.UnitTests.Products.Commands;

public class CreateProductCommandHandlerTests
{
    private readonly IProductRepository _productRepo = Substitute.For<IProductRepository>();
    private readonly IUnitOfWork _uow = Substitute.For<IUnitOfWork>();
    private readonly ICacheService _cache = Substitute.For<ICacheService>();
    private readonly CreateProductCommandHandler _handler;

    public CreateProductCommandHandlerTests()
        => _handler = new CreateProductCommandHandler(_productRepo, _uow, _cache);

    [Fact]
    public async Task Handle_ValidCommand_ReturnsNewProductId()
    {
        // Arrange
        _productRepo.SkuExistsAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
                    .Returns(false);

        // Act
        var result = await _handler.Handle(
            new CreateProductCommand("Bolt", "BOLT-001", 1.5m, 100, "Fasteners"), Arg.Any<CancellationToken>());

        // Assert
        result.Should().NotBeEmpty();
        await _productRepo.Received(1).AddAsync(Arg.Any<Product>(), Arg.Any<CancellationToken>());
        await _uow.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        await _cache.Received(1).RemoveByPrefixAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_DuplicateSku_ThrowsDuplicateSkuException()
    {
        // Arrange
        _productRepo.SkuExistsAsync("BOLT-001", Arg.Any<CancellationToken>())
                    .Returns(true);

        // Act
        var act = async () => await _handler.Handle(
            new CreateProductCommand("Bolt", "BOLT-001", 1.5m, 100, null), default!);

        // Assert
        await act.Should().ThrowAsync<DuplicateSkuException>();
        await _productRepo.DidNotReceive().AddAsync(Arg.Any<Product>(), default!);
    }
}
