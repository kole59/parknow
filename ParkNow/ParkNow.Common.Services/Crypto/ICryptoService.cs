namespace ParkNow.Common.Services.Crypto;

/// <summary>
/// Hashing helpers for passwords and one-time tokens.
/// </summary>
public interface ICryptoService
{
    /// <summary>Generates a random salt, base64 encoded.</summary>
    string GenerateSalt();

    /// <summary>PBKDF2-SHA256 hash of the password with the given base64 salt.</summary>
    string GenerateHash(string password, string salt);

    /// <summary>Constant-time comparison of a password against a stored hash and salt.</summary>
    bool Verify(string password, string hash, string salt);

    /// <summary>Generates a URL-safe random token (refresh token, reset code source).</summary>
    string GenerateToken(int byteLength = 32);

    /// <summary>SHA-256 hash of a token, used so raw tokens are never stored.</summary>
    string HashToken(string token);
}
