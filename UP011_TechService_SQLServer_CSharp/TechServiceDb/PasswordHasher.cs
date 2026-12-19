using System.Security.Cryptography;
namespace TechServiceDb;
internal static class PasswordHasher
{
    public const int Iterations = 210000;
    public static bool Verify(string password, byte[] salt, byte[] expected, int iterations)
    {
        byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, 32);
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
    public static (byte[] Salt, byte[] Hash) Create(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);
        return (salt, hash);
    }
}
