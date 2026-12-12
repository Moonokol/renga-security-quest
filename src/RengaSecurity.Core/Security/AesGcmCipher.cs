using System;
using System.IO;
using System.Security.Cryptography;

namespace RengaSecurity.Core.Security;

/// <summary>
/// AES-256-GCM authenticated encryption. Uses a fresh random 96-bit nonce
/// per message (never reused) and a 128-bit authentication tag. The key is
/// supplied by the caller (loaded from the environment), never hardcoded.
///
/// Payload layout: magic(5) | version(1) | nonce(12) | tag(16) | ciphertext.
/// </summary>
public static class AesGcmCipher
{
    public const int KeySize = 32;      // AES-256
    public const int NonceSize = 12;    // 96-bit nonce, recommended for GCM
    public const int TagSize = 16;      // 128-bit tag

    private static readonly byte[] Magic = { (byte)'R', (byte)'N', (byte)'S', (byte)'G', (byte)'1' };
    private const byte FormatVersion = 1;
    private const int HeaderSize = 5 + 1; // magic + version

    /// <summary>Encrypts plaintext and returns a self-describing payload.</summary>
    public static byte[] Encrypt(byte[] key, byte[] plaintext, byte[]? associatedData = null)
    {
        ValidateKey(key);
        ArgumentNullException.ThrowIfNull(plaintext);

        var nonce = RandomNumberGenerator.GetBytes(NonceSize);
        var ciphertext = new byte[plaintext.Length];
        var tag = new byte[TagSize];

        using var aes = new AesGcm(key, TagSize);
        aes.Encrypt(nonce, plaintext, ciphertext, tag, associatedData);

        var result = new byte[HeaderSize + NonceSize + TagSize + ciphertext.Length];
        var offset = 0;

        Buffer.BlockCopy(Magic, 0, result, offset, Magic.Length);
        offset += Magic.Length;
        result[offset++] = FormatVersion;
        Buffer.BlockCopy(nonce, 0, result, offset, NonceSize);
        offset += NonceSize;
        Buffer.BlockCopy(tag, 0, result, offset, TagSize);
        offset += TagSize;
        Buffer.BlockCopy(ciphertext, 0, result, offset, ciphertext.Length);

        return result;
    }

    /// <summary>Decrypts a payload produced by <see cref="Encrypt"/>.</summary>
    public static byte[] Decrypt(byte[] key, byte[] payload, byte[]? associatedData = null)
    {
        ValidateKey(key);
        ArgumentNullException.ThrowIfNull(payload);

        if (payload.Length < HeaderSize + NonceSize + TagSize)
        {
            throw new SecureException("Encrypted payload is truncated or malformed.");
        }

        if (!Magic.AsSpan().SequenceEqual(payload.AsSpan(0, Magic.Length)))
        {
            throw new SecureException("Encrypted payload has an unknown format signature.");
        }

        if (payload[Magic.Length] != FormatVersion)
        {
            throw new SecureException("Encrypted payload uses an unsupported format version.");
        }

        var offset = HeaderSize;
        var nonce = payload.AsSpan(offset, NonceSize).ToArray();
        offset += NonceSize;
        var tag = payload.AsSpan(offset, TagSize).ToArray();
        offset += TagSize;
        var ciphertext = payload.AsSpan(offset).ToArray();

        var plaintext = new byte[ciphertext.Length];
        using var aes = new AesGcm(key, TagSize);

        try
        {
            aes.Decrypt(nonce, ciphertext, tag, plaintext, associatedData);
        }
        catch (CryptographicException)
        {
            // Wrong key or tampered data: report safely without details.
            throw new SecureException(
                "Decryption failed: the key is wrong or the data was modified.");
        }

        return plaintext;
    }

    public static void EncryptFile(byte[] key, string inputFile, string outputFile)
    {
        var plaintext = File.ReadAllBytes(inputFile);
        var payload = Encrypt(key, plaintext);
        File.WriteAllBytes(outputFile, payload);
    }

    public static void DecryptFile(byte[] key, string inputFile, string outputFile)
    {
        var payload = File.ReadAllBytes(inputFile);
        var plaintext = Decrypt(key, payload);
        File.WriteAllBytes(outputFile, plaintext);
    }

    private static void ValidateKey(byte[] key)
    {
        ArgumentNullException.ThrowIfNull(key);
        if (key.Length != KeySize)
        {
            throw new SecureException(
                $"AES-256 requires a {KeySize}-byte key; got {key.Length} bytes.");
        }
    }
}
