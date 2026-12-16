using System.Security.Cryptography;

namespace StudentCrud.Security;

public static class PasswordHelper
{
    public const int SaltSize = 16;
    public const int HashSize = 32;
    public const int Iterations = 600_000;

    public static byte[] GenerateSalt()
    {
        return RandomNumberGenerator.GetBytes(SaltSize);
    }

    public static byte[] HashPassword(string password, byte[] salt)
    {
        ArgumentNullException.ThrowIfNull(password);
        ArgumentNullException.ThrowIfNull(salt);
        if (salt.Length != SaltSize)
        {
            throw new ArgumentException($"Salt must be {SaltSize} bytes.", nameof(salt));
        }

        return Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            Iterations,
            HashAlgorithmName.SHA256,
            HashSize);
    }

    public static bool VerifyPassword(string password, byte[] salt, byte[] storedHash)
    {
        ArgumentNullException.ThrowIfNull(storedHash);
        if (storedHash.Length != HashSize)
        {
            throw new ArgumentException($"Hash must be {HashSize} bytes.", nameof(storedHash));
        }

        byte[] newHash = HashPassword(password, salt);
        return CryptographicOperations.FixedTimeEquals(newHash, storedHash);
    }
}
