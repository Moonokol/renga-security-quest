using System;
using System.Collections.Generic;
using System.IO;
using RengaSecurity.Core.Audit;
using RengaSecurity.Core.Patching;
using RengaSecurity.Core.Report;
using RengaSecurity.Core.Security;
using RengaSecurity.Tests.Fakes;
using Xunit;

namespace RengaSecurity.Tests;

/// <summary>
/// Требование: любая модификация BIM-модели выполняется внутри транзакции,
/// искусственная ошибка во время исправления откатывает транзакцию,
/// модель остаётся неизменной и проект не сохраняется.
/// </summary>
public sealed class TransactionRollbackTests : IDisposable
{
    private readonly string _directory;
    private readonly string _reportPath;
    private readonly string _checksumPath;

    public TransactionRollbackTests()
    {
        _directory = Path.Combine(Path.GetTempPath(), "rengasec_tx_" + Guid.NewGuid().ToString("N"));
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

    private (FakeRengaSession session, RemediationService service) BuildSut()
    {
        var snapshot = new ModelObjectSnapshot { Id = 1, Name = "Vulnerable object" };
        snapshot.Properties.Add(new PropertySnapshot
        {
            Id = Guid.NewGuid().ToString("D"),
            Name = SecurityReport.PropertyNames.SecurityLevel,
            Type = "PropertyType_String",
            HasValue = true,
            Value = "Top_Secret",
        });
        snapshot.Properties.Add(new PropertySnapshot
        {
            Id = Guid.NewGuid().ToString("D"),
            Name = SecurityReport.PropertyNames.EncryptionStatus,
            Type = "PropertyType_String",
            HasValue = true,
            Value = "None",
        });

        var session = new FakeRengaSession(new FakeModelAccessor(new[] { snapshot }));

        var report = new SecurityReport();
        report.TopSecret.Add(new TopSecretEntry(1, "Vulnerable object"));
        report.VulnerableObjects.Add(new VulnerableObjectEntry(1, "Vulnerable object"));
        AuditReportWriter.Write(report, _reportPath);
        Sha256Hasher.WriteChecksum(_reportPath, _checksumPath, plainHex: true);

        return (session, new RemediationService(session));
    }

    private RemediationResult Patch((FakeRengaSession session, RemediationService service) sut)
        => sut.service.Patch("model.rnp", _reportPath, _checksumPath, createBackup: false);

    [Fact]
    public void Patch_Succeeds_AppliesTransactionAndSaves()
    {
        var sut = BuildSut();

        var result = Patch(sut);

        Assert.NotNull(sut.session.LastTransaction);
        Assert.True(sut.session.LastTransaction!.IsCommitted);
        Assert.False(sut.session.LastTransaction.WasRolledBack);
        Assert.True(sut.session.SaveCalled);
        Assert.Equal(1, result.Updated);
    }

    [Fact]
    public void Patch_ArtificialError_RollsBackAndDoesNotSave()
    {
        var sut = BuildSut();

        // Inject a failure when the vulnerable object (id 1) is remediated.
        ((FakeModelAccessor)sut.session.Model).FailOnObjectIds.Add(1);

        var exception = Assert.Throws<SecureException>(() => Patch(sut));

        Assert.NotNull(sut.session.LastTransaction);
        Assert.True(sut.session.LastTransaction!.WasRolledBack);
        Assert.False(sut.session.LastTransaction.IsCommitted);
        Assert.False(sut.session.SaveCalled);

        // The safe exception must not leak the underlying system exception message/stack.
        Assert.DoesNotContain("Artificial failure", exception.Message);
    }

    [Fact]
    public void Patch_ActiveOperation_IsRejectedBeforeStarting()
    {
        var sut = BuildSut();
        sut.session.ActiveOperation = true;

        Assert.Throws<SecureException>(() => Patch(sut));
        Assert.Null(sut.session.LastTransaction);
    }

    [Fact]
    public void Patch_NoProject_IsRejected()
    {
        var sut = BuildSut();
        sut.session.HasProject = false;

        Assert.Throws<SecureException>(() => Patch(sut));
    }
}
