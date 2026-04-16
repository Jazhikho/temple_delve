using Godot;

/// <summary>
/// Base node for player finite-state behavior. Each state receives shared player references and per-frame ticks.
/// </summary>
public abstract partial class PlayerState : Node
{
    protected PlayerController P;
    protected PlayerStamina Stam;
    protected PlayerCamera Cam;

    /// <summary>
    /// Caches commonly used player subsystems for derived states.
    /// </summary>
    /// <param name="player">Owning player controller.</param>
    public void Init(PlayerController player)
    {
        P = player;
        Stam = player.Stamina;
        Cam = player.Camera;
    }

    /// <summary>
    /// Called when this state becomes active.
    /// </summary>
    public virtual void Enter() { }

    /// <summary>
    /// Called before transitioning out of this state.
    /// </summary>
    public virtual void Exit() { }

    /// <summary>
    /// Runs per-frame behavior for this state.
    /// </summary>
    /// <param name="dt">Frame delta time in seconds.</param>
    public abstract void Tick(float dt);
}