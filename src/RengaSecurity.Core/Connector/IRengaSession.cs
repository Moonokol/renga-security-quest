using System;

namespace RengaSecurity.Core.Connector;

/// <summary>
/// A connection to a Renga session: either an already running application
/// or a project opened in the background. Abstracts the COM application so
/// transaction logic can be unit-tested without Renga installed.
/// </summary>
public interface IRengaSession : IDisposable
{
    bool HasProject { get; }

    string ProductName { get; }

    string ProductVersion { get; }

    bool HasActiveOperation();

    /// <summary>Identifier of the current model (used for undoable operations).</summary>
    Guid ModelId { get; }

    IModelAccessor Model { get; }

    /// <summary>Creates a Renga operation; with undo support when requested.</summary>
    ITransaction CreateOperation(bool withUndo, Guid modelId);

    /// <summary>Persists the current project to its file.</summary>
    void Save();
}
