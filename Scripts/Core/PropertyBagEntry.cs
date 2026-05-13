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
            if (!long.TryParse(Value, NumberStyles.Integer, invariant, out long parsedInt))
            {
                GD.PrintErr(
                    $"PropertyBagEntry.ToVariant: Could not parse int from '{Value}'; returning 0.");
            }
            return parsedInt;
        }

        if (Type == TypeFloat)
        {
            if (!double.TryParse(Value, NumberStyles.Float, invariant, out double parsedFloat))
            {
                GD.PrintErr(
                    $"PropertyBagEntry.ToVariant: Could not parse float from '{Value}'; returning 0.");
            }
            return (float)parsedFloat;
        }

        if (Type == TypeVector3)
        {
            string[] parts = Value.Split(',');
            if (parts.Length != 3)
            {
                GD.PrintErr(
                    $"PropertyBagEntry.ToVariant: Expected 3 components for vector3, "
                    + $"got {parts.Length} in '{Value}'; returning Vector3.Zero.");
                return Vector3.Zero;
            }

            if (!float.TryParse(parts[0], NumberStyles.Float, invariant, out float x))
            {
                GD.PrintErr(
                    $"PropertyBagEntry.ToVariant: Could not parse vector3.X from '{parts[0]}'; using 0.");
            }
            if (!float.TryParse(parts[1], NumberStyles.Float, invariant, out float y))
            {
                GD.PrintErr(
                    $"PropertyBagEntry.ToVariant: Could not parse vector3.Y from '{parts[1]}'; using 0.");
            }
            if (!float.TryParse(parts[2], NumberStyles.Float, invariant, out float z))
            {
                GD.PrintErr(
                    $"PropertyBagEntry.ToVariant: Could not parse vector3.Z from '{parts[2]}'; using 0.");
            }
            return new Vector3(x, y, z);
        }

        return Value;
    }
}
