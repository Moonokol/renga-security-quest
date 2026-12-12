using System;
using System.IO;
using System.Text;
using RengaSecurity.Core.Report;
using RengaSecurity.Core.Security;

namespace RengaSecurity.Core.Audit;

/// <summary>
/// Запись отчёта на диск в канонической форме (Этап 3 ТЗ): рекурсивная
/// сортировка ключей, компактные разделители, UTF-8 без BOM. Хеш SHA-256
/// считается именно от записанных байтов, поэтому проверка целостности
/// чувствительна к любому ручному изменению файла.
/// </summary>
public static class AuditReportWriter
{
    public static string Serialize(SecurityReport report)
    {
        ArgumentNullException.ThrowIfNull(report);
        report.Validate();
        return CanonicalJson.Serialize(report);
    }

    /// <summary>
    /// Записывает отчёт в <paramref name="path"/> (UTF-8 без BOM) и возвращает
    /// полный путь. Если путь не задан, используется каталог проекта и имя
    /// <c>report.json</c> из контракта.
    /// </summary>
    public static string Write(SecurityReport report, string path)
    {
        ArgumentNullException.ThrowIfNull(report);

        var full = PathValidator.ValidateOutput(path);
        var json = Serialize(report);

        File.WriteAllText(full, json, new UTF8Encoding(false));
        return full;
    }

    /// <summary>Путь отчёта по умолчанию рядом с файлом модели.</summary>
    public static string DefaultPathFor(string projectPath)
    {
        var full = Path.GetFullPath(projectPath);
        var directory = Path.GetDirectoryName(full) ?? ".";
        return Path.Combine(directory, SecurityReport.DefaultFileName);
    }

    /// <summary>Читает отчёт из файла и валидирует его схему.</summary>
    public static SecurityReport Read(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            throw new SecureException("A report path is required.");
        }

        if (!File.Exists(path))
        {
            throw new SecureException("The report file was not found.");
        }

        SecurityReport? report;
        try
        {
            var json = File.ReadAllText(path, Encoding.UTF8);
            report = System.Text.Json.JsonSerializer.Deserialize<SecurityReport>(json);
        }
        catch (System.Text.Json.JsonException)
        {
            throw new SecureException("The report is not valid JSON.");
        }
        catch (IOException)
        {
            throw new SecureException("The report file could not be read.");
        }

        if (report is null)
        {
            throw new SecureException("The report file is empty.");
        }

        report.Validate();
        return report;
    }
}
