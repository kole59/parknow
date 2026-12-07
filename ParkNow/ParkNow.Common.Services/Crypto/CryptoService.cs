using System.Security.Cryptography;
using System.Text;

namespace ParkNow.Common.Services.Crypto;

public class CryptoService : ICryptoService
{
    public const int SaltSize = 16;
    public const int HashSize = 32;
    public const int Iterations = 100_000;

    public string GenerateSalt()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(SaltSize));
    }

    public string GenerateHash(string password, string salt)
    {
        var saltBytes = Convert.FromBase64String(salt);
        var hash = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(password),
            saltBytes,
            Iterations,
            HashAlgorithmName.SHA256,
            HashSize);

        return Convert.ToBase64String(hash);
    }

    public bool Verify(string password, string hash, string salt)
    {
        var computed = Convert.FromBase64String(GenerateHash(password, salt));
        var stored = Convert.FromBase64String(hash);
        return CryptographicOperations.FixedTimeEquals(computed, stored);
    }

    public string GenerateToken(int byteLength = 32)
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(byteLength))
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }

    public string HashToken(string token)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }
}
