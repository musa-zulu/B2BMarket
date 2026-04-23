using B2B.Application.Orders.Commands.Queries.GetCustomerOrders;
using B2B.Domain.Orders;
using B2B.Domain.Products;
using FluentAssertions;
using NSubstitute;

namespace B2B.UnitTests.Orders.Queries;

public class GetMyOrdersQueryHandlerTests
{
    private readonly IOrderRepository _repo = Substitute.For<IOrderRepository>();
    private readonly GetCustomerOrdersQueryHandler _handler;

    public GetMyOrdersQueryHandlerTests()
        => _handler = new GetCustomerOrdersQueryHandler(_repo);

    private static Order BuildOrder(string customerRef, decimal price = 10m, int qty = 2)
    {
        var product = Product.Create("Bolt", $"B-{Guid.NewGuid():N}", price, 100);
        return Order.Create(customerRef, [(product.Id, qty, price)]);
    }

    [Fact]
    public async Task Handle_CustomerWithOrders_ReturnsAllOrders()
    {
        // Arrange
        var orders = new List<Order> { BuildOrder("cust-001"), BuildOrder("cust-001") };
        _repo.GetByCustomerRefAsync("cust-001", Arg.Any<CancellationToken>()).Returns(orders);
        // Act
        var result = await _handler.Handle(new GetCustomerOrdersQuery("cust-001"), default!);
        // Assert
        result.Should().HaveCount(2);
        result.Should().AllSatisfy(o => o.CustomerRef.Should().Be("cust-001"));
    }

    [Fact]
    public async Task Handle_CustomerWithNoOrders_ReturnsEmptyList()
    {
        // Arrange
        _repo.GetByCustomerRefAsync("cust-empty", Arg.Any<CancellationToken>())
             .Returns([]);
        // Act
        var result = await _handler.Handle(new GetCustomerOrdersQuery("cust-empty"), default!);
        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_OrderTotalIsCalculatedCorrectly()
    {
        // Arrange
        var orders = new List<Order> { BuildOrder("cust-001", price: 5m, qty: 4) };
        _repo.GetByCustomerRefAsync("cust-001", Arg.Any<CancellationToken>()).Returns(orders);
        // Act
        var result = await _handler.Handle(new GetCustomerOrdersQuery("cust-001"), default!);
        // Assert
        result[0].OrderTotal.Should().Be(20m);
    }

    [Fact]
    public async Task Handle_EachOrderContainsCorrectItems()
    {
        // Arrange
        var orders = new List<Order> { BuildOrder("cust-001", price: 3m, qty: 5) };
        _repo.GetByCustomerRefAsync("cust-001", Arg.Any<CancellationToken>()).Returns(orders);
        // Act
        var result = await _handler.Handle(new GetCustomerOrdersQuery("cust-001"), default!);
        // Assert
        result[0].Items.Should().HaveCount(1);
        result[0].Items[0].Quantity.Should().Be(5);
        result[0].Items[0].UnitPrice.Should().Be(3m);
        result[0].Items[0].LineTotal.Should().Be(15m);
    }
}
