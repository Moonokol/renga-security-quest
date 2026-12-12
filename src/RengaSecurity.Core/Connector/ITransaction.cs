using System;

namespace RengaSecurity.Core.Connector;

/// <summary>
/// Abstraction over a Renga operation (transaction). Mirrors the confirmed
/// COM API: IOperation.Start / Apply / Rollback.
/// </summary>
public interface ITransaction : IDisposable
{
    /// <summary>True once Start succeeded and the transaction is still open.</summary>
    bool IsActive { get; }

    /// <summary>True once the transaction has been applied (committed).</summary>
    bool IsCommitted { get; }

    void Start();

    void Apply();

    void Rollback();
}
