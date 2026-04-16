using Shopi.Core.Security;

namespace Shopi.Identity.Tests.Unit.Security;

public class AesGcmEncryptionTests
{
    public AesGcmEncryptionTests()
    {
        // Set encryption key for tests (32 bytes base64-encoded)
        var key = new byte[32];
        new Random(42).NextBytes(key);
        Environment.SetEnvironmentVariable("ENCRYPTION_KEY", Convert.ToBase64String(key));
    }

    [Fact]
    public void Encrypt_ShouldReturnFormattedCiphertext()
    {
        var encrypted = AesGcmEncryption.Encrypt("hello world");

        var parts = encrypted.Split(':');
        Assert.Equal(3, parts.Length);

        // IV should be 12 bytes base64
        var iv = Convert.FromBase64String(parts[0]);
        Assert.Equal(12, iv.Length);

        // Tag should be 16 bytes base64
        var tag = Convert.FromBase64String(parts[1]);
        Assert.Equal(16, tag.Length);

        // Ciphertext should be non-empty
        var ciphertext = Convert.FromBase64String(parts[2]);
        Assert.True(ciphertext.Length > 0);
    }

    [Fact]
    public void Decrypt_ShouldRoundtrip()
    {
        var original = "sensitive data: CPF 123.456.789-00";
        var encrypted = AesGcmEncryption.Encrypt(original);
        var decrypted = AesGcmEncryption.Decrypt(encrypted);

        Assert.Equal(original, decrypted);
    }

    [Fact]
    public void Encrypt_ShouldProduceDifferentCiphertext_ForSameInput()
    {
        var encrypted1 = AesGcmEncryption.Encrypt("same text");
        var encrypted2 = AesGcmEncryption.Encrypt("same text");

        Assert.NotEqual(encrypted1, encrypted2);

        // Both should decrypt to the same value
        Assert.Equal(AesGcmEncryption.Decrypt(encrypted1), AesGcmEncryption.Decrypt(encrypted2));
    }

    [Fact]
    public void IsEncrypted_ShouldReturnTrue_ForEncryptedValue()
    {
        var encrypted = AesGcmEncryption.Encrypt("test");
        Assert.True(AesGcmEncryption.IsEncrypted(encrypted));
    }

    [Fact]
    public void IsEncrypted_ShouldReturnFalse_ForPlaintext()
    {
        Assert.False(AesGcmEncryption.IsEncrypted("just plain text"));
        Assert.False(AesGcmEncryption.IsEncrypted("123.456.789-00"));
        Assert.False(AesGcmEncryption.IsEncrypted(null));
        Assert.False(AesGcmEncryption.IsEncrypted(""));
    }

    [Fact]
    public void Encrypt_ShouldHandleEmptyString()
    {
        Assert.Equal("", AesGcmEncryption.Encrypt(""));
        Assert.Null(AesGcmEncryption.Encrypt(null!));
    }

    [Fact]
    public void Decrypt_ShouldHandleEmptyString()
    {
        Assert.Equal("", AesGcmEncryption.Decrypt(""));
        Assert.Null(AesGcmEncryption.Decrypt(null!));
    }

    [Fact]
    public void Encrypt_ShouldHandleUnicodeText()
    {
        var original = "Rua São Paulo, 123 — João";
        var encrypted = AesGcmEncryption.Encrypt(original);
        var decrypted = AesGcmEncryption.Decrypt(encrypted);

        Assert.Equal(original, decrypted);
    }

    [Fact]
    public void Decrypt_ShouldThrow_ForTamperedCiphertext()
    {
        var encrypted = AesGcmEncryption.Encrypt("test data");
        var parts = encrypted.Split(':');

        // Tamper with the ciphertext
        var ciphertextBytes = Convert.FromBase64String(parts[2]);
        ciphertextBytes[0] ^= 0xFF;
        var tampered = $"{parts[0]}:{parts[1]}:{Convert.ToBase64String(ciphertextBytes)}";

        Assert.ThrowsAny<Exception>(() => AesGcmEncryption.Decrypt(tampered));
    }
}
