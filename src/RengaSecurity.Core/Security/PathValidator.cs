using System;
using System.IO;

namespace RengaSecurity.Core.Security;

/// <summary>
/// Input validation for file paths (GOST R 56939-2024).
/// Guarantees that callers receive canonical, validated paths or a safe
/// exception - never a raw path leaked from the environment.
/// </summary>
public static class PathValidator
{
    public const string ProjectExtension = ".rnp";

    /// <summary>Validates an existing .rnp project file and returns its full path.</summary>
    public static string ValidateExistingProject(string path)
    {
        var full = ValidateNonEmpty(path);

        if (!full.EndsWith(ProjectExtension, StringComparison.OrdinalIgnoreCase))
        {
            throw new SecureException($"The project file must have the '{ProjectExtension}' extension.");
        }

        if (!File.Exists(full))
        {
            throw new SecureException("The project file was not found.");
        }

        return full;
    }

    /// <summary>Validates a path that may be created (its directory must exist).</summary>
    public static string ValidateOutput(string path)
    {
        var full = ValidateNonEmpty(path);
        var directory = Path.GetDirectoryName(full);

        if (string.IsNullOrEmpty(directory) || !Directory.Exists(directory))
        {
            throw new SecureException("The output directory does not exist.");
        }

        return full;
    }

    /// <summary>Ensures <paramref name="candidate"/> stays inside <paramref name="baseDirectory"/>.</summary>
    public static string EnsureWithin(string candidate, string baseDirectory)
    {
        var fullBase = Path.GetFullPath(baseDirectory)
            .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        var fullCandidate = Path.GetFullPath(candidate);

        var comparison = OperatingSystem.IsWindows()
            ? StringComparison.OrdinalIgnoreCase
            : StringComparison.Ordinal;

        if (!fullCandidate.StartsWith(fullBase + Path.DirectorySeparatorChar, comparison) &&
            !string.Equals(fullCandidate, fullBase, comparison))
        {
            throw new SecureException("The resolved path leaves the allowed directory.");
        }

        return fullCandidate;
    }

    /// <summary>Creates a directory if missing and returns its full path.</summary>
    public static string EnsureDirectory(string path)
    {
        var full = ValidateNonEmpty(path);
        Directory.CreateDirectory(full);
        return Path.GetFullPath(full);
    }

    private static string ValidateNonEmpty(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            throw new SecureException("A file path is required.");
        }

        string full;
        try
        {
            full = Path.GetFullPath(path);
        }
        catch (Exception)
        {
            throw new SecureException("The provided path is not a valid file system path.");
        }

        if (full.IndexOfAny(Path.GetInvalidPathChars()) >= 0)
        {
            throw new SecureException("The provided path contains invalid characters.");
        }

        return full;
    }
}
