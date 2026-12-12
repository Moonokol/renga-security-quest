using System;
using System.Text;
using RengaSecurity.Core.Security;
using Xunit;

namespace RengaSecurity.Tests;

/// <summary>
/// Requirement: AES-256-GCM round-trips correctly and rejects wrong keys or
/// tampered payloads. The key is always supplied by the caller (never hardcoded).
/// </summary>
public sealed class AesGcmTests
{
    private static byte[] Key(byte seed)
    {
        var key = new byte[AesGcmCipher.KeySize];
        for (var i = 0; i < key.Length; i++)
        {
            key[i] = (byte)(seed + i);
        }

        return key;
    }

    [Fact]
    public void EncryptThenDecrypt_ReturnsOriginalPlaintext()
    {
        var key = Key(1);
        var plaintext = Encoding.UTF8.GetBytes("audit_report.json contents");

        var payload = AesGcmCipher.Encrypt(key, plaintext);
        var decrypted = AesGcmCipher.Decrypt(key, payload);

        Assert.Equal(plaintext, decrypted);
        Assert.NotEqual(plaintext, payload);
    }

    [Fact]
    public void Encrypt_UsesFreshNonce_SoSameInputDiffers()
    {
        var key = Key(2);
        var plaintext = Encoding.UTF8.GetBytes("same plaintext");

        var first = AesGcmCipher.Encrypt(key, plaintext);
        var second = AesGcmCipher.Encrypt(key, plaintext);

        // A random nonce per message means identical input produces different output.
        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Decrypt_WrongKey_ThrowsSecureException()
    {
        var payload = AesGcmCipher.Encrypt(Key(3), Encoding.UTF8.GetBytes("secret"));

        Assert.Throws<SecureException>(() => AesGcmCipher.Decrypt(Key(4), payload));
    }

    [Fact]
    public void Decrypt_TamperedCiphertext_ThrowsSecureException()
    {
        var key = Key(5);
        var payload = AesGcmCipher.Encrypt(key, Encoding.UTF8.GetBytes("secret"));

        // Flip the last byte (inside the ciphertext).
        payload[payload.Length - 1] ^= 0xFF;

        Assert.Throws<SecureException>(() => AesGcmCipher.Decrypt(key, payload));
    }

    [Fact]
    public void Encrypt_InvalidKeyLength_Throws()
    {
        var tooShort = new byte[16];
        Assert.Throws<SecureException>(() =>
            AesGcmCipher.Encrypt(tooShort, Encoding.UTF8.GetBytes("x")));
    }

    [Fact]
    public void Decrypt_TruncatedPayload_ThrowsSecureException()
    {
        var key = Key(6);
        var payload = AesGcmCipher.Encrypt(key, Encoding.UTF8.GetBytes("secret"));
        var truncated = new byte[10];
        Array.Copy(payload, truncated, truncated.Length);

        Assert.Throws<SecureException>(() => AesGcmCipher.Decrypt(key, truncated));
    }
}
