using Godot;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Autoload orchestrator for boot, sessions, save/load, auto-save, and quit.
/// Works with SiteManager, WorldState, and WorldFlags without replacing travel.
/// </summary>
public partial class GameManager : Node
{
    public const string AutoSaveSlotId = "auto_0";

    public const int ManualSlotCount = 3;

    public const float AutoSaveIntervalSeconds = 300f;

    public const int SaveSchemaVersion = 1;

    public const string BootScenePath = "res://Scenes/Boot.tscn";

    public const string PauseMenuScenePath = "res://Scenes/UI/PauseMenu.tscn";

    public const string PlayerKnowledgeResourcePath = "res://Data/player_knowledge.tres";

    public const string QuitSaveName = "Quit-save";

    public const string AutoSaveName = "Auto-save";

    [Signal]
    public delegate void SaveStartedEventHandler(string slotId);

    [Signal]
    public delegate void SaveCompletedEventHandler(string slotId, bool success);

    [Signal]
    public delegate void LoadStartedEventHandler(string slotId);

    [Signal]
    public delegate void LoadCompletedEventHandler(string slotId, bool success);

    [Signal]
    public delegate void NewGameStartedEventHandler();

    [Signal]
    public delegate void ReturnedToBootEventHandler();

    public SaveData CurrentSave { get; private set; }

    public double SessionPlayTimeSeconds { get; private set; }

    public bool IsSaving { get; private set; }

    public bool HasActiveSession
    {
        get
        {
            return CurrentSave != null;
        }
    }

    public string GameVersionLabel { get; private set; } = "0.0.1";

    private SiteManager _siteManager;

    private WorldState _worldState;

    private WorldFlags _worldFlags;

    private Godot.Timer _autoSaveTimer;

    private PauseMenu _activePauseMenu;

    private PlayerController _activePlayer;

    private PlayerKnowledge _playerKnowledge;

    /// <summary>
    /// Returns manual slot id for 1-based index (1..ManualSlotCount).
    /// </summary>
    /// <param name="oneBasedIndex">1 for slot_1, 2 for slot_2, etc.</param>
    /// <returns>Slot id string.</returns>
    public static string GetManualSlotId(int oneBasedIndex)
    {
        return "slot_" + oneBasedIndex;
    }

    /// <summary>
    /// Returns all slot ids used by the save UI (auto plus manual slots).
    /// </summary>
    /// <returns>Ordered slot id list.</returns>
    public static string[] GetAllKnownSlotIds()
    {
        List<string> ids = new List<string>();
        ids.Add(AutoSaveSlotId);
        for (int i = 1; i <= ManualSlotCount; i++)
        {
            ids.Add(GetManualSlotId(i));
        }

        return ids.ToArray();
    }

    /// <summary>
    /// Called by PlayerController when it enters the tree, providing a typed reference
    /// for save captures and state restoration.
    /// </summary>
    /// <param name="player">The active player controller instance.</param>
    public void RegisterPlayer(PlayerController player)
    {
        _activePlayer = player;
    }

    /// <summary>
    /// Called by PlayerController when it exits the tree.
    /// Clears the reference only if it matches the departing instance.
    /// </summary>
    /// <param name="player">The departing player controller instance.</param>
    public void UnregisterPlayer(PlayerController player)
    {
        if (_activePlayer == player)
        {
            _activePlayer = null;
        }
    }

    /// <summary>
    /// Godot lifecycle: wires autoloads, timers, and quit handling.
    /// </summary>
    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;

        _siteManager = GetNodeOrNull<SiteManager>("/root/SiteManager");
        _worldState = GetNodeOrNull<WorldState>("/root/WorldState");
        _worldFlags = GetNodeOrNull<WorldFlags>("/root/WorldFlags");

        if (_siteManager == null)
        {
            GD.PrintErr("GameManager: SiteManager autoload is missing.");
        }

        if (_worldState == null)
        {
            GD.PrintErr("GameManager: WorldState autoload is missing.");
        }

        if (_worldFlags == null)
        {
            GD.PrintErr("GameManager: WorldFlags autoload is missing.");
        }

        _autoSaveTimer = new Godot.Timer();
        _autoSaveTimer.Name = "AutoSaveTimer";
        _autoSaveTimer.OneShot = false;
        _autoSaveTimer.Autostart = false;
        _autoSaveTimer.WaitTime = AutoSaveIntervalSeconds;
        _autoSaveTimer.ProcessCallback = Godot.Timer.TimerProcessCallback.Idle;
        _autoSaveTimer.Timeout += OnAutoSaveTimerTimeout;
        AddChild(_autoSaveTimer);

        if (_siteManager != null)
        {
            _siteManager.TravelCompleted += OnTravelCompletedAutoSave;
        }

        GetTree().AutoAcceptQuit = false;

        _playerKnowledge = GD.Load<PlayerKnowledge>(PlayerKnowledgeResourcePath);
        if (_playerKnowledge == null)
        {
            GD.PrintErr(
                $"GameManager: Could not load PlayerKnowledge from '{PlayerKnowledgeResourcePath}'.");
        }

        Variant configuredVersion = ProjectSettings.GetSetting("application/config/version", "0.0.1");
        string asString = configuredVersion.AsString();
        if (!string.IsNullOrEmpty(asString))
        {
            GameVersionLabel = asString;
        }
    }

    /// <summary>
    /// Accumulates session play time while a session is active.
    /// </summary>
    /// <param name="delta">Elapsed seconds.</param>
    public override void _Process(double delta)
    {
        if (CurrentSave == null)
        {
            return;
        }

        if (IsSaving)
        {
            return;
        }

        SessionPlayTimeSeconds += delta;
    }

    /// <summary>
    /// Handles window close: quit-save then exit the application.
    /// </summary>
    /// <param name="what">Godot notification id.</param>
    public override void _Notification(int what)
    {
        if (what == NotificationWMCloseRequest)
        {
            PerformQuitSaveAndExit();
        }
    }

    /// <summary>
    /// Toggles the pause menu when toggle_pause is pressed and a session is active.
    /// </summary>
    /// <param name="inputEvent">Input event from the tree.</param>
    public override void _UnhandledInput(InputEvent inputEvent)
    {
        if (!inputEvent.IsActionPressed("toggle_pause"))
        {
            return;
        }

        if (!HasActiveSession)
        {
            return;
        }

        Node currentScene = GetTree().CurrentScene;
        if (currentScene != null && currentScene.SceneFilePath == BootScenePath)
        {
            return;
        }

        TogglePauseMenu();
    }

    /// <summary>
    /// Starts a new game from the configured starting site.
    /// </summary>
    public async void StartNewGame()
    {
        if (_siteManager == null)
        {
            GD.PrintErr("GameManager.StartNewGame: SiteManager autoload missing.");
            return;
        }

        SiteData startSite = _siteManager.GetSiteData(_siteManager.StartingSiteId);
        if (startSite == null)
        {
            GD.PrintErr("GameManager.StartNewGame: StartingSiteId '"
                + _siteManager.StartingSiteId + "' not found in MapData.");
            return;
        }

        ResetRuntimeState();

        SaveData freshSave = new SaveData();
        freshSave.Version = SaveSchemaVersion;
        freshSave.GameVersion = GameVersionLabel;
        freshSave.SlotId = AutoSaveSlotId;
        freshSave.CurrentSiteId = startSite.SiteId;
        freshSave.CurrentSiteDisplayName = startSite.DisplayName;
        freshSave.Player = new PlayerSaveData();

        CurrentSave = freshSave;
        SessionPlayTimeSeconds = 0;
        _autoSaveTimer.Start();

        EmitSignal(SignalName.NewGameStarted);

        bool sceneOk = await ChangeSceneWithOptionalPlayerApplyAsync(startSite.ScenePath, null);
        if (sceneOk)
        {
            TryRequestAudioState(AudioState.Explore);
        }
    }

    /// <summary>
    /// Loads a save slot after schema validation and restores runtime state.
    /// </summary>
    /// <param name="slotId">Slot to load.</param>
    public async void LoadGame(string slotId)
    {
        EmitSignal(SignalName.LoadStarted, slotId);

        if (!SaveSystem.SlotExists(slotId))
        {
            GD.PrintErr("GameManager.LoadGame: Slot '" + slotId + "' does not exist.");
            EmitSignal(SignalName.LoadCompleted, slotId, false);
            return;
        }

        SaveData data = SaveSystem.Load(slotId);
        if (data == null)
        {
            GD.PrintErr("GameManager.LoadGame: Failed to read save data for '" + slotId + "'.");
            EmitSignal(SignalName.LoadCompleted, slotId, false);
            return;
        }

        string validationError;
        if (!SaveData.TryValidateForLoad(data, SaveSchemaVersion, out validationError))
        {
            GD.PrintErr("GameManager.LoadGame: " + validationError);
            EmitSignal(SignalName.LoadCompleted, slotId, false);
            return;
        }

        if (_siteManager != null)
        {
            string metaError;
            if (!TryValidateMetadataAgainstSave(slotId, data, out metaError))
            {
                GD.PrintErr("GameManager.LoadGame: " + metaError);
                EmitSignal(SignalName.LoadCompleted, slotId, false);
                return;
            }
        }

        SiteData destinationSite = null;
        if (_siteManager != null)
        {
            destinationSite = _siteManager.GetSiteData(data.CurrentSiteId);
        }

        if (destinationSite == null)
        {
            GD.PrintErr("GameManager.LoadGame: Current site '"
                + data.CurrentSiteId + "' not found in MapData.");
            EmitSignal(SignalName.LoadCompleted, slotId, false);
            return;
        }

        ResetRuntimeState();

        CurrentSave = data;
        SessionPlayTimeSeconds = data.PlayTimeSeconds;

        if (_worldFlags != null)
        {
            _worldFlags.RestoreFromSnapshot(data.Flags);
        }

        if (_worldState != null)
        {
            _worldState.RestoreFromSnapshot(data.SiteStates);
        }

        RestorePlayerKnowledge(data.Player);

        _autoSaveTimer.Start();

        bool sceneOk = await ChangeSceneWithOptionalPlayerApplyAsync(
            destinationSite.ScenePath,
            data.Player);
        if (sceneOk)
        {
            TryRequestAudioState(AudioState.Explore);
        }

        EmitSignal(SignalName.LoadCompleted, slotId, sceneOk);
    }

    /// <summary>
    /// Captures state and writes to the given slot (background file I/O).
    /// </summary>
    /// <param name="slotId">Target slot id.</param>
    /// <param name="saveName">Display name for metadata.</param>
    public void SaveGame(string slotId, string saveName)
    {
        if (CurrentSave == null)
        {
            GD.PrintErr("GameManager.SaveGame: No active session to save.");
            return;
        }

        if (IsSaving)
        {
            GD.Print("GameManager.SaveGame: Save already in progress; request for '"
                + slotId + "' ignored.");
            return;
        }

        PopulateSaveDataForWrite(slotId, saveName);

        SaveSystem.EnsureSaveDirectoryExists();

        bool serialized = SaveSystem.SerializeToJson(CurrentSave, out string saveJson, out string metaJson);
        if (!serialized)
        {
            GD.PrintErr("GameManager.SaveGame: Serialization failed for '" + slotId + "'.");
            EmitSignal(SignalName.SaveCompleted, slotId, false);
            return;
        }

        string absSavePath = SaveSystem.GetAbsoluteSavePath(slotId);
        string absMetaPath = SaveSystem.GetAbsoluteMetaPath(slotId);

        IsSaving = true;
        EmitSignal(SignalName.SaveStarted, slotId);

        string capturedSlotId = slotId;
        Thread writeThread = new Thread(() =>
        {
            bool success = SaveSystem.WriteAtomic(absSavePath, absMetaPath, saveJson, metaJson);
            Callable.From(() => FinishSaveOnMainThread(capturedSlotId, success)).CallDeferred();
        });
        writeThread.IsBackground = true;
        writeThread.Start();
    }

    /// <summary>
    /// Returns to the boot scene and clears the active session.
    /// </summary>
    public void ReturnToBoot()
    {
        ClosePauseMenuIfOpen(false);
        _autoSaveTimer.Stop();
        CurrentSave = null;
        SessionPlayTimeSeconds = 0;
        if (_worldState != null)
        {
            _worldState.ResetAll();
        }

        if (_worldFlags != null)
        {
            _worldFlags.ResetAll();
        }

        ResetPlayerKnowledge();
        TryRequestAudioState(AudioState.Menu);
        GetTree().ChangeSceneToFile(BootScenePath);
        EmitSignal(SignalName.ReturnedToBoot);
    }

    /// <summary>
    /// Performs quit-save (when a session exists) then quits the application.
    /// </summary>
    public void RequestQuit()
    {
        PerformQuitSaveAndExit();
    }

    private void FinishSaveOnMainThread(string slotId, bool success)
    {
        IsSaving = false;
        EmitSignal(SignalName.SaveCompleted, slotId, success);
        if (!success)
        {
            GD.PrintErr("GameManager: Save to slot '" + slotId + "' failed.");
        }
    }

    private void ResetRuntimeState()
    {
        if (_worldState != null)
        {
            _worldState.ResetAll();
        }

        if (_worldFlags != null)
        {
            _worldFlags.ResetAll();
        }

        ResetPlayerKnowledge();
        ClosePauseMenuIfOpen();
    }

    private void PopulateSaveDataForWrite(string slotId, string saveName)
    {
        CurrentSave.Version = SaveSchemaVersion;
        CurrentSave.GameVersion = GameVersionLabel;
        CurrentSave.SlotId = slotId;
        CurrentSave.SaveName = saveName;
        CurrentSave.SavedAtIso = DateTime.UtcNow.ToString("o");
        CurrentSave.PlayTimeSeconds = SessionPlayTimeSeconds;

        if (_siteManager != null)
        {
            CurrentSave.CurrentSiteId = _siteManager.CurrentSiteId;
            SiteData current = _siteManager.GetSiteData(_siteManager.CurrentSiteId);
            if (current != null)
            {
                CurrentSave.CurrentSiteDisplayName = current.DisplayName;
            }
        }

        if (_activePlayer != null && IsInstanceValid(_activePlayer))
        {
            CurrentSave.Player = _activePlayer.CaptureSaveState();
        }
        else
        {
            GD.PrintErr(
                "GameManager: No active player registered; keeping last known player state.");
        }

        if (_worldState != null)
        {
            _worldState.CaptureCurrentSiteState(CurrentSave.CurrentSiteId);
            CurrentSave.SiteStates = _worldState.BuildSnapshot();
        }

        if (_worldFlags != null)
        {
            CurrentSave.Flags = _worldFlags.BuildSnapshot();
        }

        MergeKnowledgeIntoSave(CurrentSave.Player);
    }

    private void MergeKnowledgeIntoSave(PlayerSaveData playerData)
    {
        if (_playerKnowledge == null)
        {
            return;
        }

        PlayerKnowledge knowledge = _playerKnowledge;

        playerData.KnowledgeGuesses.Clear();
        playerData.KnowledgeFound.Clear();

        foreach (Variant key in knowledge.Guesses.Keys)
        {
            string keyString = key.AsString();
            Variant value = knowledge.Guesses[key];
            playerData.KnowledgeGuesses[keyString] = value.AsString();
        }

        for (int i = 0; i < knowledge.Found.Count; i++)
        {
            playerData.KnowledgeFound.Add(knowledge.Found[i]);
        }
    }

    private async Task<bool> ChangeSceneWithOptionalPlayerApplyAsync(
        string scenePath,
        PlayerSaveData pendingPlayerState)
    {
        Error sceneLoadError = GetTree().ChangeSceneToFile(scenePath);
        if (sceneLoadError != Error.Ok)
        {
            GD.PrintErr("GameManager: ChangeSceneToFile failed for '" + scenePath
                + "' with error " + sceneLoadError + ".");
            return false;
        }

        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);

        if (pendingPlayerState == null)
        {
            return true;
        }

        if (_activePlayer == null || !IsInstanceValid(_activePlayer))
        {
            GD.PrintErr(
                "GameManager: No PlayerController registered after scene load; "
                + "saved player state cannot be applied.");
            return false;
        }

        _activePlayer.ApplySaveState(pendingPlayerState);
        return true;
    }

    private void OnAutoSaveTimerTimeout()
    {
        if (CurrentSave == null)
        {
            return;
        }

        SaveGame(AutoSaveSlotId, AutoSaveName);
    }

    private void OnTravelCompletedAutoSave(string siteId)
    {
        if (CurrentSave == null)
        {
            return;
        }

        SaveGame(AutoSaveSlotId, AutoSaveName);
    }

    private void PerformQuitSaveAndExit()
    {
        if (CurrentSave != null)
        {
            PopulateSaveDataForWrite(AutoSaveSlotId, QuitSaveName);
            bool ok = SaveSystem.SaveSync(CurrentSave);
            if (!ok)
            {
                GD.PrintErr("GameManager: Quit-save failed; exiting anyway.");
            }
        }

        GetTree().Quit();
    }

    private void TogglePauseMenu()
    {
        if (_activePauseMenu != null && IsInstanceValid(_activePauseMenu))
        {
            ClosePauseMenuIfOpen();
            return;
        }

        PackedScene pauseScene = GD.Load<PackedScene>(PauseMenuScenePath);
        if (pauseScene == null)
        {
            GD.PrintErr("GameManager.TogglePauseMenu: Could not load '" + PauseMenuScenePath + "'.");
            return;
        }

        _activePauseMenu = pauseScene.Instantiate<PauseMenu>();
        _activePauseMenu.Closed += OnPauseMenuClosed;
        GetTree().Root.AddChild(_activePauseMenu);
    }

    private void ClosePauseMenuIfOpen(bool restoreExploreAudio = true)
    {
        if (_activePauseMenu != null && IsInstanceValid(_activePauseMenu))
        {
            _activePauseMenu.CloseFromGameManager(restoreExploreAudio);
            return;
        }

        _activePauseMenu = null;
        GetTree().Paused = false;
    }

    private void OnPauseMenuClosed()
    {
        _activePauseMenu = null;
        GetTree().Paused = false;
    }

    private void ResetPlayerKnowledge()
    {
        if (_playerKnowledge == null)
        {
            return;
        }

        PlayerKnowledge knowledge = _playerKnowledge;
        knowledge.Guesses.Clear();
        knowledge.Found.Clear();
        knowledge.EmitSignal(PlayerKnowledge.SignalName.KnowledgeChanged);
    }

    private void RestorePlayerKnowledge(PlayerSaveData playerData)
    {
        if (_playerKnowledge == null)
        {
            return;
        }

        PlayerKnowledge knowledge = _playerKnowledge;
        knowledge.Guesses.Clear();
        knowledge.Found.Clear();

        foreach (KeyValuePair<string, string> pair in playerData.KnowledgeGuesses)
        {
            knowledge.Guesses[pair.Key] = pair.Value;
        }

        foreach (string foundId in playerData.KnowledgeFound)
        {
            knowledge.Found.Add(foundId);
        }

        knowledge.EmitSignal(PlayerKnowledge.SignalName.KnowledgeChanged);
    }

    /// <summary>
    /// When a .meta.json exists, ensures its schema version matches the save body
    /// so partially-written or mismatched pairs are rejected.
    /// </summary>
    private static bool TryValidateMetadataAgainstSave(
        string slotId,
        SaveData data,
        out string errorMessage)
    {
        errorMessage = "";
        SaveMetadata meta = SaveSystem.LoadMetadata(slotId);
        if (meta == null)
        {
            return true;
        }

        if (meta.Version != data.Version)
        {
            errorMessage =
                "Metadata schema version "
                + meta.Version
                + " does not match save file version "
                + data.Version
                + " for slot '"
                + slotId
                + "'.";
            return false;
        }

        return true;
    }

    private static void TryRequestAudioState(AudioState state)
    {
        AudioManager manager = AudioManager.Instance;
        if (manager != null)
        {
            manager.RequestAudioState(state);
        }
    }
}
