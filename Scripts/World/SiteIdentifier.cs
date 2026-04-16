using Godot;

/// <summary>
/// Placed inside every site scene to register which site is currently loaded.
/// Communicates with SiteManager on _Ready and notifies WorldState after one
/// process frame so PersistentObject restore runs before dropped items spawn.
/// </summary>
public partial class SiteIdentifier : Node
{
    [Export] public string SiteId { get; set; } = "";

    /// <summary>
    /// Godot lifecycle: registers the site and schedules WorldState spawn pass.
    /// </summary>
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

        CallDeferred(MethodName.DeferNotifyWorldStateAfterFrame);
    }

    /// <summary>
    /// Waits one frame so deferred PersistentObject restores run first, then spawns drops.
    /// </summary>
    private async void DeferNotifyWorldStateAfterFrame()
    {
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        NotifyWorldStateOfSiteLoad();
    }

    /// <summary>
    /// Tells WorldState to spawn recorded drops under this scene root.
    /// </summary>
    private void NotifyWorldStateOfSiteLoad()
    {
        WorldState worldState = GetNodeOrNull<WorldState>("/root/WorldState");
        if (worldState != null)
        {
            worldState.OnSiteSceneReady(SiteId, GetParent());
        }
    }
}
