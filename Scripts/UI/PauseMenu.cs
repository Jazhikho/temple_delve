using Godot;

/// <summary>
/// In-game pause overlay. Pauses the SceneTree and exposes Save, Load, Main Menu, and Quit.
/// </summary>
public partial class PauseMenu : CanvasLayer
{
    [Export] public NodePath ResumeButtonPath { get; set; }

    [Export] public NodePath SaveButtonPath { get; set; }

    [Export] public NodePath LoadButtonPath { get; set; }

    [Export] public NodePath MainMenuButtonPath { get; set; }

    [Export] public NodePath QuitButtonPath { get; set; }

    [Export] public NodePath MenuHostPath { get; set; }

    [Export] public string SaveLoadMenuScenePath { get; set; } = "res://Scenes/UI/SaveLoadMenu.tscn";

    [Signal]
    public delegate void ClosedEventHandler();

    private GameManager _gameManager;

    private Input.MouseModeEnum _previousMouseMode;

    /// <summary>
    /// Godot lifecycle: wires buttons and pauses the game tree.
    /// </summary>
    public override void _Ready()
    {
        _gameManager = GetNodeOrNull<GameManager>("/root/GameManager");

        Button resume = GetNode<Button>(ResumeButtonPath);
        Button save = GetNode<Button>(SaveButtonPath);
        Button load = GetNode<Button>(LoadButtonPath);
        Button mainMenu = GetNode<Button>(MainMenuButtonPath);
        Button quit = GetNode<Button>(QuitButtonPath);

        resume.Pressed += OnResumePressed;
        save.Pressed += OnSavePressed;
        load.Pressed += OnLoadPressed;
        mainMenu.Pressed += OnMainMenuPressed;
        quit.Pressed += OnQuitPressed;

        ProcessMode = ProcessModeEnum.Always;
        _previousMouseMode = Input.MouseMode;
        Input.MouseMode = Input.MouseModeEnum.Visible;
        GetTree().Paused = true;

        TryRequestMenuAudio();
    }

    /// <summary>
    /// Forwards Escape to resume when the pause menu is focused.
    /// </summary>
    /// <param name="inputEvent">Unhandled input event.</param>
    public override void _UnhandledInput(InputEvent inputEvent)
    {
        if (inputEvent.IsActionPressed("toggle_pause"))
        {
            OnResumePressed();
            GetViewport().SetInputAsHandled();
        }
    }

    private void OnResumePressed()
    {
        Close();
    }

    private void OnSavePressed()
    {
        OpenSaveLoadMenu(SaveLoadMenu.MenuMode.Save);
    }

    private void OnLoadPressed()
    {
        OpenSaveLoadMenu(SaveLoadMenu.MenuMode.Load);
    }

    private void OnMainMenuPressed()
    {
        if (_gameManager != null)
        {
            _gameManager.ReturnToBoot();
        }
    }

    private void OnQuitPressed()
    {
        if (_gameManager != null)
        {
            _gameManager.RequestQuit();
        }
    }

    private void OpenSaveLoadMenu(SaveLoadMenu.MenuMode mode)
    {
        Node host = GetNodeOrNull<Node>(MenuHostPath);
        if (host == null)
        {
            host = this;
        }

        PackedScene packed = GD.Load<PackedScene>(SaveLoadMenuScenePath);
        if (packed == null)
        {
            GD.PrintErr("PauseMenu.OpenSaveLoadMenu: Could not load SaveLoadMenu scene.");
            return;
        }

        SaveLoadMenu menu = packed.Instantiate<SaveLoadMenu>();
        menu.Mode = mode;
        host.AddChild(menu);
    }

    /// <summary>
    /// Closes the overlay from <see cref="GameManager"/> (Escape toggle or returning to boot).
    /// </summary>
    /// <param name="restoreExploreAudio">When true, requests explore gameplay audio like Resume.</param>
    public void CloseFromGameManager(bool restoreExploreAudio)
    {
        if (restoreExploreAudio)
        {
            Close();
            return;
        }

        GetTree().Paused = false;
        Input.MouseMode = _previousMouseMode;
        EmitSignal(SignalName.Closed);
        QueueFree();
    }

    private void Close()
    {
        TryRequestExploreAudio();
        GetTree().Paused = false;
        Input.MouseMode = _previousMouseMode;
        EmitSignal(SignalName.Closed);
        QueueFree();
    }

    /// <summary>
    /// Requests menu-state audio while the pause overlay is visible.
    /// </summary>
    private void TryRequestMenuAudio()
    {
        AudioManager manager = AudioManager.Instance;
        if (manager != null)
        {
            manager.RequestAudioState(AudioState.Menu);
        }
    }

    /// <summary>
    /// Returns gameplay audio after closing the pause menu.
    /// </summary>
    private void TryRequestExploreAudio()
    {
        AudioManager manager = AudioManager.Instance;
        if (manager != null)
        {
            manager.RequestAudioState(AudioState.Explore);
        }
    }
}
