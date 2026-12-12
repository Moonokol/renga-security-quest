using System;
using System.Collections.Generic;

namespace RengaSecurity.Core.Audit;

/// <summary>
/// Разрешение пользовательского свойства по имени с учётом «ловушки» реальной
/// модели: одно и то же имя свойства регистрируется в проекте дважды с разными
/// GUID, и значение заполнено только у одной копии. Наивный поиск «первого
/// совпадения по имени» прочитал бы пустую копию и дал бы неверный вердикт.
/// </summary>
public static class PropertyResolver
{
    /// <summary>
    /// Возвращает действующее свойство с указанным именем (без учёта регистра):
    /// приоритет отдаётся копии с назначенным значением (<c>HasValue == true</c>).
    /// Если значений нет ни у одной копии, возвращается первая найденная —
    /// вызывающий код обязан проверить <see cref="PropertySnapshot.HasValue"/>.
    /// </summary>
    public static PropertySnapshot? Resolve(
        IReadOnlyList<PropertySnapshot> properties,
        string name)
    {
        ArgumentNullException.ThrowIfNull(properties);

        if (string.IsNullOrWhiteSpace(name))
        {
            return null;
        }

        PropertySnapshot? firstMatch = null;

        foreach (var property in properties)
        {
            if (property is null ||
                !string.Equals(property.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (property.HasValue)
            {
                return property;
            }

            firstMatch ??= property;
        }

        return firstMatch;
    }

    /// <summary>
    /// Строковое значение свойства или <c>null</c>, если свойство отсутствует,
    /// не назначено или его значение пустое/из пробелов.
    /// </summary>
    public static string? ResolveTrimmedValue(
        IReadOnlyList<PropertySnapshot> properties,
        string name)
    {
        var property = Resolve(properties, name);
        if (property is null || !property.HasValue || property.Value is null)
        {
            return null;
        }

        var trimmed = property.Value.Trim();
        return trimmed.Length == 0 ? null : trimmed;
    }
}
