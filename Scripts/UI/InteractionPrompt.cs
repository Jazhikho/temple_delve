using Godot;

/// <summary>
/// Small HUD label that shows "[E] Object Name" when the player
/// is near an interactive object.  Add as a child of your HUD.
/// </summary>
public partial class InteractionPrompt : Label
{
    private InteractionManager _mgr;

    /// <summary>
    /// Initializes prompt defaults and defers player binding until scene tree is ready.
    /// </summary>
    public override void _Ready()
    {
        HorizontalAlignment = HorizontalAlignment.Center;
        VerticalAlignment = VerticalAlignment.Center;
        Visible = false;

        // Deferred so the Player node is guaranteed to be ready
        CallDeferred(MethodName.Bind);
    }

    /// <summary>
    /// Locates player interaction manager and subscribes to focus updates.
    /// </summary>
    private void Bind()
    {
        if (GetTree().GetFirstNodeInGroup("Player") is PlayerController p)
        {
            _mgr = p.Interaction;
            _mgr.FocusChanged += Refresh;
        }
    }

    /// <summary>
    /// Shows or hides prompt text based on current interaction focus.
    /// </summary>
    private void Refresh()
    {
        if (_mgr.Focused != null)
        {
            Text = $"[E]  {_mgr.Focused.DisplayName}";
            Visible = true;
        }
        else
        {
            Visible = false;
        }
    }
}