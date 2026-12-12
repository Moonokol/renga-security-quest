using System;
using System.Collections.Generic;
using RengaSecurity.Core.Audit;
using RengaSecurity.Core.Security;

namespace RengaSecurity.Core.Connector;

/// <summary>
/// COM-реализация доступа к модели. Подтверждённый API:
/// IProject.Model - IModel.GetObjects() - IModelObjectCollection.Count/GetByIndex/GetById,
/// IModelObject.Id/Name/ObjectType/ObjectTypeS/UniqueIdS/GetProperties(),
/// IPropertyContainer.GetIds/Get/Contains, IProperty.Name/Type/HasValue/typed getters/setters,
/// IProject.PropertyManager (PropertyCount/GetPropertyId/GetPropertyName/GetPropertyType,
/// RegisterPropertyS, AssignPropertyToType).
/// </summary>
internal sealed class RengaModelAccessor : IModelAccessor
{
    private readonly Renga.IProject _project;

    public RengaModelAccessor(Renga.IProject project)
        => _project = project ?? throw new ArgumentNullException(nameof(project));

    public IReadOnlyList<ModelObjectSnapshot> SnapshotObjects()
    {
        var result = new List<ModelObjectSnapshot>();

        var collection = _project.Model.GetObjects();
        var count = collection.Count;

        for (var i = 0; i < count; i++)
        {
            result.Add(CreateSnapshot(collection.GetByIndex(i)));
        }

        return result;
    }

    public ModelObjectSnapshot? FindObject(int objectId)
    {
        if (objectId <= 0)
        {
            return null;
        }

        var modelObject = _project.Model.GetObjects().GetById(objectId);
        return modelObject is null ? null : CreateSnapshot(modelObject);
    }

    public PropertyWriteResult EnsureStringPropertyValue(int objectId, string propertyName, string value)
    {
        if (string.IsNullOrWhiteSpace(propertyName))
        {
            throw new SecureException("A property name is required.");
        }

        ArgumentNullException.ThrowIfNull(value);

        var modelObject = _project.Model.GetObjects().GetById(objectId)
            ?? throw new SecureException("The object to modify was not found in the model.");

        var (propertyId, property) = ResolveProperty(modelObject, propertyName);

        if (property is not null)
        {
            if (property.Type != Renga.PropertyType.PropertyType_String)
            {
                throw new SecureException(
                    $"Property '{propertyName}' is not a string property and cannot be overwritten.");
            }

            var previous = property.HasValue() ? property.GetStringValue() : null;

            if (property.HasValue() && string.Equals(previous?.Trim(), value, StringComparison.Ordinal))
            {
                return new PropertyWriteResult
                {
                    Outcome = PropertyWriteOutcome.AlreadyEqual,
                    PreviousValue = previous,
                    Value = value,
                    PropertyId = propertyId,
                };
            }

            property.SetStringValue(value);
            return new PropertyWriteResult
            {
                Outcome = PropertyWriteOutcome.Updated,
                PreviousValue = previous,
                Value = value,
                PropertyId = propertyId,
            };
        }

        // Свойства нет у объекта: регистрируем (или переиспользуем регистрацию)
        // и назначаем типу объекта, затем записываем значение.
        var registeredId = FindRegisteredProperty(propertyName) ?? RegisterStringProperty(propertyName);

        var propertyManager = _project.PropertyManager;
        if (!propertyManager.IsPropertyAssignedToType(registeredId, modelObject.ObjectType))
        {
            propertyManager.AssignPropertyToType(registeredId, modelObject.ObjectType);
        }

        var container = modelObject.GetProperties();
        if (!container.Contains(registeredId))
        {
            throw new SecureException("The property was registered but is not available on the object.");
        }

        var newProperty = container.Get(registeredId);
        newProperty.SetStringValue(value);

        return new PropertyWriteResult
        {
            Outcome = PropertyWriteOutcome.Created,
            PreviousValue = null,
            Value = value,
            PropertyId = registeredId,
        };
    }

    public bool TryResetProperty(int objectId, Guid propertyId)
    {
        var property = FindProperty(objectId, propertyId);
        if (property is null)
        {
            return false;
        }

        property.ResetValue();
        return true;
    }

    public bool TrySetStringProperty(int objectId, Guid propertyId, string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        var property = FindProperty(objectId, propertyId);
        if (property is null)
        {
            return false;
        }

        if (property.Type != Renga.PropertyType.PropertyType_String)
        {
            throw new SecureException(
                $"Property '{property.Name}' is not a string property and cannot be overwritten.");
        }

        property.SetStringValue(value);
        return true;
    }

    private static ModelObjectSnapshot CreateSnapshot(Renga.IModelObject modelObject)
    {
        var snapshot = new ModelObjectSnapshot
        {
            Id = modelObject.Id,
            UniqueId = modelObject.UniqueIdS,
            Name = modelObject.Name,
            ObjectType = modelObject.ObjectType.ToString("D"),
            ObjectTypeName = modelObject.ObjectTypeS,
        };

        var properties = modelObject.GetProperties();
        var ids = properties.GetIds();

        for (var j = 0; j < ids.Count; j++)
        {
            var propertyId = ids.Get(j);
            var property = properties.Get(propertyId);
            var hasValue = property.HasValue();

            snapshot.Properties.Add(new PropertySnapshot
            {
                Id = propertyId.ToString("D"),
                Name = property.Name,
                Type = property.Type.ToString(),
                HasValue = hasValue,
                Value = hasValue ? PropertyValueFormatter.Format(property) : null,
            });
        }

        return snapshot;
    }

    /// <summary>
    /// Разрешает свойство по имени с учётом дубликатов: приоритет у копии
    /// с назначенным значением (<c>HasValue()</c>), иначе — первая найденная.
    /// </summary>
    private static (Guid propertyId, Renga.IProperty? property) ResolveProperty(
        Renga.IModelObject modelObject,
        string propertyName)
    {
        var container = modelObject.GetProperties();
        var ids = container.GetIds();

        var fallbackId = Guid.Empty;
        Renga.IProperty? fallback = null;

        for (var i = 0; i < ids.Count; i++)
        {
            var propertyId = ids.Get(i);
            var property = container.Get(propertyId);

            if (!string.Equals(property.Name, propertyName, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (property.HasValue())
            {
                return (propertyId, property);
            }

            if (fallback is null)
            {
                fallbackId = propertyId;
                fallback = property;
            }
        }

        return (fallbackId, fallback);
    }

    /// <summary>Ищет уже зарегистрированное в проекте строковое свойство по имени.</summary>
    private Guid? FindRegisteredProperty(string propertyName)
    {
        var manager = _project.PropertyManager;
        var count = manager.PropertyCount;

        for (var i = 0; i < count; i++)
        {
            var id = manager.GetPropertyId(i);
            if (!string.Equals(manager.GetPropertyName(id), propertyName, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (manager.GetPropertyType(id) != Renga.PropertyType.PropertyType_String)
            {
                continue;
            }

            // Предпочитаем копию, у которой есть назначенное значение хотя бы у одного объекта.
            if (PropertyHasAnyValue(id))
            {
                return id;
            }
        }

        return null;
    }

    private Guid RegisterStringProperty(string propertyName)
    {
        var propertyId = Guid.NewGuid();
        _project.PropertyManager.RegisterPropertyS(
            propertyId.ToString("D"),
            propertyName,
            Renga.PropertyType.PropertyType_String);
        return propertyId;
    }

    /// <summary>Проверяет, что хотя бы один объект модели имеет значение этого свойства.</summary>
    private bool PropertyHasAnyValue(Guid propertyId)
    {
        var collection = _project.Model.GetObjects();
        var count = collection.Count;

        for (var i = 0; i < count; i++)
        {
            var modelObject = collection.GetByIndex(i);
            var container = modelObject.GetProperties();
            if (!container.Contains(propertyId))
            {
                continue;
            }

            if (container.Get(propertyId).HasValue())
            {
                return true;
            }
        }

        return false;
    }

    private Renga.IProperty? FindProperty(int objectId, Guid propertyId)
    {
        if (objectId <= 0 || propertyId == Guid.Empty)
        {
            return null;
        }

        var modelObject = _project.Model.GetObjects().GetById(objectId);
        if (modelObject is null)
        {
            return null;
        }

        var properties = modelObject.GetProperties();
        if (!properties.Contains(propertyId))
        {
            return null;
        }

        return properties.Get(propertyId);
    }
}
