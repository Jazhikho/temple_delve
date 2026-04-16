using Godot;

/// <summary>
/// Non-pickup interactive object – doors, levers, switches, inscriptions, etc.
/// Connect the <see cref="Activated"/> signal in the editor to drive
/// animations, state changes, or anything else.
/// </summary>
[GlobalClass]
public partial class Interactable : WorldObject
{
    [Export] public string Verb = "Use";

    /// <summary>Emitted when the player performs the action.</summary>
    [Signal]
    public delegate void ActivatedEventHandler();

    public override string ActionVerb => Verb;
    public override bool HasAction => true;

    /// <summary>
    /// Emits activation signal for connected scene logic.
    /// </summary>
    /// <param name="player">Player performing the action.</param>
    public override void Act(PlayerController player)
    {
        EmitSignal(SignalName.Activated);
    }
}