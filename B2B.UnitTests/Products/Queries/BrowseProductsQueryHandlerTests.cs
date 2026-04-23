using B2B.Application.Common.Interfaces;
using B2B.Application.Products.Commands.DTOs;
using B2B.Application.Products.Commands.Queries.BrowseProducts;
using B2B.Domain.Products;
using FluentAssertions;
using NSubstitute;

namespace B2B.UnitTests.Products.Queries;

public class BrowseProductsQueryHandlerTests
{
    private readonly IProductRepository _repo = Substitute.For<IProductRepository>();
    private readonly ICacheService _cache = Substitute.For<ICacheService>();
    private readonly BrowseProductsQueryHandler _handler;

    public BrowseProductsQueryHandlerTests()
        => _handler = new BrowseProductsQueryHandler(_repo, _cache);

    [Fact]
    public async Task Handle_CacheMiss_QueriesRepoAndCachesResult()
    {
        // Arrange
        var products = new List<Product>
        {
            Product.Create("Bolt M10", "B1", 0.5m, 100, "Fasteners"),
            Product.Create("Bolt M12", "B2", 0.7m, 200, "Fasteners")
        };

        _cache.GetAsync<Application.Common.Models.PagedResult<ProductDto>>(
                Arg.Any<string>(), Arg.Any<CancellationToken>())
              .Returns((Application.Common.Models.PagedResult<ProductDto>?)null);

        _repo.BrowseAsync(null, "Fasteners", "name", true, 1, 20, Arg.Any<CancellationToken>())
             .Returns(((IReadOnlyList<Product>)products, 2));

        // Act
        var result = await _handler.Handle(
            new BrowseProductsQuery(null, "Fasteners", "name", true, 1, 20), Arg.Any<CancellationToken>());

        // Assert
        result.Items.Should().HaveCount(2);
        result.TotalCount.Should().Be(2);
        await _cache.Received(1).SetAsync(Arg.Any<string>(), result, Arg.Any<TimeSpan>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_CacheHit_ReturnsResultWithoutHittingRepo()
    {
        // Arrange
        var cached = new Application.Common.Models.PagedResult<ProductDto>(
            new List<ProductDto>(), 0, 1, 20);

        _cache.GetAsync<Application.Common.Models.PagedResult<ProductDto>>(
                Arg.Any<string>(), Arg.Any<CancellationToken>())
              .Returns(cached);
        // Act
        var result = await _handler.Handle(
            new BrowseProductsQuery(null, null, "name", true, 1, 20), default!);

        // Assert
        result.Should().Be(cached);
        await _repo.DidNotReceive().BrowseAsync(
            Arg.Any<string?>(), Arg.Any<string?>(), Arg.Any<string>(),
            Arg.Any<bool>(), Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_MultiplePages_HasNextPageIsTrue()
    {
        // Arrange
        var products = Enumerable.Range(1, 20)
            .Select(i => Product.Create($"Bolt {i}", $"B{i}", 0.5m, 10))
            .ToList();

        _cache.GetAsync<Application.Common.Models.PagedResult<ProductDto>>(
                Arg.Any<string>(), Arg.Any<CancellationToken>())
              .Returns((Application.Common.Models.PagedResult<ProductDto>?)null);

        _repo.BrowseAsync(null, null, "name", true, 1, 20, Arg.Any<CancellationToken>())
             .Returns(((IReadOnlyList<Product>)products, 50));
        // Act 
        var result = await _handler.Handle(
            new BrowseProductsQuery(null, null, "name", true, 1, 20), Arg.Any<CancellationToken>());

        // Assert
        result.TotalPages.Should().Be(3);
        result.HasNextPage.Should().BeTrue();
        result.HasPreviousPage.Should().BeFalse();
    }
}