using Godot;

/// <summary>
/// Autoload audio service: state-driven music/ambience transitions from <see cref="AudioStateLibrary"/>,
/// per-bus volume from <see cref="AudioSettingsResource"/>, and pooled one-shot SFX.
/// </summary>
public partial class AudioManager : Node
{
    private const float SilentVolumeDb = -80.0f;

    private const string UserSettingsPath = "user://audio_settings.tres";

    private const int SfxPoolSize = 8;

    public static AudioManager Instance { get; private set; }

    [Signal]
    public delegate void AudioStateChangedEventHandler(int newState);

    [Signal]
    public delegate void BusVolumeChangedEventHandler(string busName, float linearVolume);

    [Export]
    public AudioStateLibrary StateLibrary { get; set; }

    [Export]
    public AudioSettingsResource DefaultSettings { get; set; }

    [Export(PropertyHint.Range, "0.05,10.0,0.05")]
    public float TransitionFadeSeconds { get; set; } = 1.5f;

    private AudioStreamPlayer _musicPlayer;

    private AudioStreamPlayer _ambiencePlayer;

    private AudioStreamPlayer[] _sfxPool;

    private int _nextSfxIndex;

    private AudioSettingsResource _activeSettings;

    private AudioState _currentState = AudioState.Silence;

    private Tween _musicTween;

    private Tween _ambienceTween;

    /// <summary>
    /// Gets the last requested high-level audio state.
    /// </summary>
    public AudioState CurrentState
    {
        get
        {
            return _currentState;
        }
    }

    /// <summary>
    /// Gets the in-memory volume settings resource (clone of defaults or loaded user file).
    /// </summary>
    public AudioSettingsResource ActiveSettings
    {
        get
        {
            return _activeSettings;
        }
    }

    /// <summary>
    /// Godot lifecycle: registers singleton, validates buses and exports, builds SFX pool, loads settings.
    /// </summary>
    public override void _Ready()
    {
        if (Instance != null && Instance != this)
        {
            GD.PrintErr("AudioManager: duplicate autoload instance; freeing duplicate.");
            QueueFree();
            return;
        }

        Instance = this;

        ProcessMode = ProcessModeEnum.Always;

        _musicPlayer = GetNodeOrNull<AudioStreamPlayer>("MusicPlayer");
        _ambiencePlayer = GetNodeOrNull<AudioStreamPlayer>("AmbiencePlayer");

        ValidateConfiguration();
        InitializeSfxPool();
        LoadOrInitializeSettings();
        ApplySettingsToBuses();

        if (_musicPlayer != null)
        {
            _musicPlayer.VolumeDb = SilentVolumeDb;
        }

        if (_ambiencePlayer != null)
        {
            _ambiencePlayer.VolumeDb = SilentVolumeDb;
        }
    }

    /// <summary>
    /// Godot lifecycle: clears singleton reference and persists volume levels.
    /// </summary>
    public override void _ExitTree()
    {
        if (Instance != this)
        {
            return;
        }

        PersistVolumeSettings();
        Instance = null;
    }

    /// <summary>
    /// Requests a transition to a new audio state using the configured library entries.
    /// </summary>
    /// <param name="newState">Target state.</param>
    public void RequestAudioState(AudioState newState)
    {
        if (newState == _currentState)
        {
            return;
        }

        AudioStateConfig config = ResolveConfig(newState);
        if (config == null)
        {
            GD.PrintErr(
                "AudioManager.RequestAudioState: no AudioStateConfig for '"
                + newState
                + "'. Transition aborted.");
            return;
        }

        TransitionToConfig(config);
        _currentState = newState;
        EmitSignal(SignalName.AudioStateChanged, (int)newState);
    }

    /// <summary>
    /// Sets bus volume from linear 0–1, updates the active settings resource, and emits <see cref="BusVolumeChanged"/>.
    /// Does not write to disk; call <see cref="PersistVolumeSettings"/> to save.
    /// </summary>
    /// <param name="busName">A constant from <see cref="AudioBusName"/>.</param>
    /// <param name="linearVolume">Linear gain before dB conversion.</param>
    public void SetBusVolumeLinear(string busName, float linearVolume)
    {
        int busIndex = AudioServer.GetBusIndex(busName);
        if (busIndex < 0)
        {
            GD.PrintErr("AudioManager.SetBusVolumeLinear: bus '" + busName + "' is missing.");
            return;
        }

        float clampedLinear = Mathf.Clamp(linearVolume, 0.0f, 1.0f);
        float volumeDb = Mathf.LinearToDb(clampedLinear);
        if (clampedLinear <= 0.0f)
        {
            volumeDb = SilentVolumeDb;
        }

        AudioServer.SetBusVolumeDb(busIndex, volumeDb);
        StoreSettingForBus(busName, clampedLinear);
        EmitSignal(SignalName.BusVolumeChanged, busName, clampedLinear);
    }

    /// <summary>
    /// Returns the stored linear volume for the named bus from the active settings resource.
    /// </summary>
    /// <param name="busName">A constant from <see cref="AudioBusName"/>.</param>
    /// <returns>Linear volume 0–1, or 0 when unknown.</returns>
    public float GetBusVolumeLinear(string busName)
    {
        if (_activeSettings == null)
        {
            return 0.0f;
        }

        if (busName == AudioBusName.Master)
        {
            return _activeSettings.MasterVolumeLinear;
        }

        if (busName == AudioBusName.Music)
        {
            return _activeSettings.MusicVolumeLinear;
        }

        if (busName == AudioBusName.Ambience)
        {
            return _activeSettings.AmbienceVolumeLinear;
        }

        if (busName == AudioBusName.Sfx)
        {
            return _activeSettings.SfxVolumeLinear;
        }

        GD.PrintErr("AudioManager.GetBusVolumeLinear: unknown bus '" + busName + "'.");
        return 0.0f;
    }

    /// <summary>
    /// Writes <see cref="_activeSettings"/> to user://audio_settings.tres.
    /// </summary>
    public void PersistVolumeSettings()
    {
        if (_activeSettings == null)
        {
            GD.PrintErr("AudioManager.PersistVolumeSettings: no active settings to save.");
            return;
        }

        Error saveResult = ResourceSaver.Save(_activeSettings, UserSettingsPath);
        if (saveResult != Error.Ok)
        {
            GD.PrintErr(
                "AudioManager.PersistVolumeSettings: save failed for '"
                + UserSettingsPath
                + "' with error "
                + saveResult
                + ".");
        }
    }

    /// <summary>
    /// Plays a one-shot through the pooled SFX players on the SFX bus.
    /// </summary>
    /// <param name="stream">Stream to play; must not be null.</param>
    /// <param name="volumeDb">Per-instance volume in dB.</param>
    public void PlaySfx(AudioStream stream, float volumeDb = 0.0f)
    {
        if (stream == null)
        {
            GD.PrintErr("AudioManager.PlaySfx: stream is null.");
            return;
        }

        if (_sfxPool == null || _sfxPool.Length == 0)
        {
            GD.PrintErr("AudioManager.PlaySfx: SFX pool is not initialised.");
            return;
        }

        AudioStreamPlayer player = _sfxPool[_nextSfxIndex];
        player.Stream = stream;
        player.VolumeDb = volumeDb;
        player.Play();

        if (!player.Playing)
        {
            GD.PrintErr(
                "AudioManager.PlaySfx: playback failed for '"
                + stream.ResourcePath
                + "'. Check import and SFX bus.");
        }

        _nextSfxIndex = (_nextSfxIndex + 1) % SfxPoolSize;
    }

    private void ValidateConfiguration()
    {
        if (_musicPlayer == null)
        {
            GD.PrintErr("AudioManager: child 'MusicPlayer' is missing.");
        }

        if (_ambiencePlayer == null)
        {
            GD.PrintErr("AudioManager: child 'AmbiencePlayer' is missing.");
        }

        if (StateLibrary == null)
        {
            GD.PrintErr("AudioManager: StateLibrary export is not assigned.");
        }
        else
        {
            if (StateLibrary.SilenceState == null)
            {
                GD.PrintErr("AudioManager: StateLibrary.SilenceState is not assigned.");
            }

            if (StateLibrary.ExploreState == null)
            {
                GD.PrintErr("AudioManager: StateLibrary.ExploreState is not assigned.");
            }

            if (StateLibrary.MenuState == null)
            {
                GD.PrintErr("AudioManager: StateLibrary.MenuState is not assigned.");
            }
        }

        VerifyBusExists(AudioBusName.Master);
        VerifyBusExists(AudioBusName.Music);
        VerifyBusExists(AudioBusName.Ambience);
        VerifyBusExists(AudioBusName.Sfx);
    }

    private void VerifyBusExists(string busName)
    {
        if (AudioServer.GetBusIndex(busName) < 0)
        {
            GD.PrintErr(
                "AudioManager: required bus '"
                + busName
                + "' is missing. Ensure default_bus_layout.tres is at the project root.");
        }
    }

    private void InitializeSfxPool()
    {
        _sfxPool = new AudioStreamPlayer[SfxPoolSize];
        _nextSfxIndex = 0;

        for (int i = 0; i < SfxPoolSize; i++)
        {
            AudioStreamPlayer player = new AudioStreamPlayer();
            player.Name = "SfxPoolSlot" + i;
            player.Bus = AudioBusName.Sfx;
            AddChild(player);
            _sfxPool[i] = player;
        }
    }

    private AudioStateConfig ResolveConfig(AudioState state)
    {
        if (StateLibrary == null)
        {
            return null;
        }

        if (state == AudioState.Silence)
        {
            return StateLibrary.SilenceState;
        }

        if (state == AudioState.Explore)
        {
            return StateLibrary.ExploreState;
        }

        if (state == AudioState.Menu)
        {
            return StateLibrary.MenuState;
        }

        return null;
    }

    private void TransitionToConfig(AudioStateConfig config)
    {
        _musicTween = TransitionChannel(_musicTween, _musicPlayer, config.MusicTrack, config.MusicVolumeDb);
        _ambienceTween = TransitionChannel(
            _ambienceTween,
            _ambiencePlayer,
            config.AmbienceTrack,
            config.AmbienceVolumeDb);
    }

    /// <summary>
    /// Builds a fade / swap / fade-in sequence for one stream player.
    /// </summary>
    /// <param name="existingTween">Previous tween for this channel, if any.</param>
    /// <param name="player">Target player.</param>
    /// <param name="targetStream">Next stream, or null for silence.</param>
    /// <param name="targetVolumeDb">Final volume in dB when a stream is playing.</param>
    /// <returns>The new tween driving this channel.</returns>
    private Tween TransitionChannel(
        Tween existingTween,
        AudioStreamPlayer player,
        AudioStream targetStream,
        float targetVolumeDb)
    {
        if (player == null)
        {
            return null;
        }

        if (existingTween != null && IsInstanceValid(existingTween))
        {
            existingTween.Kill();
        }

        Tween tween = CreateTween();
        tween.SetTrans(Tween.TransitionType.Sine);
        tween.SetEase(Tween.EaseType.InOut);

        bool sameStream = false;
        if (targetStream != null)
        {
            if (player.Stream == targetStream && player.Playing)
            {
                sameStream = true;
            }
        }

        if (sameStream)
        {
            tween.TweenProperty(player, "volume_db", targetVolumeDb, TransitionFadeSeconds);
            return tween;
        }

        float halfDuration = TransitionFadeSeconds * 0.5f;
        if (player.Playing)
        {
            tween.TweenProperty(player, "volume_db", SilentVolumeDb, halfDuration);
        }

        tween.TweenCallback(Callable.From(() => SwapStream(player, targetStream)));

        if (targetStream != null)
        {
            tween.TweenProperty(player, "volume_db", targetVolumeDb, halfDuration);
        }

        return tween;
    }

    /// <summary>
    /// Stops the player, assigns the stream, and starts playback at silence for fade-in.
    /// </summary>
    /// <param name="player">Channel player.</param>
    /// <param name="newStream">Next stream, or null.</param>
    private void SwapStream(AudioStreamPlayer player, AudioStream newStream)
    {
        player.Stop();
        player.Stream = newStream;

        if (newStream == null)
        {
            return;
        }

        player.VolumeDb = SilentVolumeDb;
        player.Play();

        if (!player.Playing)
        {
            GD.PrintErr(
                "AudioManager.SwapStream: playback failed for '"
                + newStream.ResourcePath
                + "'. Check import and bus routing.");
        }
    }

    private void LoadOrInitializeSettings()
    {
        if (ResourceLoader.Exists(UserSettingsPath))
        {
            Resource loaded = ResourceLoader.Load(UserSettingsPath);
            if (loaded is AudioSettingsResource persisted)
            {
                _activeSettings = persisted;
                return;
            }

            GD.PrintErr(
                "AudioManager: '"
                + UserSettingsPath
                + "' exists but is not an AudioSettingsResource; using defaults.");
        }

        if (DefaultSettings == null)
        {
            GD.PrintErr("AudioManager: DefaultSettings export missing; creating runtime defaults.");
            _activeSettings = new AudioSettingsResource();
            return;
        }

        _activeSettings = (AudioSettingsResource)DefaultSettings.Duplicate();
    }

    private void ApplySettingsToBuses()
    {
        if (_activeSettings == null)
        {
            return;
        }

        ApplyLinearToBus(AudioBusName.Master, _activeSettings.MasterVolumeLinear);
        ApplyLinearToBus(AudioBusName.Music, _activeSettings.MusicVolumeLinear);
        ApplyLinearToBus(AudioBusName.Ambience, _activeSettings.AmbienceVolumeLinear);
        ApplyLinearToBus(AudioBusName.Sfx, _activeSettings.SfxVolumeLinear);
    }

    private void ApplyLinearToBus(string busName, float linearVolume)
    {
        int busIndex = AudioServer.GetBusIndex(busName);
        if (busIndex < 0)
        {
            return;
        }

        float clampedLinear = Mathf.Clamp(linearVolume, 0.0f, 1.0f);
        float volumeDb = Mathf.LinearToDb(clampedLinear);
        if (clampedLinear <= 0.0f)
        {
            volumeDb = SilentVolumeDb;
        }

        AudioServer.SetBusVolumeDb(busIndex, volumeDb);
    }

    private void StoreSettingForBus(string busName, float clampedLinear)
    {
        if (_activeSettings == null)
        {
            return;
        }

        if (busName == AudioBusName.Master)
        {
            _activeSettings.MasterVolumeLinear = clampedLinear;
            return;
        }

        if (busName == AudioBusName.Music)
        {
            _activeSettings.MusicVolumeLinear = clampedLinear;
            return;
        }

        if (busName == AudioBusName.Ambience)
        {
            _activeSettings.AmbienceVolumeLinear = clampedLinear;
            return;
        }

        if (busName == AudioBusName.Sfx)
        {
            _activeSettings.SfxVolumeLinear = clampedLinear;
        }
    }
}
