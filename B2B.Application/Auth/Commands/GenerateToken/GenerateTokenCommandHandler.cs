using B2B.Domain.Token;
using MediatR;

namespace B2B.Application.Auth.Commands.GenerateToken;

public sealed class GenerateTokenCommandHandler(ITokenGenerator tokenGenerator)
    : IRequestHandler<GenerateTokenCommand, GenerateTokenResult>
{
    public Task<GenerateTokenResult> Handle(
        GenerateTokenCommand request,
        CancellationToken cancellationToken)
    {
        var token = tokenGenerator.GenerateToken(
            request.UserId,
            request.Email,
            request.Role.ToLowerInvariant());

        return Task.FromResult(new GenerateTokenResult(token));
    }
}