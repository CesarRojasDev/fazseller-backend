using System.Security.Cryptography;
using System.Text;
using FazSeller.Application.Interfaces;
using Microsoft.Extensions.Options;

namespace FazSeller.Infrastructure.Security
{
    public class RefreshTokenGenerator : IRefreshTokenGenerator
    {
        private const int TokenBytes = 32;

        private readonly JwtSettings _settings;

        public RefreshTokenGenerator(IOptions<JwtSettings> settings)
        {
            _settings = settings.Value;
        }

        public GeneratedRefreshToken Generate()
        {
            var token = RandomNumberGenerator.GetHexString(TokenBytes * 2, lowercase: true);
            return new(token, Hash(token), DateTime.UtcNow.AddDays(_settings.RefreshTokenDays));
        }

        // El token ya es aleatorio (256 bits): basta SHA-256, no hace falta BCrypt
        public string Hash(string token) =>
            Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }
}
