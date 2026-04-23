using B2B.Domain.Exceptions;
using B2B.Domain.Products;
using FluentAssertions;

namespace B2B.UnitTests.Domain;

public class ProductTests
{
    [Fact]
    public void Create_WithValidInputs_ReturnsProduct()
    {
        // Arrange & Act
        var product = Product.Create("Bolt M10", "BOLT-M10", 0.45m, 1000, "Fasteners");
        // Assert   
        product.Id.Should().NotBeEmpty();
        product.Name.Should().Be("Bolt M10");
        product.Sku.Value.Should().Be("BOLT-M10");
        product.UnitPrice.Amount.Should().Be(0.45m);
        product.AvailableQuantity.Should().Be(1000);
        product.Category.Should().Be("Fasteners");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithBlankName_ThrowsArgumentException(string name)
    {
        // Arrange & Act
        var act = () => Product.Create(name, "SKU-1", 1m, 10);
        // Assert
        act.Should().Throw<InvalidProductDataException>();
    }

    [Fact]
    public void Create_WithNegativePrice_ThrowsArgumentOutOfRangeException()
    {
        // Arrange & Act
        var act = () => Product.Create("Test", "SKU-1", -1m, 10);
        // Assert
        act.Should().Throw<InvalidProductDataException>();
    }

    [Fact]
    public void Create_WithNegativeQuantity_ThrowsArgumentOutOfRangeException()
    {
        // Arrange & Act
        var act = () => Product.Create("Test", "SKU-1", 1m, -1);
        // Assert
        act.Should().Throw<InvalidProductDataException>();
    }

    [Fact]
    public void Create_NormalisesSkuToUppercase()
    {
        // Arrange & Act
        var product = Product.Create("Test", "bolt-m10", 1m, 1);
        // Assert
        product.Sku.Value.Should().Be("BOLT-M10");
    }

    [Fact]
    public void DeductStock_WithSufficientStock_DeductsCorrectly()
    {
        // Arrange
        var product = Product.Create("Bolt", "B1", 1m, 100);
        // Act
        product.DeductStock(40);
        // Assert
        product.AvailableQuantity.Should().Be(60);
    }

    [Fact]
    public void DeductStock_WithExactStock_LeavesZeroQuantity()
    {
        // Arrange
        var product = Product.Create("Bolt", "B1", 1m, 5);
        // Act
        product.DeductStock(5);
        // Assert
        product.AvailableQuantity.Should().Be(0);
    }
        
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void DeductStock_WithNonPositiveAmount_ThrowsArgumentOutOfRangeException(int qty)
    {
        // Arrange
        var product = Product.Create("Bolt", "B1", 1m, 100);
        // Act
        var act = () => product.DeductStock(qty);
        // Assert
        act.Should().Throw<InvalidProductDataException>();
    }
}
