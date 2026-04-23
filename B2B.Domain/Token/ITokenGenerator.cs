namespace B2B.Domain.Token;

public interface ITokenGenerator
{
    string GenerateToken(string userId, string email, string role);
}
