using System.Globalization;
using System.Text;
using Renga;

namespace ProbeModel;

/// <summary>
/// Read-only diagnostic dump of a .rnp model: the project property registry and
/// every model object with its user properties. Never modifies the model.
/// </summary>
internal static class Program
{
    private static readonly StringBuilder Output = new();

    private static void Line(string text) => Output.AppendLine(text);

    private static int Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        var path = args.Length > 0 ? args[0] : "true_data/security_audit_model.rnp";
        var outputFile = args.Length > 1 ? args[1] : "tools/probe_output.txt";

        try
        {
            Dump(Path.GetFullPath(path));
        }
        catch (Exception exception)
        {
            Line($"FATAL: {exception.GetType().Name}: {exception.Message}");
        }

        var directory = Path.GetDirectoryName(Path.GetFullPath(outputFile));
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.WriteAllText(Path.GetFullPath(outputFile), Output.ToString(), new UTF8Encoding(true));
        Console.WriteLine(Output.ToString());
        return 0;
    }

    private static void Dump(string fullPath)
    {
        Line($"MODEL_PATH={fullPath}");

        var app = new Application();
        try
        {
            var openResult = app.OpenProject(fullPath);
            Line($"OPEN_RESULT={openResult}");
            Line($"HAS_PROJECT={app.HasProject()}");
            Line($"PRODUCT={app.ProductName} {app.VersionS}");

            var project = app.Project;

            var manager = project.PropertyManager;
            Line($"=== PROJECT_PROPERTY_REGISTRY count={manager.PropertyCount} ===");
            for (var i = 0; i < manager.PropertyCount; i++)
            {
                try
                {
                    var id = manager.GetPropertyId(i);
                    var name = manager.GetPropertyName(id);
                    var type = manager.GetPropertyType(id);
                    Line($"  [{i}] {id} | name='{name}' | type={type}");
                }
                catch (Exception exception)
                {
                    Line($"  [{i}] <error> {exception.GetType().Name}: {exception.Message}");
                }
            }

            var objects = project.Model.GetObjects();
            Line($"=== OBJECTS count={objects.Count} ===");

            for (var i = 0; i < objects.Count; i++)
            {
                var modelObject = objects.GetByIndex(i);
                Line($"--- ID={modelObject.Id} NAME='{modelObject.Name}' " +
                     $"TYPE={modelObject.ObjectType} TYPES='{modelObject.ObjectTypeS}'");

                var properties = modelObject.GetProperties();
                var ids = properties.GetIds();
                Line($"      PROPERTY_COUNT={ids.Count}");

                for (var j = 0; j < ids.Count; j++)
                {
                    var propertyId = ids.Get(j);
                    var property = properties.Get(propertyId);
                    string hasValue;
                    try
                    {
                        hasValue = property.HasValue().ToString();
                    }
                    catch (Exception exception)
                    {
                        hasValue = $"<error:{exception.GetType().Name}>";
                    }

                    var value = DescribeValue(property);
                    Line($"      PID={propertyId} | NAME='{property.Name}' | TYPE={property.Type} " +
                         $"| HASVALUE={hasValue} | VALUE={value}");
                }
            }
        }
        finally
        {
            try
            {
                app.Quit();
            }
            catch
            {
                // Best effort.
            }
        }
    }

    private static string DescribeValue(IProperty property)
    {
        try
        {
            return property.Type switch
            {
                PropertyType.PropertyType_String => $"'{property.GetStringValue()}'",
                PropertyType.PropertyType_Integer =>
                    property.GetIntegerValue().ToString(CultureInfo.InvariantCulture),
                PropertyType.PropertyType_Double =>
                    property.GetDoubleValue().ToString("R", CultureInfo.InvariantCulture),
                PropertyType.PropertyType_Boolean =>
                    property.GetBooleanValue().ToString(),
                PropertyType.PropertyType_Logical =>
                    property.GetLogicalValue().ToString(),
                PropertyType.PropertyType_Enumeration => $"'{property.GetEnumerationValue()}'",
                PropertyType.PropertyType_Length =>
                    property.GetLengthValue(LengthUnit.LengthUnit_Meters)
                        .ToString("R", CultureInfo.InvariantCulture),
                _ => $"<{property.Type}>",
            };
        }
        catch (Exception exception)
        {
            return $"<error:{exception.GetType().Name}>";
        }
    }
}
