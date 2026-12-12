using System;
using RengaSecurity.Core.Security;

namespace RengaSecurity.Core.Connector;

/// <summary>
/// A Renga operation wrapped as a fault-tolerant transaction.
/// Guarantees: Apply only after a successful Start; Rollback on any error;
/// Dispose rolls back an uncommitted active operation.
/// Mirrors the confirmed API: IProject.CreateOperation - IOperation.Start/Apply/Rollback.
/// </summary>
internal sealed class RengaTransaction : ITransaction
{
    private readonly Renga.IOperation _operation;
    private bool _disposed;

    public RengaTransaction(Renga.IOperation operation)
        => _operation = operation ?? throw new ArgumentNullException(nameof(operation));

    public bool IsActive { get; private set; }

    public bool IsCommitted { get; private set; }

    public void Start()
    {
        if (IsActive)
        {
            throw new SecureException("The transaction has already been started.");
        }

        _operation.Start();
        IsActive = true;
    }

    public void Apply()
    {
        if (!IsActive)
        {
            throw new SecureException("Cannot commit a transaction that is not active.");
        }

        _operation.Apply();
        IsActive = false;
        IsCommitted = true;
    }

    public void Rollback()
    {
        if (!IsActive)
        {
            return;
        }

        _operation.Rollback();
        IsActive = false;
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;

        if (IsActive && !IsCommitted)
        {
            Rollback();
        }
    }
}
