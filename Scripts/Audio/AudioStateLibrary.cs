using Godot;

/// <summary>
/// Registry mapping each <see cref="AudioState"/> to its <see cref="AudioStateConfig"/>.
/// Assigned on the AudioManager autoload scene.
/// </summary>
[GlobalClass]
public partial class AudioStateLibrary : Resource
{
    [Export] public AudioStateConfig SilenceState { get; set; }

    [Export] public AudioStateConfig ExploreState { get; set; }

    [Export] public AudioStateConfig MenuState { get; set; }
}
