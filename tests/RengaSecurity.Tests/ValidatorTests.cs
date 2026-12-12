using System;
using System.Collections.Generic;
using System.Linq;
using RengaSecurity.Core.Audit;
using RengaSecurity.Core.Report;
using RengaSecurity.Core.Validation;
using RengaSecurity.Tests.Fakes;
using Xunit;

namespace RengaSecurity.Tests;

/// <summary>
/// Бонус ТЗ: автовалидация отчёта против модели и сравнение версий модели
/// (появление/удаление объектов, ручные изменения свойств безопасности).
/// </summary>
public sealed class ValidatorTests
{
    private static PropertySnapshot Prop(string name, string? value, bool hasValue = true)
        => new()
        {
            Id = Guid.NewGuid().ToString("D"),
            Name = name,
            Type = "PropertyType_String",
            HasValue = hasValue,
            Value = hasValue ? value : null,
        };

    private static ModelObjectSnapshot Wall(int id, string level = "Top_Secret", string encryption = "None")
    {
        var snapshot = new ModelObjectSnapshot { Id = id, Name = $"Стена {id}" };
        snapshot.Properties.Add(Prop(SecurityReport.PropertyNames.SecurityLevel, level));
        snapshot.Properties.Add(Prop(SecurityReport.PropertyNames.EncryptionStatus, encryption));
        return snapshot;
    }

    private static SecurityReport ReportFor(params ModelObjectSnapshot[] walls)
    {
        var report = new SecurityReport();
        foreach (var wall in walls)
        {
            report.TopSecret.Add(new TopSecretEntry(wall.Id, wall.Name));
            var encryption = PropertyResolver.Resolve(
                wall.Properties, SecurityReport.PropertyNames.EncryptionStatus);
            if (ModelAuditor.IsEncryptionMissing(encryption))
            {
                report.VulnerableObjects.Add(new VulnerableObjectEntry(wall.Id, wall.Name));
            }
        }

        return report;
    }

    private static FakeRengaSession Session(params ModelObjectSnapshot[] objects)
        => new(new FakeModelAccessor(objects));

    [Fact]
    public void MatchingReportAndModel_Passes()
    {
        var wall = Wall(1);
        var result = ModelValidator.ValidateReportAgainstModel(ReportFor(wall), Session(wall));

        Assert.True(result.IsValid);
    }

    [Fact]
    public void ObjectRemovedFromModel_IsDetected()
    {
        var wall = Wall(1);
        var result = ModelValidator.ValidateReportAgainstModel(ReportFor(wall), Session());

        Assert.Contains(result.Issues, i => i.Code == "MISSING_OBJECT");
    }

    [Fact]
    public void ManualSecurityLevelChange_IsDetected()
    {
        var changed = Wall(1, level: "Public");
        var result = ModelValidator.ValidateReportAgainstModel(ReportFor(Wall(1)), Session(changed));

        Assert.Contains(result.Issues, i => i.Code == "LEVEL_CHANGED");
    }

    [Fact]
    public void StaleVulnerability_AfterManualFix_IsDetected()
    {
        var fixedWall = Wall(1, encryption: "AES-256");
        var result = ModelValidator.ValidateReportAgainstModel(ReportFor(Wall(1)), Session(fixedWall));

        Assert.Contains(result.Issues, i => i.Code == "STALE_VULNERABILITY");
    }

    [Fact]
    public void NewTopSecretObjectOutsideReport_IsDetected()
    {
        var result = ModelValidator.ValidateReportAgainstModel(
            ReportFor(Wall(1)), Session(Wall(1), Wall(2)));

        Assert.Contains(result.Issues, i => i.Code == "UNREPORTED_OBJECT");
    }

    [Fact]
    public void CompareSnapshots_DetectsAddedAndRemovedObjects()
    {
        var baseline = new[] { Wall(1), Wall(2) };
        var current = new[] { Wall(2), Wall(3) };

        var result = ModelValidator.CompareSnapshots(baseline, current);

        Assert.Contains(result.Issues, i => i.Code == "OBJECT_ADDED" && i.Message.Contains("id=3"));
        Assert.Contains(result.Issues, i => i.Code == "OBJECT_REMOVED" && i.Message.Contains("id=1"));
    }

    [Fact]
    public void CompareSnapshots_DetectsManualPropertyChange()
    {
        var baseline = new[] { Wall(1) };
        var current = new[] { Wall(1, encryption: "AES-256") };

        var result = ModelValidator.CompareSnapshots(baseline, current);

        var issue = Assert.Single(result.Issues);
        Assert.Equal("PROPERTY_CHANGED", issue.Code);
        Assert.Contains("'None' → 'AES-256'", issue.Message);
    }

    [Fact]
    public void CompareSnapshots_IdenticalModels_Pass()
    {
        var walls = new[] { Wall(1), Wall(2, encryption: "AES-256") };

        Assert.True(ModelValidator.CompareSnapshots(walls, walls).IsValid);
    }
}
