using Godot;

/// <summary>
/// Live-testing panel for bus volumes, audio states, pooled SFX beep, and persisting settings.
/// Run <c>Scenes/UI/AudioSettingsMenu.tscn</c> directly from the editor with AudioManager autoload enabled.
/// </summary>
public partial class AudioSettingsMenu : Control
{
    private HSlider _masterSlider;

    private HSlider _musicSlider;

    private HSlider _ambienceSlider;

    private HSlider _sfxSlider;

    private Label _masterValueLabel;

    private Label _musicValueLabel;

    private Label _ambienceValueLabel;

    private Label _sfxValueLabel;

    private Button _exploreButton;

    private Button _menuButton;

    private Button _silenceButton;

    private Button _testSfxButton;

    private Button _saveButton;

    private Label _currentStateLabel;

    private AudioStream _testBeepStream;

    /// <summary>
    /// Godot lifecycle: wires controls and subscribes to <see cref="AudioManager"/> signals.
    /// </summary>
    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;

        _masterSlider = GetNode<HSlider>("%MasterSlider");
        _musicSlider = GetNode<HSlider>("%MusicSlider");
        _ambienceSlider = GetNode<HSlider>("%AmbienceSlider");
        _sfxSlider = GetNode<HSlider>("%SfxSlider");
        _masterValueLabel = GetNode<Label>("%MasterValueLabel");
        _musicValueLabel = GetNode<Label>("%MusicValueLabel");
        _ambienceValueLabel = GetNode<Label>("%AmbienceValueLabel");
        _sfxValueLabel = GetNode<Label>("%SfxValueLabel");
        _exploreButton = GetNode<Button>("%ExploreButton");
        _menuButton = GetNode<Button>("%MenuButton");
        _silenceButton = GetNode<Button>("%SilenceButton");
        _testSfxButton = GetNode<Button>("%TestSfxButton");
        _saveButton = GetNode<Button>("%SaveButton");
        _currentStateLabel = GetNode<Label>("%CurrentStateLabel");

        _testBeepStream = GenerateTestBeep();

        AudioManager manager = AudioManager.Instance;
        if (manager == null)
        {
            GD.PrintErr(
                "AudioSettingsMenu: AudioManager autoload missing. Add Scenes/Audio/AudioManager.tscn to Autoload.");
            _currentStateLabel.Text = "ERROR: AudioManager not found.";
            return;
        }

        manager.AudioStateChanged += OnAudioStateChanged;

        _masterSlider.ValueChanged += OnMasterSliderChanged;
        _musicSlider.ValueChanged += OnMusicSliderChanged;
        _ambienceSlider.ValueChanged += OnAmbienceSliderChanged;
        _sfxSlider.ValueChanged += OnSfxSliderChanged;

        _exploreButton.Pressed += OnExplorePressed;
        _menuButton.Pressed += OnMenuPressed;
        _silenceButton.Pressed += OnSilencePressed;
        _testSfxButton.Pressed += OnTestSfxPressed;
        _saveButton.Pressed += OnSavePressed;

        InitializeSlider(_masterSlider, _masterValueLabel, AudioBusName.Master);
        InitializeSlider(_musicSlider, _musicValueLabel, AudioBusName.Music);
        InitializeSlider(_ambienceSlider, _ambienceValueLabel, AudioBusName.Ambience);
        InitializeSlider(_sfxSlider, _sfxValueLabel, AudioBusName.Sfx);

        UpdateCurrentStateLabel(manager.CurrentState);
    }

    /// <summary>
    /// Godot lifecycle: unsubscribes from autoload signals.
    /// </summary>
    public override void _ExitTree()
    {
        AudioManager manager = AudioManager.Instance;
        if (manager != null)
        {
            manager.AudioStateChanged -= OnAudioStateChanged;
        }
    }

    /// <summary>
    /// Initialises a slider from the active settings snapshot.
    /// </summary>
    /// <param name="slider">Target slider.</param>
    /// <param name="valueLabel">Label to refresh.</param>
    /// <param name="busName">Bus constant.</param>
    private void InitializeSlider(HSlider slider, Label valueLabel, string busName)
    {
        AudioManager manager = AudioManager.Instance;
        if (manager == null)
        {
            return;
        }

        float current = manager.GetBusVolumeLinear(busName);
        slider.SetValueNoSignal(current);
        UpdateSliderLabel(valueLabel, current);
    }

    private void OnMasterSliderChanged(double value)
    {
        ApplySliderChange(AudioBusName.Master, _masterValueLabel, (float)value);
    }

    private void OnMusicSliderChanged(double value)
    {
        ApplySliderChange(AudioBusName.Music, _musicValueLabel, (float)value);
    }

    private void OnAmbienceSliderChanged(double value)
    {
        ApplySliderChange(AudioBusName.Ambience, _ambienceValueLabel, (float)value);
    }

    private void OnSfxSliderChanged(double value)
    {
        ApplySliderChange(AudioBusName.Sfx, _sfxValueLabel, (float)value);
    }

    private void ApplySliderChange(string busName, Label valueLabel, float linearValue)
    {
        AudioManager manager = AudioManager.Instance;
        if (manager == null)
        {
            return;
        }

        manager.SetBusVolumeLinear(busName, linearValue);
        UpdateSliderLabel(valueLabel, linearValue);
    }

    private void OnExplorePressed()
    {
        AudioManager manager = AudioManager.Instance;
        if (manager == null)
        {
            return;
        }

        manager.RequestAudioState(AudioState.Explore);
    }

    private void OnMenuPressed()
    {
        AudioManager manager = AudioManager.Instance;
        if (manager == null)
        {
            return;
        }

        manager.RequestAudioState(AudioState.Menu);
    }

    private void OnSilencePressed()
    {
        AudioManager manager = AudioManager.Instance;
        if (manager == null)
        {
            return;
        }

        manager.RequestAudioState(AudioState.Silence);
    }

    private void OnTestSfxPressed()
    {
        AudioManager manager = AudioManager.Instance;
        if (manager == null)
        {
            return;
        }

        manager.PlaySfx(_testBeepStream, 0.0f);
    }

    private void OnSavePressed()
    {
        AudioManager manager = AudioManager.Instance;
        if (manager == null)
        {
            return;
        }

        manager.PersistVolumeSettings();
        _currentStateLabel.Text = "Volumes saved. State = " + manager.CurrentState;
    }

    private void OnAudioStateChanged(int newStateValue)
    {
        AudioState state = (AudioState)newStateValue;
        UpdateCurrentStateLabel(state);
    }

    private void UpdateCurrentStateLabel(AudioState state)
    {
        _currentStateLabel.Text = "Current State: " + state;
    }

    private void UpdateSliderLabel(Label valueLabel, float linearValue)
    {
        int percent = Mathf.RoundToInt(linearValue * 100.0f);
        valueLabel.Text = percent.ToString() + "%";
    }

    /// <summary>
    /// Builds a short sine beep so SFX can be tested without importing a clip.
    /// </summary>
    /// <returns>WAV stream suitable for <see cref="AudioManager.PlaySfx"/>.</returns>
    private static AudioStream GenerateTestBeep()
    {
        AudioStreamWav wav = new AudioStreamWav();
        wav.Format = AudioStreamWav.FormatEnum.Format16Bits;
        wav.MixRate = 44100;
        wav.Stereo = false;

        int sampleCount = 44100 / 4;
        byte[] pcmData = new byte[sampleCount * 2];

        for (int i = 0; i < sampleCount; i++)
        {
            float timeSeconds = (float)i / 44100.0f;
            float sineWave = Mathf.Sin(timeSeconds * 880.0f * Mathf.Tau);
            float envelope = 1.0f - ((float)i / sampleCount);
            short pcmSample = (short)(sineWave * envelope * 16000);

            pcmData[i * 2] = (byte)(pcmSample & 0xFF);
            pcmData[(i * 2) + 1] = (byte)((pcmSample >> 8) & 0xFF);
        }

        wav.Data = pcmData;
        return wav;
    }
}
