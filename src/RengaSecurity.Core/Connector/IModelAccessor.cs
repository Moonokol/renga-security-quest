using System;
using System.Collections.Generic;
using RengaSecurity.Core.Audit;

namespace RengaSecurity.Core.Connector;

/// <summary>Исход записи значения пользовательского свойства.</summary>
public enum PropertyWriteOutcome
{
    /// <summary>Значение было изменено (например, None → AES-256).</summary>
    Updated,

    /// <summary>Значение уже совпадало — идемпотентный повторный запуск.</summary>
    AlreadyEqual,

    /// <summary>Свойство отсутствовало и было зарегистрировано/назначено.</summary>
    Created,
}

/// <summary>Результат записи свойства: что было и что стало.</summary>
public sealed class PropertyWriteResult
{
    public PropertyWriteOutcome Outcome { get; init; }

    /// <summary>Прежнее значение (null, если свойства не было или оно не назначено).</summary>
    public string? PreviousValue { get; init; }

    /// <summary>Итоговое значение.</summary>
    public string Value { get; init; } = string.Empty;

    /// <summary>GUID свойства, через который записано значение.</summary>
    public Guid PropertyId { get; init; }
}

/// <summary>
/// Узкий, тестируемый фасад над моделью Renga, используемый аудитором и
/// модулем исправления. Скрывает COM и позволяет подменять модель в тестах.
/// </summary>
public interface IModelAccessor
{
    /// <summary>Читает снимок всех объектов и их пользовательских свойств.</summary>
    IReadOnlyList<ModelObjectSnapshot> SnapshotObjects();

    /// <summary>Возвращает снимок одного объекта или null, если ID нет в модели.</summary>
    ModelObjectSnapshot? FindObject(int objectId);

    /// <summary>
    /// Приводит строковое пользовательское свойство к <paramref name="value"/>.
    /// Разрешает дубликаты по имени в пользу назначенной копии; при отсутствии
    /// свойства регистрирует его в проекте и назначает типу объекта.
    /// Возвращает информацию «было → стало» для журнала аудита.
    /// </summary>
    PropertyWriteResult EnsureStringPropertyValue(int objectId, string propertyName, string value);

    /// <summary>
    /// Сбрасывает значение свойства. Возвращает true, если свойство существовало.
    /// </summary>
    bool TryResetProperty(int objectId, Guid propertyId);

    /// <summary>
    /// Записывает строковое значение в свойство по его GUID.
    /// Возвращает true, если свойство существовало и было обновлено.
    /// </summary>
    bool TrySetStringProperty(int objectId, Guid propertyId, string value);
}
