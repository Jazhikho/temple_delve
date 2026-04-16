using Godot;
using System.Globalization;

/// <summary>
/// Type-tagged encoding of a Variant value for JSON round-trip of property bags and flags.
/// </summary>
public class PropertyBagEntry
{
    public const string TypeBool = "bool";

    public const string TypeInt = "int";

    public const string TypeFloat = "float";

    public const string TypeString = "string";

    public const string TypeVector3 = "vector3";

    public string Type { get; set; } = TypeString;

    public string Value { get; set; } = "";

    /// <summary>
    /// Builds a typed entry from a Godot Variant.
    /// </summary>
    /// <param name="variant">Runtime value to encode.</param>
    /// <returns>Serializable entry.</returns>
    public static PropertyBagEntry FromVariant(Variant variant)
    {
        PropertyBagEntry entry = new PropertyBagEntry();
        Variant.Type variantType = variant.VariantType;
        CultureInfo invariant = CultureInfo.InvariantCulture;

        if (variantType == Variant.Type.Bool)
        {
            entry.Type = TypeBool;
            if (variant.AsBool())
            {
                entry.Value = "true";
            }
            else
            {
                entry.Value = "false";
            }

            return entry;
        }

        if (variantType == Variant.Type.Int)
        {
            entry.Type = TypeInt;
            entry.Value = variant.AsInt64().ToString(invariant);
            return entry;
        }

        if (variantType == Variant.Type.Float)
        {
            entry.Type = TypeFloat;
            entry.Value = variant.AsSingle().ToString("R", invariant);
            return entry;
        }

        if (variantType == Variant.Type.Vector3)
        {
            entry.Type = TypeVector3;
            Vector3 vec = variant.AsVector3();
            entry.Value =
                vec.X.ToString("R", invariant) + ","
                + vec.Y.ToString("R", invariant) + ","
                + vec.Z.ToString("R", invariant);
            return entry;
        }

        if (variantType == Variant.Type.String || variantType == Variant.Type.StringName)
        {
            entry.Type = TypeString;
            entry.Value = variant.AsString();
            return entry;
        }

        GD.PrintErr(
            "PropertyBagEntry.FromVariant: Unsupported Variant type '"
            + variantType + "'; stored as string.");
        entry.Type = TypeString;
        entry.Value = variant.AsString();
        return entry;
    }

    /// <summary>
    /// Decodes this entry back to a Variant.
    /// </summary>
    /// <returns>Decoded value.</returns>
    public Variant ToVariant()
    {
        CultureInfo invariant = CultureInfo.InvariantCulture;

        if (Type == TypeBool)
        {
            if (Value == "true")
            {
                return true;
            }

            return false;
        }

        if (Type == TypeInt)
        {
            long parsedInt = 0;
            long.TryParse(Value, NumberStyles.Integer, invariant, out parsedInt);
            return (int)parsedInt;
        }

        if (Type == TypeFloat)
        {
            double parsedFloat = 0;
            double.TryParse(Value, NumberStyles.Float, invariant, out parsedFloat);
            return (float)parsedFloat;
        }

        if (Type == TypeVector3)
        {
            string[] parts = Value.Split(',');
            if (parts.Length != 3)
            {
                return Vector3.Zero;
            }

            float x = 0f;
            float y = 0f;
            float z = 0f;
            float.TryParse(parts[0], NumberStyles.Float, invariant, out x);
            float.TryParse(parts[1], NumberStyles.Float, invariant, out y);
            float.TryParse(parts[2], NumberStyles.Float, invariant, out z);
            return new Vector3(x, y, z);
        }

        return Value;
    }
}
