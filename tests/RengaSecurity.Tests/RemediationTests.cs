using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using RengaSecurity.Core.Audit;
using RengaSecurity.Core.Patching;
using RengaSecurity.Core.Report;
using RengaSecurity.Core.Security;
using RengaSecurity.Tests.Fakes;
using Xunit;

namespace RengaSecurity.Tests;

/// <summary>
/// Этап 4 ТЗ: исправление только по проверенному отчёту, валидация перед
/// изменением, транзакционность, идемпотентность и журнал «было → стало».
/// </summary>
public sealed class RemediationTests : IDisposable
{
    private readonly string _directory;
    private readonly string _reportPath;
    private readonly string _checksumPath;

    public RemediationTests()
    {
        _directory = Path.Combine(Path.GetTempPath(), "rengasec_rem_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_directory);
        _reportPath = Path.Combine(_directory, SecurityReport.DefaultFileName);
        _checksumPath = Path.Combine(_directory, SecurityReport.DefaultChecksumFileName);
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

    private static PropertySnapshot Prop(string name, string? value, bool hasValue = true)
        => new()
        {
            Id = Guid.NewGuid().ToString("D"),
            Name = name,
            Type = "PropertyType_String",
            HasValue = hasValue,
            Value = hasValue ? value : null,
        };

    private static ModelObjectSnapshot Wall(int id, string encryption = "None")
    {
        var snapshot = new ModelObjectSnapshot { Id = id, Name = $"Стена {id}" };
        snapshot.Properties.Add(Prop(SecurityReport.PropertyNames.SecurityLevel, "Top_Secret"));
        snapshot.Properties.Add(Prop(SecurityReport.PropertyNames.EncryptionStatus, encryption));
        return snapshot;
    }

    private void WriteVerifiedReport(SecurityReport report)
    {
        AuditReportWriter.Write(report, _reportPath);
        Sha256Hasher.WriteChecksum(_reportPath, _checksumPath, plainHex: true);
    }

    private static SecurityReport ReportFor(params int[] ids)
    {
        var report = new SecurityReport();
        foreach (var id in ids)
        {
            report.TopSecret.Add(new TopSecretEntry(id, $"Стена {id}"));
            report.VulnerableObjects.Add(new VulnerableObjectEntry(id, $"Стена {id}"));
        }

        return report;
    }

    private static (FakeRengaSession session, RemediationService service) BuildSut(params ModelObjectSnapshot[] objects)
    {
        var session = new FakeRengaSession(new FakeModelAccessor(objects));
        return (session, new RemediationService(session));
    }

    [Fact]
    public void Patch_VerifiedReport_SetsAes256InsideTransaction()
    {
        var (session, service) = BuildSut(Wall(1), Wall(2, "AES-256"));
        WriteVerifiedReport(ReportFor(1));

        var result = service.Patch("model.rnp", _reportPath, _checksumPath, createBackup: false);

        Assert.Equal(1, result.Updated);
        Assert.NotNull(session.LastTransaction);
        Assert.True(session.LastTransaction!.IsCommitted);
        Assert.False(session.LastTransaction.WasRolledBack);
        Assert.True(session.SaveCalled);

        var snapshot = session.Model.FindObject(1)!;
        var encryption = PropertyResolver.ResolveTrimmedValue(
            snapshot.Properties, SecurityReport.PropertyNames.EncryptionStatus);
        Assert.Equal("AES-256", encryption);

        // Объект вне отчёта не тронут.
        Assert.Single(((FakeModelAccessor)session.Model).WriteCalls);
    }

    [Fact]
    public void Patch_TamperedReport_IsRejected_NoTransaction()
    {
        var (session, service) = BuildSut(Wall(1));
        WriteVerifiedReport(ReportFor(1));

        // Подмена: ручное изменение отчёта после подписи.
        File.WriteAllText(_reportPath, "{\"top_secret\":[],\"vulnerable_objects\":[]}", new UTF8Encoding(false));

        var exception = Assert.Throws<SecureException>(
            () => service.Patch("model.rnp", _reportPath, _checksumPath, createBackup: false));

        Assert.Equal("[SECURITY ALERT] Отчет был скомпрометирован!", exception.Message);
        Assert.Null(session.LastTransaction);
        Assert.False(session.SaveCalled);
    }

    [Fact]
    public void Patch_MissingChecksum_IsRejected()
    {
        var (session, service) = BuildSut(Wall(1));
        AuditReportWriter.Write(ReportFor(1), _reportPath);

        Assert.Throws<SecureException>(
            () => service.Patch("model.rnp", _reportPath, _checksumPath, createBackup: false));
        Assert.Null(session.LastTransaction);
    }

    [Fact]
    public void Patch_MissingReportFile_IsRejected()
    {
        var (_, service) = BuildSut(Wall(1));

        Assert.Throws<SecureException>(
            () => service.Patch("model.rnp", _reportPath, _checksumPath, createBackup: false));
    }

    [Fact]
    public void Patch_ObjectNotInModel_IsRejected_BeforeTransaction()
    {
        var (session, service) = BuildSut(Wall(1));
        WriteVerifiedReport(ReportFor(1, 999));

        var exception = Assert.Throws<SecureException>(
            () => service.Patch("model.rnp", _reportPath, _checksumPath, createBackup: false));

        Assert.Contains("999", exception.Message);
        Assert.Null(session.LastTransaction);
        Assert.False(session.SaveCalled);
    }

    [Fact]
    public void Patch_ObjectWithoutTopSecret_IsRejected()
    {
        var notSecret = Wall(1);
        notSecret.Properties.First(p => p.Name == SecurityReport.PropertyNames.SecurityLevel).Value = "Public";

        var (session, service) = BuildSut(notSecret);
        WriteVerifiedReport(ReportFor(1));

        Assert.Throws<SecureException>(
            () => service.Patch("model.rnp", _reportPath, _checksumPath, createBackup: false));
        Assert.Null(session.LastTransaction);
    }

    [Fact]
    public void Patch_SecondRun_IsIdempotent_NoChangesNoSave()
    {
        var (session, service) = BuildSut(Wall(1));
        WriteVerifiedReport(ReportFor(1));

        var first = service.Patch("model.rnp", _reportPath, _checksumPath, createBackup: false);
        Assert.Equal(1, first.Updated);

        var second = service.Patch("model.rnp", _reportPath, _checksumPath, createBackup: false);

        Assert.Equal(0, second.Updated);
        Assert.Equal(1, second.AlreadyCompliant);
        Assert.Equal(1, session.SaveCalls); // повторный запуск не сохраняет модель
    }

    [Fact]
    public void Patch_ArtificialError_RollsBackAndDoesNotSave()
    {
        var (session, service) = BuildSut(Wall(1), Wall(2));
        WriteVerifiedReport(ReportFor(1, 2));

        ((FakeModelAccessor)session.Model).FailOnObjectIds.Add(2);

        var exception = Assert.Throws<SecureException>(
            () => service.Patch("model.rnp", _reportPath, _checksumPath, createBackup: false));

        Assert.NotNull(session.LastTransaction);
        Assert.True(session.LastTransaction!.WasRolledBack);
        Assert.False(session.LastTransaction.IsCommitted);
        Assert.False(session.SaveCalled);
        Assert.DoesNotContain("Artificial failure", exception.Message);
    }

    [Fact]
    public void Patch_LogsBeforeAfter_PerObject()
    {
        var (session, service) = BuildSut(Wall(1));
        WriteVerifiedReport(ReportFor(1));

        var result = service.Patch("model.rnp", _reportPath, _checksumPath, createBackup: false);

        var entry = Assert.Single(result.Entries);
        Assert.Equal("None", entry.PreviousValue);
        Assert.Equal("AES-256", entry.NewValue);
        Assert.Contains("было='None' → стало='AES-256'", entry.ToLogLine());
    }

    [Fact]
    public void Patch_NoProject_IsRejected()
    {
        var (session, service) = BuildSut(Wall(1));
        session.HasProject = false;
        WriteVerifiedReport(ReportFor(1));

        Assert.Throws<SecureException>(
            () => service.Patch("model.rnp", _reportPath, _checksumPath, createBackup: false));
    }

    [Fact]
    public void Patch_EmptyVulnerableList_IsNoOp()
    {
        var (session, service) = BuildSut(Wall(1, "AES-256"));
        var report = new SecurityReport();
        report.TopSecret.Add(new TopSecretEntry(1, "Стена 1"));
        WriteVerifiedReport(report);

        var result = service.Patch("model.rnp", _reportPath, _checksumPath, createBackup: false);

        Assert.Equal(0, result.ReportTargets);
        Assert.Null(session.LastTransaction);
        Assert.False(session.SaveCalled);
    }

    [Fact]
    public void Patch_InvalidJson_IsRejected()
    {
        var (session, service) = BuildSut(Wall(1));
        File.WriteAllText(_reportPath, "{ not json", new UTF8Encoding(false));
        Sha256Hasher.WriteChecksum(_reportPath, _checksumPath, plainHex: true);

        Assert.Throws<SecureException>(
            () => service.Patch("model.rnp", _reportPath, _checksumPath, createBackup: false));
        Assert.Null(session.LastTransaction);
    }
}
