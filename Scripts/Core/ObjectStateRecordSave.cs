using System.Collections.Generic;

/// <summary>
/// JSON-friendly mirror of ObjectStateRecord.
/// </summary>
public class ObjectStateRecordSave
{
    public string PersistenceId { get; set; } = "";

    public bool IsRemoved { get; set; }

    public bool HasTransformOverride { get; set; }

    public Vec3Save Position { get; set; } = new Vec3Save();

    public Vec3Save RotationDegrees { get; set; } = new Vec3Save();

    public Dictionary<string, PropertyBagEntry> Properties { get; set; } =
        new Dictionary<string, PropertyBagEntry>();
}
