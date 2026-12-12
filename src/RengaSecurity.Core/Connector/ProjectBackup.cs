using System;
using System.Globalization;
using System.IO;
using RengaSecurity.Core.Security;

namespace RengaSecurity.Core.Connector;

/// <summary>
/// Creates timestamped backups of a .rnp project before any modification,
/// as required for fault tolerance (GOST R 56939-2024).
/// </summary>
public static class ProjectBackup
{
    public const string DefaultBackupFolderName = "backups";

    /// <summary>
    /// Copies <paramref name="projectPath"/> into a "backups" folder next to it
    /// (or into <paramref name="backupDirectory"/> when provided) and returns
    /// the full path of the created backup.
    /// </summary>
    public static string Create(string projectPath, string? backupDirectory = null)
    {
        var source = PathValidator.ValidateExistingProject(projectPath);

        var directory = string.IsNullOrWhiteSpace(backupDirectory)
            ? Path.Combine(Path.GetDirectoryName(source)!, DefaultBackupFolderName)
            : backupDirectory!;

        PathValidator.EnsureDirectory(directory);

        var stamp = DateTime.UtcNow.ToString("yyyyMMdd_HHmmss_fff", CultureInfo.InvariantCulture);
        var baseName = Path.GetFileNameWithoutExtension(source);
        var extension = Path.GetExtension(source);
        var target = Path.Combine(directory, $"{baseName}_{stamp}{extension}");

        File.Copy(source, target, overwrite: false);
        return target;
    }
}
