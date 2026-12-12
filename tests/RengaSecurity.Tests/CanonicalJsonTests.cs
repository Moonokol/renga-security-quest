using System;
using System.IO;
using System.Text;
using RengaSecurity.Core.Audit;
using RengaSecurity.Core.Report;
using RengaSecurity.Core.Security;
using Xunit;

namespace RengaSecurity.Tests;

/// <summary>
/// Этап 3 ТЗ: каноническая форма (рекурсивная сортировка ключей, компактные
/// разделители, UTF-8 без BOM) и формат report.sha256 (lowercase hex без пробелов).
/// </summary>
public sealed class CanonicalJsonTests : IDisposable
{
    private readonly string _directory;

    public CanonicalJsonTests()
    {
        _directory = Path.Combine(Path.GetTempPath(), "rengasec_canon_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_directory);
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
    public void CanonicalForm_SortsKeysRecursively_AndIsCompact()
    {
        var report = new SecurityReport();
        report.TopSecret.Add(new TopSecretEntry(2, "B"));
        report.TopSecret.Add(new TopSecretEntry(1, "A"));
        report.VulnerableObjects.Add(new VulnerableObjectEntry(1, "A"));

        var json = CanonicalJson.Serialize(report);

        // Ключи верхнего уровня отсортированы: top_secret < vulnerable_objects.
        Assert.StartsWith("{\"top_secret\":", json);
        // Ключи элементов отсортированы: id < issue < name.
        Assert.Contains("{\"id\":1,\"issue\":\"Missing Encryption\",\"name\":\"A\"}", json);
        // Компактные разделители: никаких пробелов после ':' и ','.
        Assert.DoesNotContain(": ", json);
        Assert.DoesNotContain(", ", json);
        Assert.DoesNotContain("\n", json);
    }

    [Fact]
    public void CanonicalForm_IsDeterministic()
    {
        var report = new SecurityReport();
        report.TopSecret.Add(new TopSecretEntry(1, "Стена"));

        Assert.Equal(CanonicalJson.Serialize(report), CanonicalJson.Serialize(report));
    }

    [Fact]
    public void WrittenReport_HasNoBom_AndMatchesPlainHexChecksum()
    {
        var report = new SecurityReport();
        report.TopSecret.Add(new TopSecretEntry(1, "Стена"));
        report.VulnerableObjects.Add(new VulnerableObjectEntry(1, "Стена"));

        var path = Path.Combine(_directory, SecurityReport.DefaultFileName);
        var checksumPath = Path.Combine(_directory, SecurityReport.DefaultChecksumFileName);

        AuditReportWriter.Write(report, path);
        var hash = Sha256Hasher.WriteChecksum(path, checksumPath, plainHex: true);

        var bytes = File.ReadAllBytes(path);
        Assert.False(bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF);

        var checksum = File.ReadAllText(checksumPath);
        Assert.Equal(hash, checksum);
        Assert.Equal(64, checksum.Length);
        Assert.Equal(checksum.ToLowerInvariant(), checksum);
        Assert.DoesNotContain(" ", checksum);

        Assert.True(Sha256Hasher.VerifyFile(path, checksumPath));
    }

    [Fact]
    public void TamperedReport_FailsVerification()
    {
        var report = new SecurityReport();
        report.TopSecret.Add(new TopSecretEntry(1, "Стена"));

        var path = Path.Combine(_directory, SecurityReport.DefaultFileName);
        var checksumPath = Path.Combine(_directory, SecurityReport.DefaultChecksumFileName);

        AuditReportWriter.Write(report, path);
        Sha256Hasher.WriteChecksum(path, checksumPath, plainHex: true);

        var tampered = File.ReadAllText(path).Replace("\"id\":1", "\"id\":999");
        File.WriteAllText(path, tampered, new UTF8Encoding(false));

        Assert.False(Sha256Hasher.VerifyFile(path, checksumPath));
    }

    [Fact]
    public void SchemaViolation_VulnerableWithoutTopSecret_IsRejected()
    {
        var report = new SecurityReport();
        report.VulnerableObjects.Add(new VulnerableObjectEntry(5, "X"));

        Assert.Throws<SecureException>(() => report.Validate());
    }

    [Fact]
    public void SchemaViolation_DuplicateIds_AreRejected()
    {
        var report = new SecurityReport();
        report.TopSecret.Add(new TopSecretEntry(1, "A"));
        report.TopSecret.Add(new TopSecretEntry(1, "A"));

        Assert.Throws<SecureException>(() => report.Validate());
    }

    [Fact]
    public void SchemaViolation_WrongIssue_IsRejected()
    {
        var report = new SecurityReport();
        report.TopSecret.Add(new TopSecretEntry(1, "A"));
        report.VulnerableObjects.Add(new VulnerableObjectEntry(1, "A") { Issue = "Other" });

        Assert.Throws<SecureException>(() => report.Validate());
    }

    [Fact]
    public void Read_InvalidJson_ThrowsSecureException()
    {
        var path = Path.Combine(_directory, "bad.json");
        File.WriteAllText(path, "{ broken", new UTF8Encoding(false));

        Assert.Throws<SecureException>(() => AuditReportWriter.Read(path));
    }
}
