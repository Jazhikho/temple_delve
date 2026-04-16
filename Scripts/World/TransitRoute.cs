using Godot;

/// <summary>
/// Defines a travel connection between two sites, including authored transit text
/// and blockage state driven by war conditions, permits, or escorts.
/// </summary>
[GlobalClass]
public partial class TransitRoute : Resource
{
    [Export] public string FromSiteId { get; set; } = "";
    [Export] public string ToSiteId { get; set; } = "";
    [Export(PropertyHint.MultilineText)] public string TravelDescription { get; set; } = "";
    [Export] public bool IsBlocked { get; set; } = false;
    [Export] public string BlockedReason { get; set; } = "";
}