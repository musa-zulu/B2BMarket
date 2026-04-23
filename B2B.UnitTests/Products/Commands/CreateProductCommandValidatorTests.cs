using B2B.Application.Products.Commands.CreateProduct;
using FluentValidation.TestHelper;

namespace B2B.UnitTests.Products.Commands;

public class CreateProductCommandValidatorTests
{
    private readonly CreateProductCommandValidator _validator = new();

    [Fact]
    public void Validate_ValidCommand_PassesValidation()
        => _validator.TestValidate(new CreateProductCommand("Bolt", "BOLT-001", 1.5m, 100, "Fasteners"))
                     .ShouldNotHaveAnyValidationErrors();

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_EmptyName_FailsValidation(string name)
        => _validator.TestValidate(new CreateProductCommand(name, "SKU-1", 1m, 10, null))
                     .ShouldHaveValidationErrorFor(x => x.Name);

    [Fact]
    public void Validate_NegativeQuantity_FailsValidation()
        => _validator.TestValidate(new CreateProductCommand("Bolt", "SKU-1", 1m, -1, null))
                     .ShouldHaveValidationErrorFor(x => x.AvailableQuantity);

    [Theory]
    [InlineData("INVALID SKU")]
    [InlineData("SKU@001")]
    public void Validate_InvalidSkuCharacters_FailsValidation(string sku)
        => _validator.TestValidate(new CreateProductCommand("Bolt", sku, 1m, 10, null))
                     .ShouldHaveValidationErrorFor(x => x.Sku);
}
