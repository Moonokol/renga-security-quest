using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using RengaSecurity.Core.Audit;
using RengaSecurity.Core.Connector;
using RengaSecurity.Core.Patching;
using RengaSecurity.Core.Report;
using RengaSecurity.Core.Security;
using RengaSecurity.Core.Validation;

namespace RengaSecurity.Cli;

/// <summary>
/// CLI решения «Renga SDK: Security Quest». Все входные данные валидируются,
/// ошибки выводятся через <see cref="SecureLog"/> без утечки системных путей
/// и секретов (ГОСТ Р 56939-2024). Предупреждение о подмене отчёта выводится
/// дословно, как требует ТЗ.
/// </summary>
internal static class Program
{
    private const int ExitSuccess = 0;
    private const int ExitUsageError = 1;
    private const int ExitFailure = 2;
    private const int ExitTampered = 3;

    private static int Main(string[] args)
    {
        // Русский текст в логах и точное предупреждение ТЗ должны выводиться
        // без искажений независимо от кодовой страницы консоли Windows.
        try
        {
            Console.OutputEncoding = Encoding.UTF8;
        }
        catch (IOException)
        {
            // Перенаправленный вывод может не поддерживать смену кодировки.
        }

        var log = new SecureLog(Console.Error);

        try
        {
            return Run(args, log);
        }
        catch (SecureException exception)
        {
            // Точное предупреждение ТЗ обязано попадать в вывод без префиксов.
            if (exception.Message.StartsWith("[SECURITY ALERT]", StringComparison.Ordinal))
            {
                Console.WriteLine(exception.Message);
                return ExitTampered;
            }

            log.Error(exception);
            return ExitFailure;
        }
        catch (Exception exception)
        {
            log.Error(exception);
            return ExitFailure;
        }
    }

    private static int Run(string[] args, SecureLog log)
    {
        if (args.Length == 0)
        {
            PrintUsage(log);
            return ExitUsageError;
        }

        var command = args[0].Trim().ToLowerInvariant();
        var rest = new string[Math.Max(args.Length - 1, 0)];
        if (rest.Length > 0)
        {
            Array.Copy(args, 1, rest, 0, rest.Length);
        }

        switch (command)
        {
            case "connect":
                return Connect(rest, log);
            case "report":
            case "audit":
                return Report(rest, log);
            case "hash":
                return Hash(rest, log);
            case "verify":
                return Verify(rest, log);
            case "patch":
                return Patch(rest, log);
            case "backup":
                return Backup(rest, log);
            case "restore":
                return Restore(rest, log);
            case "validate":
                return Validate(rest, log);
            case "diff":
                return Diff(rest, log);
            case "encrypt":
                return Encrypt(rest, log);
            case "decrypt":
                return Decrypt(rest, log);
            case "help":
            case "-h":
            case "--help":
                PrintUsage(log);
                return ExitSuccess;
            default:
                log.Error($"Unknown command '{command}'.");
                PrintUsage(log);
                return ExitUsageError;
        }
    }

    private static int Connect(string[] args, SecureLog log)
    {
        var visible = HasFlag(args, "--visible");
        var positionals = Positionals(args);
        var projectPath = Require(positionals, 0, "path to a .rnp project");

        using var session = RengaSession.OpenProject(projectPath, visible);

        log.Info($"Connected to {session.ProductName} {session.ProductVersion}.");
        log.Info($"Active project: {session.HasProject}.");
        log.Info($"Objects in model: {session.Model.SnapshotObjects().Count}.");
        return ExitSuccess;
    }

    /// <summary>
    /// Этапы 1–3: аудит модели, канонический report.json (UTF-8 без BOM)
    /// и report.sha256 (lowercase hex без пробелов).
    /// </summary>
    private static int Report(string[] args, SecureLog log)
    {
        var visible = HasFlag(args, "--visible");
        var positionals = Positionals(args);

        SecurityReport report;
        string outputPath;

        if (positionals.Length > 0 && !string.IsNullOrWhiteSpace(positionals[0]))
        {
            var full = PathValidator.ValidateExistingProject(positionals[0]);
            outputPath = positionals.Length > 1
                ? positionals[1]
                : AuditReportWriter.DefaultPathFor(full);

            using var session = RengaSession.OpenProject(full, visible);
            report = new ModelAuditor(session, log).BuildReport();
        }
        else
        {
            // Проект не задан: подключаемся к запущенной Renga; если проект
            // не открыт, аудитор вернёт пустой валидный отчёт (требование ТЗ).
            using var session = RengaSession.Connect(visible);
            report = new ModelAuditor(session, log).BuildReport();
            outputPath = positionals.Length > 1
                ? positionals[1]
                : Path.Combine(Environment.CurrentDirectory, SecurityReport.DefaultFileName);
        }

        var written = AuditReportWriter.Write(report, outputPath);
        var checksumPath = Sha256Hasher.GetReportSidecarPath(written);
        var hash = Sha256Hasher.WriteChecksum(written, checksumPath, plainHex: true);

        log.Info($"report.json: top_secret={report.TopSecret.Count}, vulnerable={report.VulnerableObjects.Count}.");
        foreach (var entry in report.TopSecret)
        {
            log.Info($"top_secret: id={entry.Id}, name='{entry.Name}'.");
        }

        Console.WriteLine(hash);
        return ExitSuccess;
    }

    private static int Hash(string[] args, SecureLog log)
    {
        var positionals = Positionals(args);
        var target = Require(positionals, 0, "path to the file to hash");
        var sidecar = positionals.Length > 1 ? positionals[1] : null;
        var plain = HasFlag(args, "--plain");

        var hash = Sha256Hasher.WriteChecksum(target, sidecar, plain);
        log.Info("SHA-256 checksum written.");
        Console.WriteLine(hash);
        return ExitSuccess;
    }

    /// <summary>
    /// Этап 3: проверка целостности. При любом расхождении выводится точное
    /// предупреждение ТЗ и код возврата 3.
    /// </summary>
    private static int Verify(string[] args, SecureLog log)
    {
        var positionals = Positionals(args);
        var target = Require(positionals, 0, "path to report.json");
        var sidecar = positionals.Length > 1 ? positionals[1] : null;

        if (!RemediationService.VerifyReportIntegrity(target, sidecar, out var reason))
        {
            log.Error(reason);
            Console.WriteLine(RemediationService.TamperedReportMessage);
            return ExitTampered;
        }

        log.Info("Integrity verified: the report matches its checksum.");
        Console.WriteLine("OK");
        return ExitSuccess;
    }

    /// <summary>
    /// Этап 4: безопасное исправление по проверенному отчёту.
    /// </summary>
    private static int Patch(string[] args, SecureLog log)
    {
        var visible = HasFlag(args, "--visible");
        var noBackup = HasFlag(args, "--no-backup");
        var positionals = Positionals(args);
        var projectPath = Require(positionals, 0, "path to a .rnp project");
        var reportPath = positionals.Length > 1
            ? positionals[1]
            : AuditReportWriter.DefaultPathFor(projectPath);
        var checksumPath = positionals.Length > 2 ? positionals[2] : null;

        var full = PathValidator.ValidateExistingProject(projectPath);

        using var session = RengaSession.OpenProject(full, visible);
        var service = new RemediationService(session, log);
        var result = service.Patch(full, reportPath, checksumPath, createBackup: !noBackup);

        foreach (var entry in result.Entries)
        {
            Console.WriteLine(entry.ToLogLine());
        }

        log.Info($"Targets in report: {result.ReportTargets}; updated: {result.Updated}; already compliant: {result.AlreadyCompliant}.");
        if (result.BackupPath is not null)
        {
            log.Info("A .rnp backup was created before the modification.");
        }

        return ExitSuccess;
    }

    private static int Backup(string[] args, SecureLog log)
    {
        var positionals = Positionals(args);
        var projectPath = Require(positionals, 0, "path to a .rnp project");
        var directory = positionals.Length > 1 ? positionals[1] : null;

        var backup = ProjectBackup.Create(projectPath, directory);
        log.Info("Backup created.");
        Console.WriteLine(backup);
        return ExitSuccess;
    }

    private static int Restore(string[] args, SecureLog log)
    {
        var positionals = Positionals(args);
        var backupPath = Require(positionals, 0, "path to the backup .rnp");
        var projectPath = Require(positionals, 1, "path to the target .rnp");

        var safetyCopy = ModelRestore.Restore(backupPath, projectPath);
        log.Info("Model restored from backup; the previous state was saved as a safety copy.");
        Console.WriteLine(safetyCopy);
        return ExitSuccess;
    }

    /// <summary>
    /// Бонус: валидация отчёта (.json) против модели (.rnp) — схема,
    /// существование объектов, ручные изменения Security_Level, устаревшие
    /// уязвимости и новые Top_Secret объекты вне отчёта.
    /// </summary>
    private static int Validate(string[] args, SecureLog log)
    {
        var visible = HasFlag(args, "--visible");
        var positionals = Positionals(args);
        var projectPath = Require(positionals, 0, "path to a .rnp project");
        var reportPath = positionals.Length > 1
            ? positionals[1]
            : AuditReportWriter.DefaultPathFor(projectPath);

        var full = PathValidator.ValidateExistingProject(projectPath);

        // Сначала целостность отчёта, затем схема, затем сверка с моделью.
        if (!RemediationService.VerifyReportIntegrity(reportPath, null, out var reason))
        {
            log.Error(reason);
            Console.WriteLine(RemediationService.TamperedReportMessage);
            return ExitTampered;
        }

        var report = AuditReportWriter.Read(reportPath);

        using var session = RengaSession.OpenProject(full, visible);
        var result = ModelValidator.ValidateReportAgainstModel(report, session);

        foreach (var issue in result.Issues)
        {
            Console.WriteLine(issue.ToString());
        }

        if (result.IsValid)
        {
            log.Info("Validation passed: the report matches the model.");
            Console.WriteLine("OK");
            return ExitSuccess;
        }

        log.Error($"Validation failed: {result.Issues.Count} issue(s).");
        return ExitFailure;
    }

    /// <summary>
    /// Бонус: сравнение двух версий модели (.rnp) — новые/удалённые объекты
    /// и ручные изменения свойств безопасности («до/после»).
    /// </summary>
    private static int Diff(string[] args, SecureLog log)
    {
        var visible = HasFlag(args, "--visible");
        var positionals = Positionals(args);
        var baselinePath = Require(positionals, 0, "path to the baseline .rnp");
        var currentPath = Require(positionals, 1, "path to the current .rnp");

        var baselineFull = PathValidator.ValidateExistingProject(baselinePath);
        var currentFull = PathValidator.ValidateExistingProject(currentPath);

        IReadOnlyList<ModelObjectSnapshot> baseline;
        IReadOnlyList<ModelObjectSnapshot> current;

        using (var session = RengaSession.OpenProject(baselineFull, visible))
        {
            baseline = session.Model.SnapshotObjects();
        }

        using (var session = RengaSession.OpenProject(currentFull, visible))
        {
            current = session.Model.SnapshotObjects();
        }

        var result = ModelValidator.CompareSnapshots(baseline, current);
        foreach (var issue in result.Issues)
        {
            Console.WriteLine(issue.ToString());
        }

        if (result.IsValid)
        {
            log.Info("Models are identical with respect to objects and security properties.");
            Console.WriteLine("OK");
            return ExitSuccess;
        }

        log.Info($"Differences found: {result.Issues.Count}.");
        return ExitSuccess;
    }

    private static int Encrypt(string[] args, SecureLog log)
    {
        var positionals = Positionals(args);
        var input = Require(positionals, 0, "path to the input file");
        var output = Require(positionals, 1, "path to the output file");

        EnsureReadable(input);
        var target = PathValidator.ValidateOutput(output);

        var key = CreateSecrets().GetRequiredKey();
        AesGcmCipher.EncryptFile(key, input, target);

        log.Info("File encrypted with AES-256-GCM.");
        return ExitSuccess;
    }

    private static int Decrypt(string[] args, SecureLog log)
    {
        var positionals = Positionals(args);
        var input = Require(positionals, 0, "path to the input file");
        var output = Require(positionals, 1, "path to the output file");

        EnsureReadable(input);
        var target = PathValidator.ValidateOutput(output);

        var key = CreateSecrets().GetRequiredKey();
        AesGcmCipher.DecryptFile(key, input, target);

        log.Info("File decrypted with AES-256-GCM.");
        return ExitSuccess;
    }

    private static EnvSecretsProvider CreateSecrets()
    {
        return File.Exists(".env") ? new EnvSecretsProvider(".env") : new EnvSecretsProvider();
    }

    private static void EnsureReadable(string path)
    {
        var full = PathValidator.ValidateOutput(path);
        if (!File.Exists(full))
        {
            throw new SecureException("The input file was not found.");
        }
    }

    private static string Require(string[] positionals, int index, string name)
    {
        if (positionals.Length <= index || string.IsNullOrWhiteSpace(positionals[index]))
        {
            throw new SecureException($"Missing required argument: {name}.");
        }

        return positionals[index];
    }

    private static bool HasFlag(string[] args, string flag)
    {
        foreach (var arg in args)
        {
            if (string.Equals(arg, flag, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    private static string[] Positionals(string[] args)
    {
        var list = new List<string>();
        foreach (var arg in args)
        {
            if (arg.StartsWith("--", StringComparison.Ordinal))
            {
                continue;
            }

            list.Add(arg);
        }

        return list.ToArray();
    }

    private static void PrintUsage(SecureLog log)
    {
        log.Info("Renga Security Quest toolkit. Usage: rengasec <command> [arguments] [--visible]");
        log.Info("  connect  <project.rnp>                  Attach to Renga and open the project.");
        log.Info("  report   [project.rnp] [report.json]    Stage 1-3: audit, canonical report.json + report.sha256.");
        log.Info("  hash     <file> [sidecar] [--plain]     Write a SHA-256 checksum sidecar.");
        log.Info("  verify   <report.json> [sidecar]        Stage 3: integrity check (exit 3 + alert on tamper).");
        log.Info("  patch    <project.rnp> [report.json] [sidecar] [--no-backup]");
        log.Info("                                          Stage 4: verified remediation inside one IOperation.");
        log.Info("  backup   <project.rnp> [directory]      Create a timestamped .rnp backup.");
        log.Info("  restore  <backup.rnp> <project.rnp>     Roll the model back to a backup.");
        log.Info("  validate <project.rnp> [report.json]    Bonus: validate report schema/integrity against the model.");
        log.Info("  diff     <baseline.rnp> <current.rnp>   Bonus: compare two model versions (objects/properties).");
        log.Info("  encrypt  <input> <output>               AES-256-GCM encryption (key from RENGA_AES_KEY).");
        log.Info("  decrypt  <input> <output>               AES-256-GCM decryption.");
    }
}
