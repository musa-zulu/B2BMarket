using B2B.Domain.Orders;
using B2B.Domain.Products;
using FluentAssertions;

namespace B2B.UnitTests.Domain;

public class OrderTests
{
    private static (Guid, int, decimal) LineItem(decimal price = 5m, int qty = 2)
    {
        var product = Product.Create("P", $"SKU-{Guid.NewGuid():N}", price, 100);
        return (product.Id, qty, price);
    }

    [Fact]
    public void Create_WithValidInputs_ReturnsOrder()
    {
        // Arrange & Act
        var order = Order.Create("cust-001", [LineItem()]);
        // Assert
        order.Id.Should().NotBeEmpty();
        order.CustomerRef.Should().Be("cust-001");
        order.CreatedDate.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        order.Items.Should().HaveCount(1);
    }

    [Fact]
    public void Create_WithMultipleItems_AddsAllItems()
    {
        // Arrange & Act
        var order = Order.Create("cust-001", [LineItem(), LineItem()]);
        // Assert
        order.Items.Should().HaveCount(2);
    }

    [Fact]
    public void Create_WithEmptyItems_ThrowsArgumentException()
    {
        // Arrange & Act
        var act = () => Order.Create("cust-001", Array.Empty<(Guid, int, decimal)>());
        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithBlankCustomerRef_ThrowsArgumentException(string customerRef)
    {
        // Arrange & Act
        var act = () => Order.Create(customerRef, [LineItem()]);
        // Assert
        act.Should().Throw<ArgumentException>();
    }
}