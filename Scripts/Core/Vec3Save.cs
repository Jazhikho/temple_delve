using Godot;

/// <summary>
/// JSON-friendly Vector3 surrogate for save serialization.
/// </summary>
public class Vec3Save
{
    public float X { get; set; }

    public float Y { get; set; }

    public float Z { get; set; }

    /// <summary>
    /// Parameterless constructor for System.Text.Json deserialization.
    /// </summary>
    public Vec3Save()
    {
    }

    /// <summary>
    /// Copies components from a Godot Vector3.
    /// </summary>
    /// <param name="source">World or local vector to copy.</param>
    public Vec3Save(Vector3 source)
    {
        X = source.X;
        Y = source.Y;
        Z = source.Z;
    }

    /// <summary>
    /// Reconstructs a Godot Vector3 from stored components.
    /// </summary>
    /// <returns>Vector with the same X, Y, Z.</returns>
    public Vector3 ToVector3()
    {
        return new Vector3(X, Y, Z);
    }
}
