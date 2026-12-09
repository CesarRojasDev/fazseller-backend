using System.Security.Cryptography;
using FazSeller.Application.Interfaces;
using Microsoft.Extensions.Options;

namespace FazSeller.Infrastructure.Security
{
    public class AesEncryptionService : IEncryptionService
    {
        private readonly byte[] _key;

        public AesEncryptionService(IOptions<EncryptionSettings> settings)
        {
            _key = Convert.FromBase64String(settings.Value.Key);

            if (_key.Length != 32)
                throw new InvalidOperationException("La clave de cifrado debe ser de 256 bits (32 bytes) en Base64.");
        }

        public string Encrypt(string plainText)
        {
            using var aes = Aes.Create();
            aes.Key = _key;
            aes.GenerateIV();

            using var encryptor = aes.CreateEncryptor();
            var plainBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            var cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

            // Prependemos el IV al ciphertext, para poder recuperarlo al descifrar
            var result = new byte[aes.IV.Length + cipherBytes.Length];
            Buffer.BlockCopy(aes.IV, 0, result, 0, aes.IV.Length);
            Buffer.BlockCopy(cipherBytes, 0, result, aes.IV.Length, cipherBytes.Length);

            return Convert.ToBase64String(result);
        }

        public string Decrypt(string cipherText)
        {
            var fullBytes = Convert.FromBase64String(cipherText);

            using var aes = Aes.Create();
            aes.Key = _key;

            var iv = new byte[16]; // AES block size = 16 bytes
            var cipherBytes = new byte[fullBytes.Length - iv.Length];

            Buffer.BlockCopy(fullBytes, 0, iv, 0, iv.Length);
            Buffer.BlockCopy(fullBytes, iv.Length, cipherBytes, 0, cipherBytes.Length);

            aes.IV = iv;

            using var decryptor = aes.CreateDecryptor();
            var plainBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);

            return System.Text.Encoding.UTF8.GetString(plainBytes);
        }
    }
}
