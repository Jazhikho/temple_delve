using Godot;

/// <summary>
/// Base for every object the player can interact with.
/// Add as a child Area3D of the physical object; give it a
/// CollisionShape3D child that defines the interaction radius.
/// </summary>
[GlobalClass]
public abstract partial class WorldObject : Area3D
{
    [Export] public string DisplayName = "Object";
    [Export(PropertyHint.MultilineText)] public string Description = "";

    /// <summary>Verb shown on the action button ("Pull", "Open", "Pick up").</summary>
    public abstract string ActionVerb { get; }

    /// <summary>Whether a primary action exists beyond examining.</summary>
    public abstract bool HasAction { get; }

    /// <summary>Runtime guard – can the player act right now?</summary>
    public virtual bool CanAct(PlayerController player) => true;

    /// <summary>Execute the primary action.</summary>
    public abstract void Act(PlayerController player);

    /// <summary>
    /// Configures this area for interaction-only detection on the dedicated interaction layer.
    /// </summary>
    public override void _Ready()
    {
        // Interaction-only layer (layer 5). Physics bodies ignore this.
        CollisionLayer = 0;
        CollisionMask = 0;
        SetCollisionLayerValue(5, true);
        Monitoring = false;
        Monitorable = true;
    }
}