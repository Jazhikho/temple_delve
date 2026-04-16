using Godot;

/// <summary>
/// Defines a single item archetype. Create instances as .tres resources
/// and reference them from PickupItem nodes.
/// </summary>
[GlobalClass]
public partial class ItemData : Resource
{
    [ExportGroup("Identity")]
    [Export] public string Id = "";
    [Export] public string DisplayName = "Item";
    [Export(PropertyHint.MultilineText)] public string Description = "";
    [Export] public Texture2D Icon;

    [ExportGroup("Grid")]
    [Export] public int GridWidth = 1;
    [Export] public int GridHeight = 1;

    [ExportGroup("Physics")]
    [Export] public float Weight = 0.1f;

    [ExportGroup("Stacking")]
    [Export] public bool Stackable = false;
    [Export] public int MaxStack = 1;

    [ExportGroup("Archaeology")]
    [Export] public string[] Tags = System.Array.Empty<string>();
    [Export] public string Origin = "";
    [Export] public string Era = "";
    [Export] public string Condition = "Unknown";
}