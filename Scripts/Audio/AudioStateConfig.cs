using Godot;

/// <summary>
/// Describes streams and target volumes for one <see cref="AudioState"/>.
/// Assign streams in the inspector; null means that channel is silent for this state.
/// </summary>
[GlobalClass]
public partial class AudioStateConfig : Resource
{
    [Export] public string StateLabel { get; set; } = "Unnamed";

    [Export] public AudioStream MusicTrack { get; set; }

    [Export] public AudioStream AmbienceTrack { get; set; }

    [Export(PropertyHint.Range, "-60.0,6.0,0.1")]
    public float MusicVolumeDb { get; set; } = 0.0f;

    [Export(PropertyHint.Range, "-60.0,6.0,0.1")]
    public float AmbienceVolumeDb { get; set; } = 0.0f;
}
