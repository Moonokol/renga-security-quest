using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RengaSecurity.Core.Audit;
using RengaSecurity.Core.Connector;
using RengaSecurity.Core.Report;
using RengaSecurity.Core.Security;

namespace RengaSecurity.Core.Validation;

/// <summary>Одно расхождение, найденное валидатором.</summary>
public sealed class ValidationIssue
{
    public string Code { get; init; } = string.Empty;

    public string Message { get; init; } = string.Empty;

    public override string ToString() => $"[{Code}] {Message}";
}

/// <summary>Результат валидации отчёта или модели.</summary>
public sealed class ValidationResult
{
    public IReadOnlyList<ValidationIssue> Issues { get; init; } = Array.Empty<ValidationIssue>();

    public bool IsValid => Issues.Count == 0;
}

/// <summary>
/// Бонусный валидатор (ТЗ «Надежность и воспроизводимость»):
/// — проверка отчёта (.json): схема, целостность SHA-256, соответствие модели;
/// — проверка модели (.rnp): появление/исчезновение объектов и ручные изменения
///   свойств безопасности относительно эталонного снимка.
/// </summary>
public static class ModelValidator
{
    /// <summary>
    /// Проверяет отчёт против модели: все объекты из отчёта должны существовать
    /// и иметь Security_Level = Top_Secret; уязвимые объекты должны быть уязвимы
    /// и сейчас (иначе отчёт устарел).
    /// </summary>
    public static ValidationResult ValidateReportAgainstModel(SecurityReport report, IRengaSession session)
    {
        ArgumentNullException.ThrowIfNull(report);
        ArgumentNullException.ThrowIfNull(session);

        report.Validate();

        var issues = new List<ValidationIssue>();

        if (!session.HasProject)
        {
            issues.Add(new ValidationIssue { Code = "NO_PROJECT", Message = "Проект Renga не открыт." });
            return new ValidationResult { Issues = issues };
        }

        var objects = session.Model.SnapshotObjects().ToDictionary(o => o.Id);

        foreach (var entry in report.TopSecret)
        {
            if (!objects.TryGetValue(entry.Id, out var snapshot))
            {
                issues.Add(new ValidationIssue
                {
                    Code = "MISSING_OBJECT",
                    Message = $"Объект id={entry.Id} из отчёта отсутствует в модели.",
                });
                continue;
            }

            var level = PropertyResolver.ResolveTrimmedValue(
                snapshot.Properties, SecurityReport.PropertyNames.SecurityLevel);

            if (!string.Equals(level, SecurityReport.Values.TopSecret, StringComparison.OrdinalIgnoreCase))
            {
                issues.Add(new ValidationIssue
                {
                    Code = "LEVEL_CHANGED",
                    Message = $"Объект id={entry.Id}: Security_Level изменён вручную (текущее '{level ?? "<пусто>"}').",
                });
            }
        }

        foreach (var entry in report.VulnerableObjects)
        {
            if (!objects.TryGetValue(entry.Id, out var snapshot))
            {
                continue; // уже отражено в MISSING_OBJECT
            }

            var encryption = PropertyResolver.Resolve(
                snapshot.Properties, SecurityReport.PropertyNames.EncryptionStatus);

            if (!ModelAuditor.IsEncryptionMissing(encryption))
            {
                issues.Add(new ValidationIssue
                {
                    Code = "STALE_VULNERABILITY",
                    Message = $"Объект id={entry.Id} больше не уязвим — отчёт устарел или модель изменена.",
                });
            }
        }

        // Обратная проверка: в модели могли появиться новые Top_Secret, которых нет в отчёте.
        var reported = new HashSet<int>(report.TopSecret.Select(e => e.Id));
        foreach (var snapshot in objects.Values)
        {
            var level = PropertyResolver.ResolveTrimmedValue(
                snapshot.Properties, SecurityReport.PropertyNames.SecurityLevel);

            if (string.Equals(level, SecurityReport.Values.TopSecret, StringComparison.OrdinalIgnoreCase) &&
                !reported.Contains(snapshot.Id))
            {
                issues.Add(new ValidationIssue
                {
                    Code = "UNREPORTED_OBJECT",
                    Message = $"В модели появился Top_Secret объект id={snapshot.Id}, которого нет в отчёте.",
                });
            }
        }

        return new ValidationResult { Issues = issues };
    }

    /// <summary>
    /// Сравнивает два снимка модели (эталон «до» и текущее состояние «после»):
    /// новые/удалённые объекты и ручные изменения свойств безопасности.
    /// </summary>
    public static ValidationResult CompareSnapshots(
        IReadOnlyList<ModelObjectSnapshot> baseline,
        IReadOnlyList<ModelObjectSnapshot> current)
    {
        ArgumentNullException.ThrowIfNull(baseline);
        ArgumentNullException.ThrowIfNull(current);

        var issues = new List<ValidationIssue>();
        var before = baseline.ToDictionary(o => o.Id);
        var after = current.ToDictionary(o => o.Id);

        foreach (var id in after.Keys.Except(before.Keys).OrderBy(i => i))
        {
            issues.Add(new ValidationIssue
            {
                Code = "OBJECT_ADDED",
                Message = $"В модели появился новый объект id={id} ('{after[id].Name}').",
            });
        }

        foreach (var id in before.Keys.Except(after.Keys).OrderBy(i => i))
        {
            issues.Add(new ValidationIssue
            {
                Code = "OBJECT_REMOVED",
                Message = $"Объект id={id} ('{before[id].Name}') удалён из модели.",
            });
        }

        foreach (var id in before.Keys.Intersect(after.Keys).OrderBy(i => i))
        {
            foreach (var propertyName in new[]
                     {
                         SecurityReport.PropertyNames.SecurityLevel,
                         SecurityReport.PropertyNames.EncryptionStatus,
                     })
            {
                var oldProperty = PropertyResolver.Resolve(before[id].Properties, propertyName);
                var newProperty = PropertyResolver.Resolve(after[id].Properties, propertyName);

                var oldValue = oldProperty?.HasValue == true ? oldProperty.Value?.Trim() : null;
                var newValue = newProperty?.HasValue == true ? newProperty.Value?.Trim() : null;

                if (!string.Equals(oldValue, newValue, StringComparison.Ordinal))
                {
                    issues.Add(new ValidationIssue
                    {
                        Code = "PROPERTY_CHANGED",
                        Message = $"Объект id={id}, свойство {propertyName}: " +
                                  $"'{oldValue ?? "<пусто>"}' → '{newValue ?? "<пусто>"}'.",
                    });
                }
            }
        }

        return new ValidationResult { Issues = issues };
    }
}

/// <summary>
/// Откат модели к резервной копии (бонус ТЗ). Копия проверяется по расширению
/// и существованию; перед перезаписью текущей версии создаётся её копия,
/// чтобы откат сам был обратимым.
/// </summary>
public static class ModelRestore
{
    public static string Restore(string backupPath, string projectPath)
    {
        var backup = PathValidator.ValidateExistingProject(backupPath);
        var target = PathValidator.ValidateExistingProject(projectPath);

        if (string.Equals(backup, target, StringComparison.OrdinalIgnoreCase))
        {
            throw new SecureException("Резервная копия и целевой файл совпадают; откат не требуется.");
        }

        // Сохраняем текущее состояние перед откатом (откат обратим).
        var safetyCopy = ProjectBackup.Create(target);

        File.Copy(backup, target, overwrite: true);
        return safetyCopy;
    }
}
