using MediatR;

namespace B2B.Application.Auth.Commands.GenerateToken;

public sealed record GenerateTokenCommand(
    string UserId,
    string Email,
    string Role) : IRequest<GenerateTokenResult>;

public sealed record GenerateTokenResult(string Token);