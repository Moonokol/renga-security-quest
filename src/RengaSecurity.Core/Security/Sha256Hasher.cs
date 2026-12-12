using System;
using System.Buffers;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace RengaSecurity.Core.Security;

/// <summary>
/// SHA-256 checksum generation and verification used to protect the audit
/// report from substitution. Produces a sidecar file compatible with the
/// conventional "sha256sum" text format: "<hex>  <filename>".
/// </summary>
public static class Sha256Hasher
{
    public const string SidecarExtension = ".sha256";

    /// <summary>Computes the lowercase hex SHA-256 of the given bytes.</summary>
    public static string ComputeHex(byte[] data)
    {
        ArgumentNullException.ThrowIfNull(data);
        return Convert.ToHexString(SHA256.HashData(data)).ToLowerInvariant();
    }

    /// <summary>Computes the lowercase hex SHA-256 of the given file.</summary>
    public static string ComputeFileHex(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new SecureException("File path must not be empty.");
        }

        if (!File.Exists(filePath))
        {
            throw new SecureException("The file to hash does not exist.");
        }

        using var stream = File.OpenRead(filePath);
        return Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
    }

    /// <summary>Returns the default sidecar path for a given target file.</summary>
    public static string GetSidecarPath(string targetFile) => targetFile + SidecarExtension;

    /// <summary>
    /// Sidecar по контракту отчёта: report.json → report.sha256
    /// (расширение заменяется, а не добавляется).
    /// </summary>
    public static string GetReportSidecarPath(string reportFile)
        => Path.ChangeExtension(reportFile, SidecarExtension);

    /// <summary>
    /// Writes the SHA-256 sidecar for <paramref name="targetFile"/>
    /// and returns the computed hash. When <paramref name="plainHex"/> is true
    /// the sidecar contains ONLY the lowercase hex digest without spaces
    /// (required for report.sha256 by the hackathon contract).
    /// </summary>
    public static string WriteChecksum(string targetFile, string? sidecarPath = null, bool plainHex = false)
    {
        var hash = ComputeFileHex(targetFile);
        var sidecar = sidecarPath ?? GetSidecarPath(targetFile);
        var content = plainHex
            ? hash
            : $"{hash}  {Path.GetFileName(targetFile)}{Environment.NewLine}";
        File.WriteAllText(sidecar, content, new UTF8Encoding(false));
        return hash;
    }

    /// <summary>Reads the expected hash from a sidecar file.</summary>
    public static string ReadExpectedHash(string sidecarPath)
    {
        if (!File.Exists(sidecarPath))
        {
            throw new SecureException("Checksum sidecar file is missing.");
        }

        var content = File.ReadAllText(sidecarPath).Trim();
        if (content.Length == 0)
        {
            throw new SecureException("Checksum sidecar file is empty.");
        }

        var token = content.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)[0];
        return token.ToLowerInvariant();
    }

    /// <summary>
    /// Verifies that <paramref name="targetFile"/> matches its sidecar checksum.
    /// Any single-character change in the file makes this return false.
    /// </summary>
    public static bool VerifyFile(string targetFile, string? sidecarPath = null)
    {
        var sidecar = sidecarPath ?? GetSidecarPath(targetFile);
        var expected = ReadExpectedHash(sidecar);
        var actual = ComputeFileHex(targetFile);

        // Constant-time comparison to avoid timing side channels.
        return CryptographicOperations.FixedTimeEquals(
            Encoding.ASCII.GetBytes(expected),
            Encoding.ASCII.GetBytes(actual));
    }
}
