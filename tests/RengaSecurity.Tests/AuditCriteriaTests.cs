using System;
using System.Collections.Generic;
using System.Linq;
using RengaSecurity.Core.Audit;
using RengaSecurity.Core.Report;
using RengaSecurity.Tests.Fakes;
using Xunit;

namespace RengaSecurity.Tests;

/// <summary>
/// Этапы 1–2 ТЗ: отбор Top_Secret, критерии уязвимости Encryption_Status
/// (отсутствует / пусто / пробелы / None без учёта регистра), дубликаты
/// свойств, fallback Object_<id> и устойчивость к закрытому проекту.
/// </summary>
public sealed class AuditCriteriaTests
{
    private static PropertySnapshot Prop(string name, string? value, bool hasValue = true, string? id = null)
        => new()
        {
            Id = id ?? Guid.NewGuid().ToString("D"),
            Name = name,
            Type = "PropertyType_String",
            HasValue = hasValue,
            Value = hasValue ? value : null,
        };

    private static ModelObjectSnapshot Object(
        int id,
        string name,
        string? securityLevel,
        string? encryption,
        bool encryptionAssigned = true)
    {
        var snapshot = new ModelObjectSnapshot { Id = id, Name = name };

        if (securityLevel is not null)
        {
            snapshot.Properties.Add(Prop(SecurityReport.PropertyNames.SecurityLevel, securityLevel));
        }

        if (encryption is not null || encryptionAssigned)
        {
            snapshot.Properties.Add(Prop(
                SecurityReport.PropertyNames.EncryptionStatus, encryption, encryptionAssigned));
        }

        return snapshot;
    }

    private static SecurityReport Audit(params ModelObjectSnapshot[] objects)
    {
        var session = new FakeRengaSession(new FakeModelAccessor(objects));
        return new ModelAuditor(session).BuildReport();
    }

    [Fact]
    public void Stage1_SelectsOnlyTopSecret()
    {
        var report = Audit(
            Object(1, "A", "Top_Secret", "AES-256"),
            Object(2, "B", "Confidential", "None"),
            Object(3, "C", "Public", "AES-256"),
            Object(4, "D", null, "None"));

        Assert.Single(report.TopSecret);
        Assert.Equal(1, report.TopSecret[0].Id);
    }

    [Theory]
    [InlineData("None")]
    [InlineData("none")]
    [InlineData("NONE")]
    [InlineData("")]
    [InlineData("   ")]
    public void Stage2_MissingEncryptionCriteria(string encryption)
    {
        var report = Audit(Object(10, "Wall", "Top_Secret", encryption));

        Assert.Single(report.VulnerableObjects);
        Assert.Equal(10, report.VulnerableObjects[0].Id);
        Assert.Equal("Missing Encryption", report.VulnerableObjects[0].Issue);
    }

    [Fact]
    public void Stage2_AbsentProperty_IsVulnerable()
    {
        var report = Audit(Object(11, "Wall", "Top_Secret", null, encryptionAssigned: false));

        Assert.Single(report.VulnerableObjects);
        Assert.Equal(11, report.VulnerableObjects[0].Id);
    }

    [Fact]
    public void Stage2_UnassignedProperty_IsVulnerable()
    {
        // Свойство присутствует у объекта, но HasValue == false.
        var report = Audit(Object(12, "Wall", "Top_Secret", "ignored", encryptionAssigned: false));

        Assert.Single(report.VulnerableObjects);
    }

    [Fact]
    public void Stage2_EncryptedObject_IsNotVulnerable()
    {
        var report = Audit(Object(13, "Wall", "Top_Secret", "AES-256"));

        Assert.Single(report.TopSecret);
        Assert.Empty(report.VulnerableObjects);
    }

    [Fact]
    public void Stage2_EmptyName_UsesFallback()
    {
        var report = Audit(Object(14, "   ", "Top_Secret", "None"));

        Assert.Equal("Object_14", report.TopSecret[0].Name);
        Assert.Equal("Object_14", report.VulnerableObjects[0].Name);
    }

    [Fact]
    public void DuplicateProperties_PopulatedCopyWins()
    {
        // Ловушка реальной модели: два GUID одного имени, значение только у одного.
        var snapshot = new ModelObjectSnapshot { Id = 100016, Name = "Стена" };
        snapshot.Properties.Add(Prop("Security_Level", null, hasValue: false));
        snapshot.Properties.Add(Prop("Security_Level", "Top_Secret"));
        snapshot.Properties.Add(Prop("Encryption_Status", "None"));
        snapshot.Properties.Add(Prop("Encryption_Status", null, hasValue: false));

        var report = Audit(snapshot);

        Assert.Single(report.TopSecret);
        Assert.Single(report.VulnerableObjects);
        Assert.Equal(100016, report.VulnerableObjects[0].Id);
    }

    [Fact]
    public void DuplicateProperties_EmptyCopyFirst_DoesNotHideRealValue()
    {
        // Пустая копия идёт ПЕРВОЙ — наивный поиск по имени дал бы ложный вердикт.
        var snapshot = new ModelObjectSnapshot { Id = 100019, Name = "Стена" };
        snapshot.Properties.Add(Prop("Security_Level", null, hasValue: false));
        snapshot.Properties.Add(Prop("Encryption_Status", null, hasValue: false));
        snapshot.Properties.Add(Prop("Security_Level", "Top_Secret"));
        snapshot.Properties.Add(Prop("Encryption_Status", "AES-256"));

        var report = Audit(snapshot);

        Assert.Single(report.TopSecret);
        Assert.Empty(report.VulnerableObjects);
    }

    [Fact]
    public void NoProject_ReturnsEmptyValidReport_DoesNotThrow()
    {
        var session = new FakeRengaSession(new FakeModelAccessor(Array.Empty<ModelObjectSnapshot>()))
        {
            HasProject = false,
        };

        var report = new ModelAuditor(session).BuildReport();

        Assert.Empty(report.TopSecret);
        Assert.Empty(report.VulnerableObjects);
        report.Validate();
    }

    [Fact]
    public void NoSecurityPropertyAnywhere_ReturnsEmptyReport()
    {
        var snapshot = new ModelObjectSnapshot { Id = 1, Name = "Level" };
        snapshot.Properties.Add(Prop("Примечание", "text"));

        var report = Audit(snapshot);

        Assert.Empty(report.TopSecret);
        Assert.Empty(report.VulnerableObjects);
    }

    [Fact]
    public void Report_IsSortedById_AndMatchesAnswerKeyShape()
    {
        var report = Audit(
            Object(100021, "Стена: 200,00 мм", "Top_Secret", "AES-256"),
            Object(100016, "Стена: 200,00 мм", "Top_Secret", "None"),
            Object(100019, "Стена: 200,00 мм", "Top_Secret", "AES-256"),
            Object(100017, "Стена: 200,00 мм", "Top_Secret", "None"));

        Assert.Equal(
            new[] { 100016, 100017, 100019, 100021 },
            report.TopSecret.Select(e => e.Id).ToArray());
        Assert.Equal(
            new[] { 100016, 100017 },
            report.VulnerableObjects.Select(e => e.Id).ToArray());
    }
}
