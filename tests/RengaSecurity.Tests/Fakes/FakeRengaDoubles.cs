using System;
using System.Collections.Generic;
using System.Linq;
using RengaSecurity.Core.Audit;
using RengaSecurity.Core.Connector;
using RengaSecurity.Core.Report;

namespace RengaSecurity.Tests.Fakes;

/// <summary>
/// In-memory <see cref="ITransaction"/> that records Start/Apply/Rollback so
/// tests can assert the transactional behaviour without Renga installed.
/// </summary>
internal sealed class FakeTransaction : ITransaction
{
    public bool IsActive { get; private set; }

    public bool IsCommitted { get; private set; }

    public bool WasRolledBack { get; private set; }

    public void Start() => IsActive = true;

    public void Apply()
    {
        IsActive = false;
        IsCommitted = true;
    }

    public void Rollback()
    {
        IsActive = false;
        WasRolledBack = true;
    }

    public void Dispose()
    {
        if (IsActive && !IsCommitted)
        {
            Rollback();
        }
    }
}

/// <summary>
/// Fake model over mutable snapshots. Writing a property whose object id is in
/// <see cref="FailOnObjectIds"/> throws, letting a test inject an artificial
/// failure mid-transaction.
/// </summary>
internal sealed class FakeModelAccessor : IModelAccessor
{
    private readonly List<ModelObjectSnapshot> _objects;

    public FakeModelAccessor(IEnumerable<ModelObjectSnapshot> objects)
        => _objects = objects?.ToList() ?? throw new ArgumentNullException(nameof(objects));

    public HashSet<int> FailOnObjectIds { get; } = new();

    public List<int> WriteCalls { get; } = new();

    public IReadOnlyList<ModelObjectSnapshot> SnapshotObjects() => _objects;

    public ModelObjectSnapshot? FindObject(int objectId)
        => _objects.FirstOrDefault(o => o.Id == objectId);

    public PropertyWriteResult EnsureStringPropertyValue(int objectId, string propertyName, string value)
    {
        WriteCalls.Add(objectId);

        if (FailOnObjectIds.Contains(objectId))
        {
            throw new InvalidOperationException("Artificial failure injected by the test.");
        }

        var snapshot = FindObject(objectId)
            ?? throw new InvalidOperationException("Object not found in the fake model.");

        var property = PropertyResolver.Resolve(snapshot.Properties, propertyName);
        var propertyId = property is not null && Guid.TryParse(property.Id, out var parsed)
            ? parsed
            : Guid.NewGuid();

        if (property is null)
        {
            snapshot.Properties.Add(new PropertySnapshot
            {
                Id = propertyId.ToString("D"),
                Name = propertyName,
                Type = "PropertyType_String",
                HasValue = true,
                Value = value,
            });

            return new PropertyWriteResult
            {
                Outcome = PropertyWriteOutcome.Created,
                PreviousValue = null,
                Value = value,
                PropertyId = propertyId,
            };
        }

        var previous = property.HasValue ? property.Value : null;
        if (property.HasValue && string.Equals(previous?.Trim(), value, StringComparison.Ordinal))
        {
            return new PropertyWriteResult
            {
                Outcome = PropertyWriteOutcome.AlreadyEqual,
                PreviousValue = previous,
                Value = value,
                PropertyId = propertyId,
            };
        }

        property.HasValue = true;
        property.Value = value;

        return new PropertyWriteResult
        {
            Outcome = PropertyWriteOutcome.Updated,
            PreviousValue = previous,
            Value = value,
            PropertyId = propertyId,
        };
    }

    public bool TryResetProperty(int objectId, Guid propertyId)
    {
        var snapshot = FindObject(objectId);
        var property = snapshot?.Properties.FirstOrDefault(p => p.Id == propertyId.ToString("D"));
        if (property is null)
        {
            return false;
        }

        property.HasValue = false;
        property.Value = null;
        return true;
    }

    public bool TrySetStringProperty(int objectId, Guid propertyId, string value)
    {
        var snapshot = FindObject(objectId);
        var property = snapshot?.Properties.FirstOrDefault(p => p.Id == propertyId.ToString("D"));
        if (property is null)
        {
            return false;
        }

        property.HasValue = true;
        property.Value = value;
        return true;
    }
}

/// <summary>Fake Renga session wired to the fakes above.</summary>
internal sealed class FakeRengaSession : IRengaSession
{
    public FakeRengaSession(FakeModelAccessor model)
        => Model = model ?? throw new ArgumentNullException(nameof(model));

    public bool HasProject { get; set; } = true;

    public string ProductName => "Renga";

    public string ProductVersion => "test";

    public bool ActiveOperation { get; set; }

    public Guid ModelId { get; } = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public IModelAccessor Model { get; }

    public FakeTransaction? LastTransaction { get; private set; }

    public bool SaveCalled { get; private set; }

    public int SaveCalls { get; private set; }

    public bool HasActiveOperation() => ActiveOperation;

    public ITransaction CreateOperation(bool withUndo, Guid modelId)
    {
        LastTransaction = new FakeTransaction();
        return LastTransaction;
    }

    public void Save()
    {
        SaveCalled = true;
        SaveCalls++;
    }

    public void Dispose()
    {
    }
}
