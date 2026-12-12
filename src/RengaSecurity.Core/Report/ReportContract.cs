using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace RengaSecurity.Core.Report;

/// <summary>
/// Элемент раздела <c>top_secret</c> отчёта: идентификатор объекта модели и его имя.
/// Контракт Report_Contract: ровно два поля, лишние поля запрещены.
/// </summary>
public sealed class TopSecretEntry
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    public TopSecretEntry()
    {
    }

    public TopSecretEntry(int id, string? name)
    {
        Id = id;
        Name = NormalizeName(id, name);
    }

    /// <summary>
    /// Имя объекта не должно быть пустым: если в модели имя пустое или состоит
    /// из пробелов, используется fallback <c>Object_<id></c> (требование ТЗ).
    /// </summary>
    public static string NormalizeName(int id, string? name)
        => string.IsNullOrWhiteSpace(name) ? $"Object_{id}" : name!.Trim();
}

/// <summary>
/// Элемент раздела <c>vulnerable_objects</c>: идентификатор, имя и единый
/// статус найденной проблемы — <c>Missing Encryption</c>.
/// </summary>
public sealed class VulnerableObjectEntry
{
    /// <summary>Единый статус уязвимости, строго по контракту отчёта.</summary>
    public const string MissingEncryptionIssue = "Missing Encryption";

    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("issue")]
    public string Issue { get; set; } = MissingEncryptionIssue;

    public VulnerableObjectEntry()
    {
    }

    public VulnerableObjectEntry(int id, string? name)
    {
        Id = id;
        Name = TopSecretEntry.NormalizeName(id, name);
        Issue = MissingEncryptionIssue;
    }
}

/// <summary>
/// Модель отчёта строго по Report_Contract: два раздела, оба обязательны.
/// Никаких служебных полей (версий, временных меток, полных дампов свойств) —
/// отчёт должен быть воспроизводимым и канонически сериализуемым.
/// </summary>
public sealed class SecurityReport
{
    public const string DefaultFileName = "report.json";
    public const string DefaultChecksumFileName = "report.sha256";

    [JsonPropertyName("top_secret")]
    public List<TopSecretEntry> TopSecret { get; set; } = new();

    [JsonPropertyName("vulnerable_objects")]
    public List<VulnerableObjectEntry> VulnerableObjects { get; set; } = new();

    /// <summary>Имена свойств безопасности, фиксированные ТЗ.</summary>
    public static class PropertyNames
    {
        public const string SecurityLevel = "Security_Level";
        public const string EncryptionStatus = "Encryption_Status";
    }

    public static class Values
    {
        public const string TopSecret = "Top_Secret";
        public const string NoEncryption = "None";
        public const string RemediatedEncryption = "AES-256";
    }

    public void Validate()
    {
        ArgumentNullException.ThrowIfNull(TopSecret);
        ArgumentNullException.ThrowIfNull(VulnerableObjects);

        var seen = new HashSet<int>();
        foreach (var entry in TopSecret)
        {
            if (entry is null)
            {
                throw new Security.SecureException("Report schema violation: 'top_secret' contains a null entry.");
            }

            if (entry.Id <= 0)
            {
                throw new Security.SecureException("Report schema violation: 'top_secret' entry has a non-positive id.");
            }

            if (string.IsNullOrWhiteSpace(entry.Name))
            {
                throw new Security.SecureException("Report schema violation: 'top_secret' entry has an empty name.");
            }

            if (!seen.Add(entry.Id))
            {
                throw new Security.SecureException("Report schema violation: 'top_secret' contains duplicate object ids.");
            }
        }

        var topSecretIds = new HashSet<int>(seen);
        foreach (var entry in VulnerableObjects)
        {
            if (entry is null)
            {
                throw new Security.SecureException("Report schema violation: 'vulnerable_objects' contains a null entry.");
            }

            if (entry.Id <= 0)
            {
                throw new Security.SecureException("Report schema violation: 'vulnerable_objects' entry has a non-positive id.");
            }

            if (string.IsNullOrWhiteSpace(entry.Name))
            {
                throw new Security.SecureException("Report schema violation: 'vulnerable_objects' entry has an empty name.");
            }

            if (!string.Equals(entry.Issue, VulnerableObjectEntry.MissingEncryptionIssue, StringComparison.Ordinal))
            {
                throw new Security.SecureException("Report schema violation: unexpected 'issue' value.");
            }

            if (!topSecretIds.Contains(entry.Id))
            {
                throw new Security.SecureException(
                    "Report schema violation: a vulnerable object is not present in 'top_secret'.");
            }
        }
    }
}
