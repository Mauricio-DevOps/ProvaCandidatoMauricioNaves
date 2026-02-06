using System.Security.Cryptography;
using System.Text;

namespace PortalNoticias.Services;

public static class PasswordHasher
{
    public static string Hash(string? password)
    {
        var normalized = password ?? string.Empty;
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(normalized));
        return Convert.ToBase64String(bytes);
    }

    public static bool Verify(string? hashedPassword, string? providedPassword)
        => string.Equals(hashedPassword, Hash(providedPassword), StringComparison.Ordinal);
}
