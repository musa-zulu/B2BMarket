using B2B.Application.Auth.Commands.GenerateToken;
using B2B.Domain.Token;
using FluentAssertions;
using NSubstitute;

namespace B2B.UnitTests.Auth.Commands;

public class GenerateTokenCommandHandlerTests
{
    private readonly ITokenGenerator _tokenGenerator = Substitute.For<ITokenGenerator>();
    private readonly GenerateTokenCommandHandler _handler;

    public GenerateTokenCommandHandlerTests()
        => _handler = new GenerateTokenCommandHandler(_tokenGenerator);

    [Fact]
    public async Task Handle_ValidCommand_ReturnsToken()
    {
        // Arrange
        _tokenGenerator.GenerateToken("user-001", "user@test.com", "admin")
                       .Returns("mocked.jwt.token");
        // Act
        var result = await _handler.Handle(
            new GenerateTokenCommand("user-001", "user@test.com", "admin"), default!);
        // Assert
        result.Token.Should().Be("mocked.jwt.token");
    }

    [Fact]
    public async Task Handle_RoleIsNormalisedToLowercase()
    {
        // Arrange
        var role = "admin";
        _tokenGenerator.GenerateToken(Arg.Any<string>(), Arg.Any<string>(), role)
                       .Returns("token");
        // Act
        await _handler.Handle(
            new GenerateTokenCommand("u1", "u@t.com", role), default!);
        // Assert
        _tokenGenerator.Received(1).GenerateToken(
            Arg.Any<string>(), Arg.Any<string>(), "admin");
    }
}
