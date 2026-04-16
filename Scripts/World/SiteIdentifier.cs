using Godot;

/// <summary>
/// Placed inside every site scene to register which site is currently loaded.
/// Communicates with the SiteManager autoload on _Ready so the current site
/// is always known, even when a scene is launched directly from the editor.
/// </summary>
public partial class SiteIdentifier : Node
{
    [Export] public string SiteId { get; set; } = "";

    public override void _Ready()
    {
        if (string.IsNullOrEmpty(SiteId))
        {
            GD.PrintErr("SiteIdentifier: SiteId is not configured on this node.");
            return;
        }

        SiteManager siteManager = GetNodeOrNull<SiteManager>("/root/SiteManager");
        if (siteManager != null)
        {
            siteManager.RegisterCurrentSite(SiteId);
        }
    }
}