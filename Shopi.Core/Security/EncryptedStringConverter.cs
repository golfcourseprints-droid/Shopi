using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Shopi.Core.Security;

/// <summary>
/// EF Core Value Converter that transparently encrypts strings on write and decrypts on read.
/// Uses AES-256-GCM via AesGcmEncryption.
/// </summary>
public class EncryptedStringConverter : ValueConverter<string, string>
{
    public EncryptedStringConverter()
        : base(
            plaintext => AesGcmEncryption.Encrypt(plaintext),
            ciphertext => AesGcmEncryption.Decrypt(ciphertext))
    {
    }
}
