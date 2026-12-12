using System;

namespace RengaSecurity.Core.Security;

/// <summary>
/// Exception type that carries only a safe, user-facing message.
/// Per GOST R 56939-2024 it must never expose internal system paths,
/// stack traces or secrets to the caller/logs.
/// </summary>
public class SecureException : Exception
{
    public SecureException(string safeMessage)
        : base(safeMessage)
    {
    }

    public SecureException(string safeMessage, Exception innerException)
        : base(safeMessage, innerException)
    {
    }
}
