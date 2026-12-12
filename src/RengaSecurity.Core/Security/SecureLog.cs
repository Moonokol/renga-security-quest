using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace RengaSecurity.Core.Security;

/// <summary>
/// Minimal logging helper that redacts sensitive data before writing.
/// It never logs stack traces and never lets absolute paths or registered
/// secrets reach the output (GOST R 56939-2024).
/// </summary>
public sealed class SecureLog
{
    private static readonly List<string> RegisteredSecrets = new();
    private static readonly object Gate = new();

    // Windows drive paths (e.g. C:\Users\...).
    private static readonly Regex WindowsPath =
        new(@"[A-Za-z]:\\[^\s""'<>|]*", RegexOptions.Compiled);

    // POSIX absolute paths (e.g. /home/...).
    private static readonly Regex UnixPath =
        new(@"(?<![\w:])/(?:[^\s""'<>|/]+/)*[^\s""'<>|/]*", RegexOptions.Compiled);

    private readonly TextWriter _writer;

    public SecureLog(TextWriter? writer = null)
        => _writer = writer ?? Console.Error;

    /// <summary>Register a secret value so it is masked in every future message.</summary>
    public static void RegisterSecret(string? secret)
    {
        if (string.IsNullOrWhiteSpace(secret))
        {
            return;
        }

        lock (Gate)
        {
            if (!RegisteredSecrets.Contains(secret))
            {
                RegisteredSecrets.Add(secret);
            }
        }
    }

    /// <summary>Replace sensitive fragments with neutral masks.</summary>
    public static string Redact(string? message)
    {
        if (string.IsNullOrEmpty(message))
        {
            return string.Empty;
        }

        var result = message;

        lock (Gate)
        {
            foreach (var secret in RegisteredSecrets)
            {
                result = result.Replace(secret, "***", StringComparison.Ordinal);
            }
        }

        result = WindowsPath.Replace(result, "<path>");
        result = UnixPath.Replace(result, "<path>");
        return result;
    }

    /// <summary>Build a safe one-line description of an exception (no stack trace, no paths).</summary>
    public static string Describe(Exception exception)
    {
        ArgumentNullException.ThrowIfNull(exception);
        return Redact($"{exception.GetType().Name}: {exception.Message}");
    }

    public void Info(string message) => Write("INFO", message);

    public void Warn(string message) => Write("WARN", message);

    public void Error(string message) => Write("ERROR", message);

    public void Error(Exception exception) => Write("ERROR", Describe(exception));

    private void Write(string level, string message)
    {
        _writer.WriteLine($"[{level}] {Redact(message)}");
    }
}
