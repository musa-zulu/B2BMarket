using B2B.Application.Orders.Commands.SubmitOrder.SubmitOrderCommand;
using FluentValidation.TestHelper;

namespace B2B.UnitTests.Orders.Commands;

public class SubmitOrderCommandValidatorTests
{
    private readonly SubmitOrderCommandValidator _validator = new();

    [Fact]
    public void Validate_ValidCommand_PassesValidation()
        => _validator.TestValidate(new SubmitOrderCommand(
                "cust-001", [new(Guid.NewGuid(), 5)]))
                     .ShouldNotHaveAnyValidationErrors();

    [Fact]
    public void Validate_EmptyCustomerRef_FailsValidation()
        => _validator.TestValidate(new SubmitOrderCommand(
                "", [new(Guid.NewGuid(), 1)]))
                     .ShouldHaveValidationErrorFor(x => x.CustomerRef);

    [Fact]
    public void Validate_EmptyItems_FailsValidation()
        => _validator.TestValidate(new SubmitOrderCommand("cust-001", []))
                     .ShouldHaveValidationErrorFor(x => x.Items);

    [Fact]
    public void Validate_ZeroQuantityItem_FailsValidation()
        => _validator.TestValidate(new SubmitOrderCommand(
                "cust-001", [new(Guid.NewGuid(), 0)]))
                     .ShouldHaveValidationErrorFor("Items[0].Quantity");

    [Fact]
    public void Validate_EmptyProductId_FailsValidation()
        => _validator.TestValidate(new SubmitOrderCommand(
                "cust-001", [new(Guid.Empty, 1)]))
                     .ShouldHaveValidationErrorFor("Items[0].ProductId");
}
