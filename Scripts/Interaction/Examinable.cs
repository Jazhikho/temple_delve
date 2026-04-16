using Godot;

/// <summary>Examine-only – no primary action.</summary>
[GlobalClass]
public partial class Examinable : WorldObject
{
    public override string ActionVerb => "";
    public override bool HasAction => false;
    public override void Act(PlayerController player) { }
}