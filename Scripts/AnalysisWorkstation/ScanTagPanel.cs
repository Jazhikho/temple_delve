using Godot;

/// <summary>
/// Displays and edits classification tags for a single scan.
/// Location is read-only (auto-assigned at capture time); Function and Period
/// are player-selectable from ScanTagCatalog.
/// </summary>
public partial class ScanTagPanel : PanelContainer
{
    [Signal] public delegate void FunctionTagChangedEventHandler(string scanId, string functionTag);
    [Signal] public delegate void PeriodTagChangedEventHandler(string scanId, string periodTag);

    private Label _locationValueLabel;
    private OptionButton _functionOption;
    private OptionButton _periodOption;

    private string _currentScanId = "";

    public override void _Ready()
    {
        _locationValueLabel = GetNode<Label>("VBox/LocationRow/LocationValueLabel");
        _functionOption = GetNode<OptionButton>("VBox/FunctionRow/FunctionOption");
        _periodOption = GetNode<OptionButton>("VBox/PeriodRow/PeriodOption");

        PopulateOptionButton(_functionOption, ScanTagCatalog.FunctionTags);
        PopulateOptionButton(_periodOption, ScanTagCatalog.PeriodTags);

        _functionOption.ItemSelected += OnFunctionOptionSelected;
        _periodOption.ItemSelected += OnPeriodOptionSelected;

        ClearScan();
    }

    /// <summary>
    /// Binds the panel to a scan entry and populates the controls from its current tags.
    /// </summary>
    public void ShowScan(PlayerScanLibrary.ScanEntry scanEntry)
    {
        if (scanEntry == null)
        {
            ClearScan();
            return;
        }

        _currentScanId = scanEntry.Id;

        if (string.IsNullOrEmpty(scanEntry.LocationTag))
        {
            _locationValueLabel.Text = "—";
        }
        else
        {
            _locationValueLabel.Text = scanEntry.LocationTag;
        }

        SelectOptionByValue(_functionOption, scanEntry.FunctionTag);
        SelectOptionByValue(_periodOption, scanEntry.PeriodTag);

        SetControlsEnabled(true);
    }

    /// <summary>
    /// Unbinds and disables the panel (used when no scan is selected).
    /// </summary>
    public void ClearScan()
    {
        _currentScanId = "";
        _locationValueLabel.Text = "—";
        _functionOption.Selected = 0;
        _periodOption.Selected = 0;
        SetControlsEnabled(false);
    }

    private void PopulateOptionButton(OptionButton optionButton, string[] catalogValues)
    {
        optionButton.Clear();
        optionButton.AddItem(ScanTagCatalog.UnsetLabel);
        foreach (string value in catalogValues)
        {
            optionButton.AddItem(value);
        }
    }

    private void SelectOptionByValue(OptionButton optionButton, string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            optionButton.Selected = 0;
            return;
        }

        for (int index = 0; index < optionButton.ItemCount; index++)
        {
            if (optionButton.GetItemText(index) == value)
            {
                optionButton.Selected = index;
                return;
            }
        }

        optionButton.Selected = 0;
    }

    private void SetControlsEnabled(bool enabled)
    {
        _functionOption.Disabled = !enabled;
        _periodOption.Disabled = !enabled;
    }

    private void OnFunctionOptionSelected(long index)
    {
        if (string.IsNullOrEmpty(_currentScanId))
        {
            return;
        }
        string tagValue = ResolveTagValue(_functionOption, (int)index);
        EmitSignal(SignalName.FunctionTagChanged, _currentScanId, tagValue);
    }

    private void OnPeriodOptionSelected(long index)
    {
        if (string.IsNullOrEmpty(_currentScanId))
        {
            return;
        }
        string tagValue = ResolveTagValue(_periodOption, (int)index);
        EmitSignal(SignalName.PeriodTagChanged, _currentScanId, tagValue);
    }

    /// <summary>
    /// Returns the catalog string for a dropdown index, or empty string for the Unset slot.
    /// </summary>
    private string ResolveTagValue(OptionButton optionButton, int selectedIndex)
    {
        if (selectedIndex <= 0)
        {
            return "";
        }
        return optionButton.GetItemText(selectedIndex);
    }
}