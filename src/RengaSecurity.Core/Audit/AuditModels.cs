using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace RengaSecurity.Core.Audit;

/// <summary>
/// Снимок одного пользовательского свойства объекта модели.
/// <see cref="HasValue"/> отражает <c>IProperty.HasValue()</c> и критически важен:
/// в модели одно и то же свойство может быть зарегистрировано дважды (разные GUID),
/// причём значение заполнено только у одной копии.
/// </summary>
public sealed class PropertySnapshot
{
    /// <summary>GUID свойства в проекте (строка в нижнем регистре).</summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("value")]
    public string? Value { get; set; }

    /// <summary>Признак назначенного значения (<c>IProperty.HasValue()</c>).</summary>
    [JsonPropertyName("hasValue")]
    public bool HasValue { get; set; }
}

/// <summary>Снимок объекта модели: идентичность, тип и все свойства.</summary>
public sealed class ModelObjectSnapshot
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("uniqueId")]
    public string UniqueId { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    /// <summary>GUID типа объекта в виде строки.</summary>
    [JsonPropertyName("objectType")]
    public string ObjectType { get; set; } = string.Empty;

    [JsonPropertyName("objectTypeName")]
    public string ObjectTypeName { get; set; } = string.Empty;

    [JsonPropertyName("properties")]
    public List<PropertySnapshot> Properties { get; set; } = new();
}
