using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using RengaSecurity.Core.Security;

namespace RengaSecurity.Core.Report;

/// <summary>
/// Каноническая форма JSON (Этап 3 ТЗ): рекурсивная сортировка ключей по
/// ординалу, компактные разделители без лишних пробелов, кодировка UTF-8 без BOM.
/// Именно байты этого представления хешируются в <c>report.sha256</c>, поэтому
/// любое ручное изменение отчёта ломает сверку.
/// </summary>
public static class CanonicalJson
{
    private static readonly JsonSerializerOptions SourceOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        WriteIndented = false,
    };

    /// <summary>Сериализует значение в каноническую JSON-строку.</summary>
    public static string Serialize<T>(T value)
    {
        ArgumentNullException.ThrowIfNull(value);

        var source = JsonSerializer.Serialize(value, SourceOptions);

        JsonNode? node;
        try
        {
            node = JsonNode.Parse(source);
        }
        catch (JsonException)
        {
            throw new SecureException("The report could not be normalized to canonical JSON.");
        }

        if (node is null)
        {
            throw new SecureException("The report produced an empty JSON document.");
        }

        using var buffer = new MemoryStream();
        using (var writer = new Utf8JsonWriter(buffer, new JsonWriterOptions
               {
                   Indented = false,
                   Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                   SkipValidation = false,
               }))
        {
            WriteNode(writer, node);
        }

        return Encoding.UTF8.GetString(buffer.ToArray());
    }

    /// <summary>Возвращает каноническое представление в виде байтов UTF-8 (без BOM).</summary>
    public static byte[] SerializeToUtf8<T>(T value) => new UTF8Encoding(false).GetBytes(Serialize(value));

    private static void WriteNode(Utf8JsonWriter writer, JsonNode node)
    {
        switch (node)
        {
            case JsonObject obj:
                writer.WriteStartObject();
                foreach (var pair in SortedProperties(obj))
                {
                    writer.WritePropertyName(pair.Key);
                    if (pair.Value is null)
                    {
                        writer.WriteNullValue();
                    }
                    else
                    {
                        WriteNode(writer, pair.Value);
                    }
                }

                writer.WriteEndObject();
                break;

            case JsonArray array:
                writer.WriteStartArray();
                foreach (var item in array)
                {
                    if (item is null)
                    {
                        writer.WriteNullValue();
                    }
                    else
                    {
                        WriteNode(writer, item);
                    }
                }

                writer.WriteEndArray();
                break;

            case JsonValue value:
                value.WriteTo(writer);
                break;

            default:
                throw new SecureException("Unsupported JSON node encountered during canonicalization.");
        }
    }

    private static IEnumerable<KeyValuePair<string, JsonNode?>> SortedProperties(JsonObject obj)
    {
        var list = new List<KeyValuePair<string, JsonNode?>>(obj.Count);
        foreach (var pair in obj)
        {
            list.Add(pair);
        }

        list.Sort(static (left, right) => string.CompareOrdinal(left.Key, right.Key));
        return list;
    }
}
