using System;
using System.Collections.Generic;
using System.IO;
using RengaSecurity.Core.Audit;
using RengaSecurity.Core.Connector;
using RengaSecurity.Core.Report;
using RengaSecurity.Core.Security;

namespace RengaSecurity.Core.Patching;

/// <summary>
/// Модуль безопасного устранения (Этап 4 ТЗ).
///
/// Порядок работы строго фиксирован:
/// 1) проверка целостности report.json по report.sha256 (п. 5.3);
/// 2) валидация схемы JSON и полноты разделов;
/// 3) валидация каждого ID: объект существует в модели и имеет Security_Level = Top_Secret;
/// 4) резервная копия .rnp;
/// 5) все изменения — в одной транзакции IOperation (Start/Apply), при любой
///    ошибке — Rollback и отказ (п. 5.3, п. 5.8);
/// 6) журнал «было → стало» по каждому объекту (п. 5.18, 5.20);
/// 7) идемпотентность: повторный запуск не меняет модель и не падает (п. 5.5).
/// </summary>
public sealed class RemediationService
{
    private const string TamperMessage = "[SECURITY ALERT] Отчет был скомпрометирован!";

    private readonly IRengaSession _session;
    private readonly SecureLog? _log;

    public RemediationService(IRengaSession session, SecureLog? log = null)
    {
        _session = session ?? throw new ArgumentNullException(nameof(session));
        _log = log;
    }

    /// <summary>Текст предупреждения, который обязан выводиться при подмене отчёта.</summary>
    public static string TamperedReportMessage => TamperMessage;

    /// <summary>
    /// Проверяет целостность отчёта. Возвращает true, если хеш совпал.
    /// Исключения не бросает: отсутствие файлов трактуется как «не прошло».
    /// </summary>
    public static bool VerifyReportIntegrity(string reportPath, string? checksumPath, out string reason)
    {
        try
        {
            if (!File.Exists(reportPath))
            {
                reason = "Файл отчёта не найден.";
                return false;
            }

            var sidecar = checksumPath ?? Sha256Hasher.GetReportSidecarPath(reportPath);
            if (!File.Exists(sidecar))
            {
                reason = "Файл контрольной суммы отчёта не найден.";
                return false;
            }

            if (!Sha256Hasher.VerifyFile(reportPath, sidecar))
            {
                reason = "Контрольная сумма отчёта не совпадает.";
                return false;
            }

            reason = "Целостность отчёта подтверждена.";
            return true;
        }
        catch (SecureException exception)
        {
            reason = exception.Message;
            return false;
        }
        catch (IOException)
        {
            reason = "Файл отчёта недоступен для чтения.";
            return false;
        }
    }

    /// <summary>
    /// Применяет исправления по проверенному отчёту.
    /// </summary>
    public RemediationResult Patch(
        string projectPath,
        string reportPath,
        string? checksumPath = null,
        bool createBackup = true)
    {
        if (!_session.HasProject)
        {
            throw new SecureException("Проект Renga не открыт; исправление невозможно.");
        }

        if (_session.HasActiveOperation())
        {
            throw new SecureException("В модели уже выполняется другая операция; модель заблокирована.");
        }

        // 1. Контроль целостности (п. 5.3).
        if (!VerifyReportIntegrity(reportPath, checksumPath, out var reason))
        {
            _log?.Error(reason);
            throw new SecureException(TamperMessage);
        }

        // 2. Валидация схемы (п. 5.3).
        var report = AuditReportWriter.Read(reportPath);

        if (report.VulnerableObjects.Count == 0)
        {
            _log?.Info("В проверенном отчёте нет уязвимых объектов — изменения не требуются.");
            return new RemediationResult { ReportTargets = 0 };
        }

        // 3. Валидация объектов ДО открытия транзакции.
        var targets = new List<(int Id, string Name)>();
        foreach (var vulnerable in report.VulnerableObjects)
        {
            var snapshot = _session.Model.FindObject(vulnerable.Id);
            if (snapshot is null)
            {
                throw new SecureException(
                    $"Отчёт ссылается на несуществующий объект id={vulnerable.Id}; изменения отклонены.");
            }

            var level = PropertyResolver.ResolveTrimmedValue(
                snapshot.Properties, SecurityReport.PropertyNames.SecurityLevel);

            if (level is null ||
                !string.Equals(level, SecurityReport.Values.TopSecret, StringComparison.OrdinalIgnoreCase))
            {
                throw new SecureException(
                    $"Объект id={vulnerable.Id} не имеет Security_Level = Top_Secret; изменения отклонены.");
            }

            targets.Add((vulnerable.Id, snapshot.Name));
        }

        // 4. Резервная копия .rnp перед модификацией (правило 3, п. 5.3).
        string? backupPath = null;
        if (createBackup)
        {
            backupPath = ProjectBackup.Create(projectPath);
            _log?.Info("Перед изменением создана резервная копия модели.");
        }

        var entries = new List<RemediationLogEntry>();
        var updated = 0;
        var alreadyCompliant = 0;

        // 5. Одна транзакция на все изменения.
        using var transaction = _session.CreateOperation(withUndo: true, _session.ModelId);
        transaction.Start();

        try
        {
            foreach (var (id, name) in targets)
            {
                var result = _session.Model.EnsureStringPropertyValue(
                    id,
                    SecurityReport.PropertyNames.EncryptionStatus,
                    SecurityReport.Values.RemediatedEncryption);

                if (result.Outcome == PropertyWriteOutcome.AlreadyEqual)
                {
                    alreadyCompliant++;
                }
                else
                {
                    updated++;
                }

                entries.Add(new RemediationLogEntry
                {
                    ObjectId = id,
                    ObjectName = name,
                    PreviousValue = result.PreviousValue,
                    NewValue = result.Value,
                    Action = result.Outcome switch
                    {
                        PropertyWriteOutcome.Created => "свойство назначено и заполнено",
                        PropertyWriteOutcome.AlreadyEqual => "уже соответствует, без изменений",
                        _ => "значение обновлено",
                    },
                });
            }

            transaction.Apply();
        }
        catch (Exception exception)
        {
            transaction.Rollback();
            _log?.Error("Исправление не применено, транзакция откатана: " + SecureLog.Describe(exception));
            throw new SecureException(
                "Исправление не выполнено; транзакция откатана, модель не изменена.", exception);
        }

        if (updated > 0)
        {
            _session.Save();
        }

        foreach (var entry in entries)
        {
            _log?.Info(entry.ToLogLine());
        }

        _log?.Info($"Исправление завершено: обновлено={updated}, уже соответствовало={alreadyCompliant}.");

        return new RemediationResult
        {
            BackupPath = backupPath,
            ReportTargets = report.VulnerableObjects.Count,
            Updated = updated,
            AlreadyCompliant = alreadyCompliant,
            Entries = entries,
        };
    }
}
