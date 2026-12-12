using System;
using System.Collections.Generic;

namespace RengaSecurity.Core.Patching;

/// <summary>Итог обработки одного объекта: состояние «было → стало».</summary>
public sealed class RemediationLogEntry
{
    public int ObjectId { get; init; }

    public string ObjectName { get; init; } = string.Empty;

    public string? PreviousValue { get; init; }

    public string NewValue { get; init; } = string.Empty;

    public string Action { get; init; } = string.Empty;

    /// <summary>Строка журнала «было → стало» для доказательной базы.</summary>
    public string ToLogLine()
        => $"object id={ObjectId} ({ObjectName}): {Action}; было='{Format(PreviousValue)}' → стало='{NewValue}'";

    private static string Format(string? value)
        => string.IsNullOrEmpty(value) ? "<пусто>" : value;
}

/// <summary>Результат работы модуля исправления.</summary>
public sealed class RemediationResult
{
    public string? BackupPath { get; init; }

    /// <summary>Сколько объектов значилось уязвимыми в проверенном отчёте.</summary>
    public int ReportTargets { get; init; }

    /// <summary>Сколько объектов фактически обновлено.</summary>
    public int Updated { get; init; }

    /// <summary>Сколько объектов уже имели требуемое значение (идемпотентность).</summary>
    public int AlreadyCompliant { get; init; }

    public IReadOnlyList<RemediationLogEntry> Entries { get; init; } = Array.Empty<RemediationLogEntry>();
}
