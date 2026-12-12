using System;
using System.IO;
using System.Text;
using RengaSecurity.Core.Security;
using Xunit;

namespace RengaSecurity.Tests;

/// <summary>
/// Requirement: protect the audit report from substitution. A single character
/// change anywhere in the file must be detected by the SHA-256 sidecar check.
/// </summary>
public sealed class Sha256IntegrityTests : IDisposable
{
    private readonly string _directory;
    private readonly string _file;

    public Sha256IntegrityTests()
    {
        _directory = Path.Combine(Path.GetTempPath(), "rengasec_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_directory);
        _file = Path.Combine(_directory, "audit_report.json");
    }

    public void Dispose()
    {
        try
        {
            Directory.Delete(_directory, recursive: true);
        }
        catch (IOException)
        {
            // Best-effort cleanup.
        }
    }

    [Fact]
    public void VerifyFile_UntouchedFile_ReturnsTrue()
    {
        File.WriteAllText(_file, "{\"objectCount\":1}", new UTF8Encoding(false));
        Sha256Hasher.WriteChecksum(_file);

        Assert.True(Sha256Hasher.VerifyFile(_file));
    }

    [Fact]
    public void VerifyFile_OneCharacterChanged_ReturnsFalse()
    {
        File.WriteAllText(_file, "{\"objectCount\":1}", new UTF8Encoding(false));
        Sha256Hasher.WriteChecksum(_file);

        // Tamper: flip a single character of the report.
        File.WriteAllText(_file, "{\"objectCount\":2}", new UTF8Encoding(false));

        Assert.False(Sha256Hasher.VerifyFile(_file));
    }

    [Fact]
    public void ComputeFileHex_IsDeterministic_LowercaseHex()
    {
        File.WriteAllText(_file, "stable", new UTF8Encoding(false));

        var first = Sha256Hasher.ComputeFileHex(_file);
        var second = Sha256Hasher.ComputeFileHex(_file);

        Assert.Equal(first, second);
        Assert.Equal(64, first.Length);
        Assert.Equal(first.ToLowerInvariant(), first);
    }

    [Fact]
    public void ReadExpectedHash_MissingSidecar_Throws()
    {
        Assert.Throws<SecureException>(() =>
            Sha256Hasher.ReadExpectedHash(Path.Combine(_directory, "missing.sha256")));
    }
}
