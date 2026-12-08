using System.Security.Cryptography;
using System.Text;

namespace SimpleBalanceView.Services;

public sealed class SecretUnprotectException : Exception
{
    public SecretUnprotectException(string message, Exception? inner = null) : base(message, inner)
    {
    }
}

internal static class SecretProtector
{
    private const string Prefix = "dpapi1:";

    public static bool IsProtected(string? value) =>
        !string.IsNullOrEmpty(value) && value.StartsWith(Prefix, StringComparison.Ordinal);

    public static string? Protect(string? plain)
    {
        if (string.IsNullOrEmpty(plain))
        {
            return null;
        }

        var cipher = ProtectedData.Protect(
            Encoding.UTF8.GetBytes(plain), null, DataProtectionScope.CurrentUser);

        return Prefix + Convert.ToBase64String(cipher);
    }

    public static string Unprotect(string? cipher)
    {
        if (string.IsNullOrEmpty(cipher))
        {
            return string.Empty;
        }

        if (!IsProtected(cipher))
        {
            throw new SecretUnprotectException("Payload is not in the dpapi1 format.");
        }

        try
        {
            var raw = Convert.FromBase64String(cipher[Prefix.Length..]);
            var plain = ProtectedData.Unprotect(raw, null, DataProtectionScope.CurrentUser);
            return Encoding.UTF8.GetString(plain);
        }
        catch (Exception ex) when (ex is CryptographicException or FormatException or ArgumentException)
        {
            throw new SecretUnprotectException("Payload could not be decrypted for the current user.", ex);
        }
    }
}
