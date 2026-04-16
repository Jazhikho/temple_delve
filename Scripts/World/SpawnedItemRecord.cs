using Godot;

/// <summary>
/// Records an item that was dropped into a site by the player and did not
/// exist in the original scene. WorldState re-instantiates these when the
/// site is revisited.
/// </summary>
[GlobalClass]
public partial class SpawnedItemRecord : Resource
{
    /// <summary>Unique identifier assigned at drop time.</summary>
    [Export] public string PersistenceId { get; set; } = "";

    /// <summary>Resource path to the ItemData that describes what this item is.</summary>
    [Export] public string ItemDataPath { get; set; } = "";

    /// <summary>Scene to instantiate when re-creating this item in the world.</summary>
    [Export(PropertyHint.File, "*.tscn")] public string ScenePath { get; set; } = "";

    [Export] public int Quantity { get; set; } = 1;

    [Export] public Vector3 Position { get; set; } = Vector3.Zero;

    [Export] public Vector3 RotationDegrees { get; set; } = Vector3.Zero;
}
