using System.Security.Cryptography;
using System.Text;

namespace Shopi.Core.Security;

/// <summary>
/// AES-256-GCM encryption utility for encrypting sensitive data at rest.
/// Key is read from the ENCRYPTION_KEY environment variable (base64-encoded, 32 bytes).
/// Format: base64(iv):base64(tag):base64(ciphertext)
/// </summary>
public static class AesGcmEncryption
{
    private const int IvSizeBytes = 12;
    private const int TagSizeBytes = 16;
    private static readonly byte[] EncryptionKey;

    static AesGcmEncryption()
    {
        var keyBase64 = Environment.GetEnvironmentVariable("ENCRYPTION_KEY");
        if (string.IsNullOrWhiteSpace(keyBase64))
            throw new InvalidOperationException(
                "ENCRYPTION_KEY environment variable is not set. " +
                "Set it to a base64-encoded 32-byte key. " +
                "Generate one with: openssl rand -base64 32");

        EncryptionKey = Convert.FromBase64String(keyBase64);
        if (EncryptionKey.Length != 32)
            throw new InvalidOperationException(
                $"ENCRYPTION_KEY must decode to exactly 32 bytes (got {EncryptionKey.Length}). " +
                "Generate one with: openssl rand -base64 32");
    }

    public static string Encrypt(string plaintext)
    {
        if (string.IsNullOrEmpty(plaintext))
            return plaintext;

        var plaintextBytes = Encoding.UTF8.GetBytes(plaintext);
        var iv = new byte[IvSizeBytes];
        RandomNumberGenerator.Fill(iv);

        var ciphertext = new byte[plaintextBytes.Length];
        var tag = new byte[TagSizeBytes];

        using var aesGcm = new AesGcm(EncryptionKey, TagSizeBytes);
        aesGcm.Encrypt(iv, plaintextBytes, ciphertext, tag);

        return $"{Convert.ToBase64String(iv)}:{Convert.ToBase64String(tag)}:{Convert.ToBase64String(ciphertext)}";
    }

    public static string Decrypt(string encryptedValue)
    {
        if (string.IsNullOrEmpty(encryptedValue))
            return encryptedValue;

        var parts = encryptedValue.Split(':');
        if (parts.Length != 3)
            throw new CryptographicException("Invalid encrypted value format. Expected iv:tag:ciphertext");

        var iv = Convert.FromBase64String(parts[0]);
        var tag = Convert.FromBase64String(parts[1]);
        var ciphertext = Convert.FromBase64String(parts[2]);

        var plaintext = new byte[ciphertext.Length];

        using var aesGcm = new AesGcm(EncryptionKey, TagSizeBytes);
        aesGcm.Decrypt(iv, ciphertext, tag, plaintext);

        return Encoding.UTF8.GetString(plaintext);
    }

    /// <summary>
    /// Checks whether a value appears to be already encrypted (matches iv:tag:ciphertext base64 format).
    /// </summary>
    public static bool IsEncrypted(string? value)
    {
        if (string.IsNullOrEmpty(value))
            return false;

        var parts = value.Split(':');
        if (parts.Length != 3)
            return false;

        try
        {
            var iv = Convert.FromBase64String(parts[0]);
            var tag = Convert.FromBase64String(parts[1]);
            var ciphertext = Convert.FromBase64String(parts[2]);
            return iv.Length == IvSizeBytes && tag.Length == TagSizeBytes && ciphertext.Length > 0;
        }
        catch
        {
            return false;
        }
    }
}
