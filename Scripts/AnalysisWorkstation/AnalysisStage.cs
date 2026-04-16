using Godot;

/// <summary>
/// A single analysis column: 3D orbit viewer, details readout, and scan tag editor.
/// The workstation hosts one (solo view) or two (comparison) of these.
/// Clicking anywhere inside the stage emits StageClicked so the workstation can
/// route source-list selections into it.
/// </summary>
public partial class AnalysisStage : PanelContainer
{
    [Signal] public delegate void StageClickedEventHandler();
    [Signal] public delegate void ContentChangedEventHandler();
    [Signal] public delegate void FunctionTagChangedEventHandler(string scanId, string functionTag);
    [Signal] public delegate void PeriodTagChangedEventHandler(string scanId, string periodTag);

    private Label _stageLabel;
    private Label _activeIndicatorLabel;
    private Button _resetViewButton;
    private Button _clearButton;
    private ObjectViewer3D _objectViewer;
    private Label _detailsNameLabel;
    private Label _detailsDescriptionLabel;
    private ScanTagPanel _scanTagPanel;

    private SourceListPanel.SourceType _loadedSourceType = SourceListPanel.SourceType.InventoryItem;
    private string _loadedId = "";
    private string _loadedName = "";

    public bool IsEmpty => string.IsNullOrEmpty(_loadedId);
    public SourceListPanel.SourceType LoadedSourceType => _loadedSourceType;
    public string LoadedId => _loadedId;
    public string LoadedName => _loadedName;

    public override void _Ready()
    {
        _stageLabel = GetNode<Label>("VBox/Header/StageLabel");
        _activeIndicatorLabel = GetNode<Label>("VBox/Header/ActiveIndicatorLabel");
        _resetViewButton = GetNode<Button>("VBox/Header/ResetViewButton");
        _clearButton = GetNode<Button>("VBox/Header/ClearButton");
        _objectViewer = GetNode<ObjectViewer3D>("VBox/ObjectViewer3D");
        _detailsNameLabel = GetNode<Label>("VBox/DetailsNameLabel");
        _detailsDescriptionLabel = GetNode<Label>("VBox/DetailsDescriptionLabel");
        _scanTagPanel = GetNode<ScanTagPanel>("VBox/ScanTagPanel");

        _resetViewButton.Pressed += OnResetViewPressed;
        _clearButton.Pressed += OnClearPressed;

        _scanTagPanel.FunctionTagChanged += OnScanFunctionTagChanged;
        _scanTagPanel.PeriodTagChanged += OnScanPeriodTagChanged;

        // Route mouse presses from the main interactive children so clicking
        // anywhere in the stage can activate it, without interfering with
        // their own input handling (orbit, dropdowns, etc.).
        GuiInput += OnAnyGuiInput;
        _objectViewer.GuiInput += OnAnyGuiInput;
        _scanTagPanel.GuiInput += OnAnyGuiInput;

        SetActiveHighlight(false);
        ClearInternal();
    }

    /// <summary>Sets the short identifier shown in this stage's header (e.g. "A").</summary>
    public void SetStageLabel(string labelText)
    {
        _stageLabel.Text = labelText;
    }

    /// <summary>Shows or hides the "active" indicator in the header.</summary>
    public void SetActiveHighlight(bool isActive)
    {
        _activeIndicatorLabel.Visible = isActive;
    }

    /// <summary>Loads a scan into this stage: renders its mesh, fills details, enables tag editing.</summary>
    public void ShowScan(PlayerScanLibrary.ScanEntry scanEntry)
    {
        if (scanEntry == null)
        {
            GD.PrintErr("AnalysisStage.ShowScan: scanEntry was null.");
            return;
        }

        _loadedSourceType = SourceListPanel.SourceType.Scan;
        _loadedId = scanEntry.Id;
        _loadedName = scanEntry.Name;

        _objectViewer.LoadMesh(scanEntry.PreviewMesh);
        _detailsNameLabel.Text = scanEntry.Name;
        _detailsDescriptionLabel.Text = scanEntry.Description;
        _scanTagPanel.ShowScan(scanEntry);
        _clearButton.Disabled = false;

        EmitSignal(SignalName.ContentChanged);
    }

    /// <summary>Loads an inventory item into this stage. No 3D model yet; viewer is cleared.</summary>
    public void ShowInventoryItem(PlayerInventory.PlacedItem itemEntry)
    {
        _loadedSourceType = SourceListPanel.SourceType.InventoryItem;
        _loadedId = itemEntry.Data.Id;
        _loadedName = itemEntry.Data.DisplayName;

        _objectViewer.ClearModel();
        _detailsNameLabel.Text = itemEntry.Data.DisplayName;
        _detailsDescriptionLabel.Text = itemEntry.Data.Description;
        _scanTagPanel.ClearScan();
        _clearButton.Disabled = false;

        EmitSignal(SignalName.ContentChanged);
    }

    /// <summary>Empties this stage and emits ContentChanged.</summary>
    public void Clear()
    {
        ClearInternal();
        EmitSignal(SignalName.ContentChanged);
    }

    private void ClearInternal()
    {
        _loadedId = "";
        _loadedName = "";

        _objectViewer.ClearModel();
        _detailsNameLabel.Text = "Nothing loaded";
        _detailsDescriptionLabel.Text = "Click this panel, then pick a source from the list.";
        _scanTagPanel.ClearScan();
        _clearButton.Disabled = true;
    }

    private void OnAnyGuiInput(InputEvent inputEvent)
    {
        if (inputEvent is InputEventMouseButton mouseButton)
        {
            if (mouseButton.ButtonIndex == MouseButton.Left && mouseButton.Pressed)
            {
                EmitSignal(SignalName.StageClicked);
            }
        }
    }

    private void OnResetViewPressed()
    {
        _objectViewer.ResetView();
        EmitSignal(SignalName.StageClicked);
    }

    private void OnClearPressed()
    {
        Clear();
        EmitSignal(SignalName.StageClicked);
    }

    private void OnScanFunctionTagChanged(string scanId, string functionTag)
    {
        EmitSignal(SignalName.FunctionTagChanged, scanId, functionTag);
    }

    private void OnScanPeriodTagChanged(string scanId, string periodTag)
    {
        EmitSignal(SignalName.PeriodTagChanged, scanId, periodTag);
    }
}