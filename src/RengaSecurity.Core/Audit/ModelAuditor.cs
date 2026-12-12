using System;
using System.Collections.Generic;
using RengaSecurity.Core.Connector;
using RengaSecurity.Core.Report;
using RengaSecurity.Core.Security;

namespace RengaSecurity.Core.Audit;

/// <summary>
/// Аудит модели по Этапам 1 и 2 ТЗ.
///
/// Этап 1: обойти все объекты и отобрать те, у которых строковое пользовательское
/// свойство <c>Security_Level</c> равно <c>Top_Secret</c>.
///
/// Этап 2: среди них отметить уязвимые, у которых <c>Encryption_Status</c>
/// отсутствует, пустое/из пробелов либо равно <c>None</c> (без учёта регистра).
///
/// Аудитор устойчив к отсутствию открытого проекта и к отсутствию свойства в
/// проекте — в этих случаях возвращается пустой (но валидный) отчёт, а не
/// исключение (требование Этапа 1).
/// </summary>
public sealed class ModelAuditor
{
    private readonly IRengaSession _session;
    private readonly SecureLog? _log;

    public ModelAuditor(IRengaSession session, SecureLog? log = null)
    {
        _session = session ?? throw new ArgumentNullException(nameof(session));
        _log = log;
    }

    /// <summary>Строит отчёт по контракту Report_Contract.</summary>
    public SecurityReport BuildReport()
    {
        if (!_session.HasProject)
        {
            _log?.Warn("No Renga project is open; producing an empty report.");
            return new SecurityReport();
        }

        IReadOnlyList<ModelObjectSnapshot> objects;
        try
        {
            objects = _session.Model.SnapshotObjects();
        }
        catch (Exception exception)
        {
            // Модель недоступна — отчёт пустой, приложение не падает.
            _log?.Warn("The model could not be read; producing an empty report. " + SecureLog.Describe(exception));
            return new SecurityReport();
        }

        var report = new SecurityReport();
        var topSecret = new List<TopSecretEntry>();
        var vulnerable = new List<VulnerableObjectEntry>();

        foreach (var modelObject in objects)
        {
            if (modelObject is null)
            {
                continue;
            }

            var level = PropertyResolver.ResolveTrimmedValue(
                modelObject.Properties, SecurityReport.PropertyNames.SecurityLevel);

            if (level is null ||
                !string.Equals(level, SecurityReport.Values.TopSecret, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var entry = new TopSecretEntry(modelObject.Id, modelObject.Name);
            topSecret.Add(entry);

            var encryption = PropertyResolver.Resolve(
                modelObject.Properties, SecurityReport.PropertyNames.EncryptionStatus);

            if (IsEncryptionMissing(encryption))
            {
                vulnerable.Add(new VulnerableObjectEntry(modelObject.Id, modelObject.Name));
                _log?.Info(
                    $"Vulnerable object detected: id={modelObject.Id}, " +
                    $"encryption='{(encryption?.Value ?? "<absent>")}', issue=Missing Encryption.");
            }
        }

        // Детерминированный порядок: по возрастанию идентификатора.
        topSecret.Sort(static (left, right) => left.Id.CompareTo(right.Id));
        vulnerable.Sort(static (left, right) => left.Id.CompareTo(right.Id));

        report.TopSecret = topSecret;
        report.VulnerableObjects = vulnerable;
        report.Validate();

        _log?.Info($"Audit complete: top_secret={topSecret.Count}, vulnerable={vulnerable.Count}.");
        return report;
    }

    /// <summary>
    /// Уязвимость по Этапу 2: свойство отсутствует, не назначено, пустое/пробелы
    /// или равно <c>None</c> без учёта регистра.
    /// </summary>
    public static bool IsEncryptionMissing(PropertySnapshot? encryption)
    {
        if (encryption is null || !encryption.HasValue)
        {
            return true;
        }

        var value = encryption.Value?.Trim();
        if (string.IsNullOrEmpty(value))
        {
            return true;
        }

        return string.Equals(value, SecurityReport.Values.NoEncryption, StringComparison.OrdinalIgnoreCase);
    }
}
