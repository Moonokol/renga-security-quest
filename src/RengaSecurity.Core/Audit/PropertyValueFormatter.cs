using System;
using System.Globalization;
using Renga;

namespace RengaSecurity.Core.Audit;

/// <summary>
/// Converts a Renga <see cref="IProperty"/> value to a string, mirroring the
/// official "PropertiesAndParameters" sample switch over <see cref="PropertyType"/>.
/// </summary>
public static class PropertyValueFormatter
{
    public static string? Format(IProperty property)
    {
        ArgumentNullException.ThrowIfNull(property);

        try
        {
            switch (property.Type)
            {
                case PropertyType.PropertyType_Angle:
                    return property.GetAngleValue(AngleUnit.AngleUnit_Degrees)
                        .ToString("R", CultureInfo.InvariantCulture);
                case PropertyType.PropertyType_Double:
                    return property.GetDoubleValue().ToString("R", CultureInfo.InvariantCulture);
                case PropertyType.PropertyType_String:
                    return property.GetStringValue();
                case PropertyType.PropertyType_Area:
                    return property.GetAreaValue(AreaUnit.AreaUnit_Meters2)
                        .ToString("R", CultureInfo.InvariantCulture);
                case PropertyType.PropertyType_Boolean:
                    return property.GetBooleanValue().ToString(CultureInfo.InvariantCulture);
                case PropertyType.PropertyType_Enumeration:
                    return property.GetEnumerationValue();
                case PropertyType.PropertyType_Integer:
                    return property.GetIntegerValue().ToString(CultureInfo.InvariantCulture);
                case PropertyType.PropertyType_Length:
                    return property.GetLengthValue(LengthUnit.LengthUnit_Meters)
                        .ToString("R", CultureInfo.InvariantCulture);
                case PropertyType.PropertyType_Logical:
                    return property.GetLogicalValue().ToString();
                case PropertyType.PropertyType_Mass:
                    return property.GetMassValue(MassUnit.MassUnit_Kilograms)
                        .ToString("R", CultureInfo.InvariantCulture);
                case PropertyType.PropertyType_Volume:
                    return property.GetVolumeValue(VolumeUnit.VolumeUnit_Meters3)
                        .ToString("R", CultureInfo.InvariantCulture);
                default:
                    return null;
            }
        }
        catch (Exception)
        {
            // A single unreadable property must not abort the whole audit.
            return null;
        }
    }
}
