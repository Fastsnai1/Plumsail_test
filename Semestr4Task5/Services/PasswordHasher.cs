using System.Security.Cryptography;

namespace Semestr4Task5.Services;

public static class PasswordHasher
{
    public static string Hash(string password)
    {
        var saltBytes = RandomNumberGenerator.GetBytes(16);
        var hashBytes = SHA256.HashData([.. saltBytes, .. System.Text.Encoding.UTF8.GetBytes(password)]);
        return $"{Convert.ToHexString(saltBytes)}:{Convert.ToHexString(hashBytes)}";
    }

    public static bool Verify(string password, string stored)
    {
        var parts = stored.Split(':');
        if (parts.Length != 2)
        {
            return false;
        }

        var saltBytes = Convert.FromHexString(parts[0]);
        var expected = parts[1];
        var actual = Convert.ToHexString(SHA256.HashData([.. saltBytes, .. System.Text.Encoding.UTF8.GetBytes(password)]));
        return CryptographicOperations.FixedTimeEquals(
            Convert.FromHexString(expected),
            Convert.FromHexString(actual));
    }
}
