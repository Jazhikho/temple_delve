using Godot;

/// <summary>
/// Defines a visitable location on the region map.
/// </summary>
[GlobalClass]
public partial class SiteData : Resource
{
    [Export] public string SiteId { get; set; } = "";
    [Export] public string DisplayName { get; set; } = "";
    [Export(PropertyHint.MultilineText)] public string Description { get; set; } = "";
    [Export(PropertyHint.File, "*.tscn")] public string ScenePath { get; set; } = "";
    [Export] public Vector2 MapPosition { get; set; } = Vector2.Zero;
    [Export] public bool IsAvailable { get; set; } = true;
    [Export] public Texture2D IconTexture { get; set; }
}