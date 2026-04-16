using Godot;

/// <summary>
/// Linear (0–1) bus volumes persisted to user://audio_settings.tres at runtime.
/// </summary>
[GlobalClass]
public partial class AudioSettingsResource : Resource
{
    [Export(PropertyHint.Range, "0.0,1.0,0.01")]
    public float MasterVolumeLinear { get; set; } = 1.0f;

    [Export(PropertyHint.Range, "0.0,1.0,0.01")]
    public float MusicVolumeLinear { get; set; } = 0.8f;

    [Export(PropertyHint.Range, "0.0,1.0,0.01")]
    public float AmbienceVolumeLinear { get; set; } = 0.8f;

    [Export(PropertyHint.Range, "0.0,1.0,0.01")]
    public float SfxVolumeLinear { get; set; } = 0.9f;
}
