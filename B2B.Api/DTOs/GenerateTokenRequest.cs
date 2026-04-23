namespace B2B.Api.DTOs;

public sealed record GenerateTokenRequest(
    string UserId,
    string Email,
    string Role);
