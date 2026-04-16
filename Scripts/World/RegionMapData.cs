using Godot;
using Godot.Collections;

/// <summary>
/// Top-level registry holding every site and every route on the region map.
/// </summary>
[GlobalClass]
public partial class RegionMapData : Resource
{
    [Export] public Array<SiteData> Sites { get; set; } = new();
    [Export] public Array<TransitRoute> Routes { get; set; } = new();
}