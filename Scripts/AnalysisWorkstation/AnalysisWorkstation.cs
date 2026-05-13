using Godot;
using System.Collections.Generic;

/// <summary>
/// Main controller for the analysis workstation.
/// Layout: source browser (left) · one or two AnalysisStage columns (right).
/// Toggling Compare Mode reveals Stage B; clicking a stage makes it the active
/// load target for source-list selections.
/// </summary>
public partial class AnalysisWorkstation : Control
{
	private SourceListPanel _sourceListPanel;
	private AnalysisStage _stageA;
	private AnalysisStage _stageB;
	private Button _compareModeButton;
	private Button _runComparisonButton;
	private Label _resultLabel;

	private PlayerInventory _inventory;
	private PlayerScanLibrary _scanLibrary;

	private AnalysisStage _activeStage;

	public override void _Ready()
	{
		_sourceListPanel = GetNode<SourceListPanel>("Layout/Body/SourceListPanel");
		_stageA = GetNode<AnalysisStage>("Layout/Body/Stages/StageA");
		_stageB = GetNode<AnalysisStage>("Layout/Body/Stages/StageB");
		_compareModeButton = GetNode<Button>("Layout/Toolbar/CompareModeButton");
		_runComparisonButton = GetNode<Button>("Layout/Toolbar/RunComparisonButton");
		_resultLabel = GetNode<Label>("Layout/ResultLabel");

		_stageA.SetStageLabel("A");
		_stageB.SetStageLabel("B");
		_stageB.Visible = false;

		_sourceListPanel.EntrySelected += OnSourceEntrySelected;

		_stageA.StageClicked += () => SetActiveStage(_stageA);
		_stageB.StageClicked += () => SetActiveStage(_stageB);
		_stageA.ContentChanged += OnStageContentChanged;
		_stageB.ContentChanged += OnStageContentChanged;
		_stageA.FunctionTagChanged += OnFunctionTagChanged;
		_stageB.FunctionTagChanged += OnFunctionTagChanged;
		_stageA.PeriodTagChanged += OnPeriodTagChanged;
		_stageB.PeriodTagChanged += OnPeriodTagChanged;

		_compareModeButton.Toggled += OnCompareModeToggled;
		_runComparisonButton.Pressed += OnRunComparisonPressed;

		SetActiveStage(_stageA);
		RefreshActiveHighlights();
		UpdateRunComparisonButton();
	}

	/// <summary>Provides the workstation with the player's data sources.</summary>
	public void Initialize(PlayerInventory inventory, PlayerScanLibrary scanLibrary)
	{
		_inventory = inventory;
		_scanLibrary = scanLibrary;
		_sourceListPanel.Initialize(inventory, scanLibrary);
	}

	private void OnSourceEntrySelected(int sourceType, string id)
	{
		if (_activeStage == null)
		{
			GD.PrintErr("AnalysisWorkstation: No active stage to receive selection.");
			return;
		}

		SourceListPanel.SourceType type = (SourceListPanel.SourceType)sourceType;

		if (type == SourceListPanel.SourceType.Scan)
		{
			LoadScanIntoStage(_activeStage, id);
		}
		else
		{
			LoadInventoryItemIntoStage(_activeStage, id);
		}
	}

	private void LoadScanIntoStage(AnalysisStage stage, string scanId)
	{
		if (_scanLibrary == null)
		{
			GD.PrintErr("AnalysisWorkstation: PlayerScanLibrary not initialized.");
			return;
		}

		PlayerScanLibrary.ScanEntry scanEntry = _scanLibrary.Get(scanId);
		if (scanEntry == null)
		{
			GD.PrintErr($"AnalysisWorkstation: Scan '{scanId}' not found.");
			return;
		}
		stage.ShowScan(scanEntry);
	}

	private void LoadInventoryItemIntoStage(AnalysisStage stage, string itemId)
	{
		if (_inventory == null)
		{
			GD.PrintErr("AnalysisWorkstation: PlayerInventory not initialized.");
			return;
		}

		PlayerInventory.PlacedItem item = null;
		foreach (PlayerInventory.PlacedItem candidate in _inventory.Items)
		{
			if (candidate.Data != null && candidate.Data.Id == itemId)
			{
				item = candidate;
				break;
			}
		}

		if (item == null)
		{
			GD.PrintErr($"AnalysisWorkstation: Inventory item '{itemId}' not found.");
			return;
		}

		stage.ShowInventoryItem(item);
	}

	private void OnCompareModeToggled(bool compareModeOn)
	{
		_stageB.Visible = compareModeOn;

		if (compareModeOn)
		{
			// Make the fresh slot the target so the next pick lands in B.
			SetActiveStage(_stageB);
		}
		else
		{
			_stageB.Clear();
			SetActiveStage(_stageA);
			_resultLabel.Text = "";
		}

		RefreshActiveHighlights();
		UpdateRunComparisonButton();
	}

	private void OnStageContentChanged()
	{
		UpdateRunComparisonButton();
	}

	private void OnRunComparisonPressed()
	{
		if (_stageA.IsEmpty || _stageB.IsEmpty)
		{
			_resultLabel.Text = "Load something into both A and B to compare.";
			return;
		}

		_resultLabel.Text = BuildComparisonSummary();
	}

	private void OnFunctionTagChanged(string scanId, string functionTag)
	{
		if (_scanLibrary == null)
		{
			return;
		}
		_scanLibrary.SetFunctionTag(scanId, functionTag);
	}

	private void OnPeriodTagChanged(string scanId, string periodTag)
	{
		if (_scanLibrary == null)
		{
			return;
		}
		_scanLibrary.SetPeriodTag(scanId, periodTag);
	}

	private void SetActiveStage(AnalysisStage stage)
	{
		_activeStage = stage;
		RefreshActiveHighlights();
	}

	private void RefreshActiveHighlights()
	{
		// Only show the active marker when there is a choice to make.
		bool compareModeOn = _stageB.Visible;

		if (compareModeOn)
		{
			_stageA.SetActiveHighlight(_activeStage == _stageA);
			_stageB.SetActiveHighlight(_activeStage == _stageB);
		}
		else
		{
			_stageA.SetActiveHighlight(false);
			_stageB.SetActiveHighlight(false);
		}
	}

	private void UpdateRunComparisonButton()
	{
		bool compareModeOn = _stageB.Visible;
		bool bothLoaded = !_stageA.IsEmpty && !_stageB.IsEmpty;
		_runComparisonButton.Disabled = !(compareModeOn && bothLoaded);
	}

	/// <summary>
	/// Skeleton comparison readout. Lists both subjects and, when both are scans,
	/// reports which classification tags match.
	/// </summary>
	private string BuildComparisonSummary()
	{
		string lineA = DescribeStage("A", _stageA);
		string lineB = DescribeStage("B", _stageB);

		List<string> lines = new List<string>();
		lines.Add(lineA);
		lines.Add(lineB);

		bool stageAIsScan = _stageA.LoadedSourceType == SourceListPanel.SourceType.Scan;
		bool stageBIsScan = _stageB.LoadedSourceType == SourceListPanel.SourceType.Scan;

		if (stageAIsScan && stageBIsScan)
		{
			PlayerScanLibrary.ScanEntry scanA = _scanLibrary.Get(_stageA.LoadedId);
			PlayerScanLibrary.ScanEntry scanB = _scanLibrary.Get(_stageB.LoadedId);

			if (scanA != null && scanB != null)
			{
				lines.Add(BuildTagMatchLine(scanA, scanB));
			}
		}
		else
		{
			lines.Add("Tag comparison requires two scans.");
		}

		return string.Join("\n", lines);
	}

	private string DescribeStage(string label, AnalysisStage stage)
	{
		string typeText;
		if (stage.LoadedSourceType == SourceListPanel.SourceType.Scan)
		{
			typeText = "Scan";
		}
		else
		{
			typeText = "Item";
		}
		return label + ": " + stage.LoadedName + "  [" + typeText + "]";
	}

	private string BuildTagMatchLine(PlayerScanLibrary.ScanEntry scanA, PlayerScanLibrary.ScanEntry scanB)
	{
		List<string> matches = new List<string>();

		if (!string.IsNullOrEmpty(scanA.LocationTag) && scanA.LocationTag == scanB.LocationTag)
		{
			matches.Add("Location");
		}
		if (!string.IsNullOrEmpty(scanA.FunctionTag) && scanA.FunctionTag == scanB.FunctionTag)
		{
			matches.Add("Function");
		}
		if (!string.IsNullOrEmpty(scanA.PeriodTag) && scanA.PeriodTag == scanB.PeriodTag)
		{
			matches.Add("Period");
		}

		if (matches.Count == 0)
		{
			return "Matching tags: none.";
		}
		return "Matching tags: " + string.Join(", ", matches) + ".";
	}
}
