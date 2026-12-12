using System;
using System.Runtime.InteropServices;
using RengaSecurity.Core.Security;

namespace RengaSecurity.Core.Connector;

/// <summary>
/// Live connection to Renga over COM. Can attach to a fresh application
/// instance or open a .rnp in the background. Confirmed API:
/// new Renga.Application(), Visible, OpenProject, Project, ProductName, VersionS.
/// </summary>
public sealed class RengaSession : IRengaSession
{
    private readonly Renga.Application _application;
    private RengaModelAccessor? _modelAccessor;
    private bool _disposed;

    private RengaSession(Renga.Application application)
    {
        _application = application;
    }

    public bool HasProject => _application.HasProject();

    public string ProductName => _application.ProductName;

    public string ProductVersion => _application.VersionS;

    public Guid ModelId => _application.Project.Model.Id;

    /// <summary>
    /// Ленивый доступ к модели: до открытия проекта COM-свойство Project
    /// возвращает null, поэтому аксессор создаётся только при первом обращении.
    /// </summary>
    public IModelAccessor Model
    {
        get
        {
            if (!HasProject)
            {
                throw new SecureException("No Renga project is open.");
            }

            return _modelAccessor ??= new RengaModelAccessor(_application.Project);
        }
    }

    /// <summary>Starts a Renga instance (invisible by default) and attaches to it.</summary>
    public static RengaSession Connect(bool visible = false)
    {
        Renga.Application application;
        try
        {
            application = new Renga.Application();
        }
        catch (COMException)
        {
            throw new SecureException(
                "Renga is not installed or is not registered as a COM server on this machine.");
        }

        try
        {
            application.Visible = visible;
        }
        catch (COMException)
        {
            // Visibility is best-effort; ignore when the server rejects it.
        }

        return new RengaSession(application);
    }

    /// <summary>Opens a .rnp project in the background (or visibly) and attaches to it.</summary>
    public static RengaSession OpenProject(string projectPath, bool visible = false)
    {
        var full = PathValidator.ValidateExistingProject(projectPath);
        var session = Connect(visible);

        try
        {
            var result = session._application.OpenProject(full);
            if (result != 0)
            {
                throw new SecureException("Renga failed to open the project (the file may be corrupt or locked).");
            }

            return session;
        }
        catch
        {
            session.Dispose();
            throw;
        }
    }

    public bool HasActiveOperation() => _application.Project.HasActiveOperation();

    public ITransaction CreateOperation(bool withUndo, Guid modelId)
    {
        if (HasActiveOperation())
        {
            throw new SecureException("Another operation is already in progress; the model is locked.");
        }

        var operation = withUndo
            ? _application.Project.CreateOperationWithUndo(modelId)
            : _application.Project.CreateOperation();

        return new RengaTransaction(operation);
    }

    public void Save()
    {
        var result = _application.Project.Save();
        if (result != 0)
        {
            throw new SecureException("Renga failed to save the project.");
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;

        try
        {
            _application.Quit();
        }
        catch (COMException)
        {
            // The server may already be gone; nothing to do.
        }
        finally
        {
            Marshal.ReleaseComObject(_application);
        }
    }
}
