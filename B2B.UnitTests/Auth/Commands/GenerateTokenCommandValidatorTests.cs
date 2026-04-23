using B2B.Application.Auth.Commands.GenerateToken;
using FluentValidation.TestHelper;

namespace B2B.UnitTests.Auth.Commands;

public class GenerateTokenCommandValidatorTests
{
    private readonly GenerateTokenCommandValidator _validator = new();

    [Theory]
    [InlineData("admin")]
    [InlineData("customer")]
    [InlineData("Admin")]
    [InlineData("Customer")]
    public void Validate_ValidRoles_PassesValidation(string role)
        => _validator.TestValidate(new GenerateTokenCommand("user-001", "user@test.com", role))
                     .ShouldNotHaveAnyValidationErrors();

    [Theory]
    [InlineData("superuser")]
    [InlineData("manager")]
    [InlineData("")]
    public void Validate_InvalidRole_FailsValidation(string role)
        => _validator.TestValidate(new GenerateTokenCommand("user-001", "user@test.com", role))
                     .ShouldHaveValidationErrorFor(x => x.Role);

    [Theory]
    [InlineData("notanemail")]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_InvalidEmail_FailsValidation(string email)
        => _validator.TestValidate(new GenerateTokenCommand("user-001", email, "admin"))
                     .ShouldHaveValidationErrorFor(x => x.Email);

    [Fact]
    public void Validate_EmptyUserId_FailsValidation()
        => _validator.TestValidate(new GenerateTokenCommand("", "user@test.com", "admin"))
                     .ShouldHaveValidationErrorFor(x => x.UserId);
}
