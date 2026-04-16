using Godot;

/// <summary>
/// Slot list UI for save and load. Manual slots support delete; auto slot is read-only for save.
/// </summary>
public partial class SaveLoadMenu : Control
{
    public enum MenuMode
    {
        Save,
        Load
    }

    [Export] public NodePath SlotListContainerPath { get; set; }

    [Export] public NodePath CloseButtonPath { get; set; }

    [Export] public NodePath TitleLabelPath { get; set; }

    [Signal]
    public delegate void ClosedEventHandler();

    public MenuMode Mode { get; set; } = MenuMode.Load;

    private Container _slotContainer;

    private Button _closeButton;

    private Label _titleLabel;

    private GameManager _gameManager;

    /// <summary>
    /// Godot lifecycle: builds the slot list for the current mode.
    /// </summary>
    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;

        _slotContainer = GetNode<Container>(SlotListContainerPath);
        _closeButton = GetNode<Button>(CloseButtonPath);
        _titleLabel = GetNode<Label>(TitleLabelPath);
        _gameManager = GetNodeOrNull<GameManager>("/root/GameManager");

        _closeButton.Pressed += OnClosePressed;

        if (Mode == MenuMode.Save)
        {
            _titleLabel.Text = "Save Game";
        }
        else
        {
            _titleLabel.Text = "Load Game";
        }

        RebuildSlotList();
    }

    /// <summary>
    /// Allows Escape to close this panel without toggling pause twice incorrectly.
    /// </summary>
    /// <param name="inputEvent">Input event.</param>
    public override void _UnhandledInput(InputEvent inputEvent)
    {
        if (inputEvent.IsActionPressed("toggle_pause"))
        {
            OnClosePressed();
            GetViewport().SetInputAsHandled();
        }
    }

    private void RebuildSlotList()
    {
        foreach (Node child in _slotContainer.GetChildren())
        {
            child.QueueFree();
        }

        foreach (string slotId in GameManager.GetAllKnownSlotIds())
        {
            AddSlotRow(slotId);
        }
    }

    private void AddSlotRow(string slotId)
    {
        HBoxContainer row = new HBoxContainer();
        row.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;

        Label slotLabel = new Label();
        SaveMetadata metadata = SaveSystem.LoadMetadata(slotId);
        if (metadata != null)
        {
            string site = metadata.CurrentSiteDisplayName;
            if (string.IsNullOrEmpty(site))
            {
                site = metadata.CurrentSiteId;
            }

            slotLabel.Text = slotId + "  —  " + site + "  —  " + metadata.SavedAtIso;
        }
        else
        {
            slotLabel.Text = slotId + "  —  (empty)";
        }

        slotLabel.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        row.AddChild(slotLabel);

        string capturedSlotId = slotId;

        Button actionButton = new Button();
        if (Mode == MenuMode.Save)
        {
            if (slotId == GameManager.AutoSaveSlotId)
            {
                actionButton.Text = "Auto slot";
                actionButton.Disabled = true;
            }
            else
            {
                actionButton.Text = "Save here";
            }
        }
        else
        {
            actionButton.Text = "Load";
            if (metadata == null)
            {
                actionButton.Disabled = true;
            }
        }

        actionButton.Pressed += () => OnSlotActionPressed(capturedSlotId);
        row.AddChild(actionButton);

        if (metadata != null && slotId != GameManager.AutoSaveSlotId)
        {
            Button deleteButton = new Button();
            deleteButton.Text = "Delete";
            deleteButton.Pressed += () =>
            {
                SaveSystem.DeleteSlot(capturedSlotId);
                RebuildSlotList();
            };
            row.AddChild(deleteButton);
        }

        _slotContainer.AddChild(row);
    }

    private void OnSlotActionPressed(string slotId)
    {
        if (_gameManager == null)
        {
            GD.PrintErr("SaveLoadMenu: GameManager autoload is missing.");
            return;
        }

        if (Mode == MenuMode.Save)
        {
            _gameManager.SaveGame(slotId, "Manual save");
            RebuildSlotList();
            return;
        }

        _gameManager.LoadGame(slotId);
        Close();
    }

    private void OnClosePressed()
    {
        Close();
    }

    private void Close()
    {
        EmitSignal(SignalName.Closed);
        QueueFree();
    }
}
