using Godot;

/// <summary>
/// Snapshot of a single persistent object's state within a site.
/// Covers removal, transform overrides, and arbitrary property bags
/// for gameplay state such as lever positions or door locks.
/// </summary>
[GlobalClass]
public partial class ObjectStateRecord : Resource
{
    [Export] public string PersistenceId { get; set; } = "";

    [Export] public bool IsRemoved { get; set; }

    [Export] public bool HasTransformOverride { get; set; }

    [Export] public Vector3 PositionOverride { get; set; } = Vector3.Zero;

    [Export] public Vector3 RotationDegreesOverride { get; set; } = Vector3.Zero;

    [Export] public Godot.Collections.Dictionary Properties { get; set; } = new();
}
