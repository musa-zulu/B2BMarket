using B2B.Application.Orders.Commands.Queries.GetOrderById;
using B2B.Domain.Exceptions;
using B2B.Domain.Orders;
using B2B.Domain.Products;
using FluentAssertions;
using NSubstitute;

namespace B2B.UnitTests.Orders.Queries;

public class GetOrderByIdQueryHandlerTests
{
    private readonly IOrderRepository _repo = Substitute.For<IOrderRepository>();
    private readonly GetOrderByIdQueryHandler _handler;

    public GetOrderByIdQueryHandlerTests()
        => _handler = new GetOrderByIdQueryHandler(_repo);

    private static Order BuildOrder(string customerRef)
    {
        var product = Product.Create("Bolt", "B1", 1.5m, 100);
        return Order.Create(customerRef, [(product.Id, 5, 1.5m)]);
    }

    [Fact]
    public async Task Handle_AdminCanAccessAnyOrder()
    {
        // Arrange
        var order = BuildOrder("cust-001");
        _repo.GetByIdAsync(order.Id, Arg.Any<CancellationToken>()).Returns(order);
        // Act
        var dto = await _handler.Handle(
            new GetOrderByIdQuery(order.Id, "admin-user", IsAdmin: true), default!);
        // Assert
        dto.Id.Should().Be(order.Id);
    }

    [Fact]
    public async Task Handle_CustomerCanAccessOwnOrder()
    {
        // Arrange
        var order = BuildOrder("cust-001");
        _repo.GetByIdAsync(order.Id, Arg.Any<CancellationToken>()).Returns(order);
        // Act
        var dto = await _handler.Handle(
            new GetOrderByIdQuery(order.Id, "cust-001", IsAdmin: false), default!);
        // Assert
        dto.CustomerRef.Should().Be("cust-001");
    }

    [Fact]
    public async Task Handle_CustomerCannotAccessOtherOrder_ThrowsUnauthorised()
    {
        // Arrange
        var order = BuildOrder("cust-001");
        _repo.GetByIdAsync(order.Id, Arg.Any<CancellationToken>()).Returns(order);
        // Act
        var act = async () => await _handler.Handle(
            new GetOrderByIdQuery(order.Id, "cust-999", IsAdmin: false), default);
        // Assert
        await act.Should().ThrowAsync<UnauthorizedOrderAccessException>();
    }

    [Fact]
    public async Task Handle_OrderNotFound_ThrowsOrderNotFoundException()
    {
        // Arrange
        var id = Guid.NewGuid();
        _repo.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns((Order?)null);
        // Act
        var act = async () => await _handler.Handle(
            new GetOrderByIdQuery(id, "cust-001", false), default);
        // Assert
        await act.Should().ThrowAsync<OrderNotFoundException>();
    }

    [Fact]
    public async Task Handle_OrderTotalIsCalculatedCorrectly()
    {
        // Arrange
        var order = BuildOrder("cust-001");
        _repo.GetByIdAsync(order.Id, Arg.Any<CancellationToken>()).Returns(order);
        // Act
        var dto = await _handler.Handle(
            new GetOrderByIdQuery(order.Id, "cust-001", false), default!);
        // Assert   
        dto.OrderTotal.Should().Be(7.5m);
    }
}

