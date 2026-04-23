using B2B.Application.Common.Interfaces;
using B2B.Application.Products.Commands.DTOs;
using B2B.Application.Products.Commands.Queries.GetProductById;
using B2B.Domain.Exceptions;
using B2B.Domain.Products;
using FluentAssertions;
using NSubstitute;

namespace B2B.UnitTests.Products.Queries;

public class GetProductByIdQueryHandlerTests
{
    private readonly IProductRepository _repo = Substitute.For<IProductRepository>();
    private readonly ICacheService _cache = Substitute.For<ICacheService>();
    private readonly GetProductByIdQueryHandler _handler;

    public GetProductByIdQueryHandlerTests()
        => _handler = new GetProductByIdQueryHandler(_repo, _cache);

    [Fact]
    public async Task Handle_ExistingProduct_ReturnsDto()
    {
        // Arrange
        var product = Product.Create("Bolt", "B1", 0.5m, 100, "Fasteners");
        _cache.GetAsync<ProductDto>(Arg.Any<string>(), Arg.Any<CancellationToken>())
              .Returns((ProductDto?)null);
        _repo.GetByIdAsync(product.Id, Arg.Any<CancellationToken>()).Returns(product);

        // Act
        var dto = await _handler.Handle(new GetProductByIdQuery(product.Id), Arg.Any<CancellationToken>());

        // Assert
        dto.Id.Should().Be(product.Id);
        dto.Name.Should().Be("Bolt");
        await _cache.Received(1).SetAsync(Arg.Any<string>(), dto, Arg.Any<TimeSpan>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_CachedProduct_ReturnsCacheWithoutHittingRepo()
    {
        // Arrange
        var id = Guid.NewGuid();
        var cached = new ProductDto(id, "Cached", "C1", 1m, 10, null);

        _cache.GetAsync<ProductDto>(Arg.Any<string>(), Arg.Any<CancellationToken>())
              .Returns(cached);
        // Act
        var dto = await _handler.Handle(new GetProductByIdQuery(id), default!);

        // Assert
        dto.Should().Be(cached);
        await _repo.DidNotReceive().GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_NonExistingProduct_ThrowsProductNotFoundException()
    {
        // Arrange
        var id = Guid.NewGuid();
        _cache.GetAsync<ProductDto>(Arg.Any<string>(), Arg.Any<CancellationToken>())
              .Returns((ProductDto?)null);
        _repo.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns((Product?)null);

        // Act
        var act = async () => await _handler.Handle(new GetProductByIdQuery(id), default!);

        // Assert
        await act.Should().ThrowAsync<ProductNotFoundException>();
    }
}
