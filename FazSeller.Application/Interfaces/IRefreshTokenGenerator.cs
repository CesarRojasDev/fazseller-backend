namespace FazSeller.Application.Interfaces
{
    // Token es lo que recibe el cliente; Hash es lo único que se guarda
    public record GeneratedRefreshToken(string Token, string Hash, DateTime ExpiresAt);

    public interface IRefreshTokenGenerator
    {
        GeneratedRefreshToken Generate();
        string Hash(string token);
    }
}
