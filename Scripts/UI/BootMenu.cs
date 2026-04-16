using Godot;
using System;

/// <summary>
/// Root menu shown as the game's main scene. Exposes Continue, New Game, Load Game, and Quit.
/// </summary>
public partial class BootMenu : Control
{
    [Export] public NodePath ContinueButtonPath { get; set; }

    [Export] public NodePath NewGameButtonPath { get; set; }

    [Export] public NodePath LoadGameButtonPath { get; set; }

    [Export] public NodePath QuitButtonPath { get; set; }

    [Export] public NodePath MenuHostPath { get; set; }

    [Export] public string SaveLoadMenuScenePath { get; set; } = "res://Scenes/UI/SaveLoadMenu.tscn";

    private Button _continueButton;

    private Button _newGameButton;

    private Button _loadGameButton;

    private Button _quitButton;

    private Control _menuHost;

    private GameManager _gameManager;

    /// <summary>
    /// Godot lifecycle: wires buttons and refreshes enabled state from disk.
    /// </summary>
    public override void _Ready()
    {
        _continueButton = GetNode<Button>(ContinueButtonPath);
        _newGameButton = GetNode<Button>(NewGameButtonPath);
        _loadGameButton = GetNode<Button>(LoadGameButtonPath);
        _quitButton = GetNode<Button>(QuitButtonPath);
        _menuHost = GetNode<Control>(MenuHostPath);

        _gameManager = GetNodeOrNull<GameManager>("/root/GameManager");
        if (_gameManager == null)
        {
            GD.PrintErr("BootMenu: GameManager autoload is missing.");
        }

        _continueButton.Pressed += OnContinuePressed;
        _newGameButton.Pressed += OnNewGamePressed;
        _loadGameButton.Pressed += OnLoadGamePressed;
        _quitButton.Pressed += OnQuitPressed;

        Input.MouseMode = Input.MouseModeEnum.Visible;

        string latestSlot = FindLatestSlot();
        if (latestSlot == null)
        {
            _continueButton.Disabled = true;
        }
        else
        {
            _continueButton.Disabled = false;
        }

        bool anySlotExists = false;
        foreach (string slotId in GameManager.GetAllKnownSlotIds())
        {
            if (SaveSystem.SlotExists(slotId))
            {
                anySlotExists = true;
                break;
            }
        }

        if (anySlotExists)
        {
            _loadGameButton.Disabled = false;
        }
        else
        {
            _loadGameButton.Disabled = true;
        }

        TryRequestMenuAudio();
    }

    /// <summary>
    /// Requests menu-loop audio when the autoload is present.
    /// </summary>
    private void TryRequestMenuAudio()
    {
        AudioManager manager = AudioManager.Instance;
        if (manager != null)
        {
            manager.RequestAudioState(AudioState.Menu);
        }
    }

    private void OnContinuePressed()
    {
        string latestSlot = FindLatestSlot();
        if (latestSlot == null)
        {
            GD.PrintErr("BootMenu.OnContinuePressed: No save slots found.");
            return;
        }

        if (_gameManager != null)
        {
            _gameManager.LoadGame(latestSlot);
        }
    }

    private void OnNewGamePressed()
    {
        if (_gameManager != null)
        {
            _gameManager.StartNewGame();
        }
    }

    private void OnLoadGamePressed()
    {
        PackedScene packed = GD.Load<PackedScene>(SaveLoadMenuScenePath);
        if (packed == null)
        {
            GD.PrintErr("BootMenu.OnLoadGamePressed: Could not load SaveLoadMenu scene.");
            return;
        }

        SaveLoadMenu menu = packed.Instantiate<SaveLoadMenu>();
        menu.Mode = SaveLoadMenu.MenuMode.Load;
        _menuHost.AddChild(menu);
    }

    private void OnQuitPressed()
    {
        if (_gameManager != null)
        {
            _gameManager.RequestQuit();
        }
        else
        {
            GetTree().Quit();
        }
    }

    private string FindLatestSlot()
    {
        string latestSlot = null;
        DateTime latestTime = DateTime.MinValue;

        foreach (string slotId in GameManager.GetAllKnownSlotIds())
        {
            SaveMetadata metadata = SaveSystem.LoadMetadata(slotId);
            if (metadata == null)
            {
                continue;
            }

            DateTime parsed = DateTime.MinValue;
            bool ok = DateTime.TryParse(metadata.SavedAtIso, out parsed);
            if (!ok)
            {
                continue;
            }

            if (parsed > latestTime)
            {
                latestTime = parsed;
                latestSlot = slotId;
            }
        }

        return latestSlot;
    }
}
