using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace RengaSecurity.Core.Security;

/// <summary>
/// Loads secrets strictly from the process environment and, as a fallback,
/// from a local ".env" file. No key or password is ever hardcoded
/// (GOST R 56939-2024). Environment variables always win over the file.
/// </summary>
public sealed class EnvSecretsProvider
{
    public const string AesKeyVariable = "RENGA_AES_KEY";

    private readonly Dictionary<string, string> _fileValues;

    public EnvSecretsProvider(string? envFilePath = null)
    {
        _fileValues = new Dictionary<string, string>(StringComparer.Ordinal);

        if (!string.IsNullOrWhiteSpace(envFilePath) && File.Exists(envFilePath!))
        {
            LoadEnvFile(envFilePath!, _fileValues);
        }
    }

    /// <summary>Returns the value for <paramref name="key"/>, or null when absent.</summary>
    public string? Get(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return null;
        }

        var fromEnvironment = Environment.GetEnvironmentVariable(key);
        if (!string.IsNullOrEmpty(fromEnvironment))
        {
            return fromEnvironment;
        }

        return _fileValues.TryGetValue(key, out var fromFile) ? fromFile : null;
    }

    /// <summary>Returns the value for <paramref name="key"/> or throws a safe exception.</summary>
    public string GetRequired(string key)
    {
        var value = Get(key);
        if (string.IsNullOrEmpty(value))
        {
            throw new SecureException(
                $"Required secret '{key}' is not configured. Set it in the environment or the .env file.");
        }

        SecureLog.RegisterSecret(value);
        return value;
    }

    /// <summary>
    /// Reads an encryption key from <paramref name="key"/> (base64, hex or raw ASCII),
    /// validates its exact length and returns the raw bytes.
    /// </summary>
    public byte[] GetRequiredKey(string key = AesKeyVariable, int sizeBytes = 32)
    {
        var raw = GetRequired(key);

        // A key is ambiguous (a 64-char hex string is also valid base64), so we
        // try every supported encoding and accept the first that yields exactly
        // the requested size. This never silently truncates or pads key material.
        foreach (var candidate in DecodeCandidates(raw))
        {
            if (candidate.Length == sizeBytes)
            {
                return candidate;
            }
        }

        throw new SecureException(
            $"Secret '{key}' does not resolve to a {sizeBytes}-byte key in any supported encoding " +
            "(hex, base64 or raw).");
    }

    /// <summary>Yields the byte arrays a raw secret string could represent.</summary>
    internal static IEnumerable<byte[]> DecodeCandidates(string raw)
    {
        var trimmed = raw.Trim();

        // Hex (even length, hex digits only) - a 64-char hex string is a 32-byte key.
        if (trimmed.Length > 0 && trimmed.Length % 2 == 0 && IsHex(trimmed))
        {
            var hex = new byte[trimmed.Length / 2];
            for (var i = 0; i < hex.Length; i++)
            {
                hex[i] = byte.Parse(
                    trimmed.Substring(i * 2, 2),
                    NumberStyles.HexNumber,
                    CultureInfo.InvariantCulture);
            }

            yield return hex;
        }

        // Base64 (typical for key material).
        byte[]? fromBase64 = null;
        try
        {
            fromBase64 = Convert.FromBase64String(trimmed);
        }
        catch (FormatException)
        {
            // Not base64, skip.
        }

        if (fromBase64 is { Length: > 0 })
        {
            yield return fromBase64;
        }

        // Fallback: raw UTF-8 bytes.
        if (trimmed.Length > 0)
        {
            yield return System.Text.Encoding.UTF8.GetBytes(trimmed);
        }
    }

    private static bool IsHex(string value)
    {
        foreach (var c in value)
        {
            var isHex = (c >= '0' && c <= '9') ||
                        (c >= 'a' && c <= 'f') ||
                        (c >= 'A' && c <= 'F');
            if (!isHex)
            {
                return false;
            }
        }

        return true;
    }

    private static void LoadEnvFile(string path, IDictionary<string, string> target)
    {
        foreach (var rawLine in File.ReadAllLines(path))
        {
            var line = rawLine.Trim();
            if (line.Length == 0 || line.StartsWith('#'))
            {
                continue;
            }

            var separator = line.IndexOf('=');
            if (separator <= 0)
            {
                continue;
            }

            var name = line.Substring(0, separator).Trim();
            var value = line.Substring(separator + 1).Trim().Trim('"', '\'');

            if (name.Length > 0)
            {
                target[name] = value;
            }
        }
    }
}
