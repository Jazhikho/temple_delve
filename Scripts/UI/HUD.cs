using Godot;
using System.Collections.Generic;

/// <summary>
/// In-world HUD: stamina, interaction prompts, examine panel, inventory overlay, and event log.
/// </summary>
public partial class HUD : CanvasLayer
{
	// ── Exports ───────────────────────────────────────────

	[ExportGroup("Stamina Bar")]
	[Export] public float FadeInSpeed = 4.0f;
	[Export] public float FadeOutSpeed = 2.0f;

	[ExportGroup("Event Log")]
	[Export] public float EventDisplayDuration = 4.0f;

	// ── Stamina fields ────────────────────────────────────

	private Control _staminaContainer;
	private ProgressBar _staminaBar;
	private Label _debugLabel;
	private float _currentAlpha;
	private float _targetAlpha;

	// ── Interaction fields ────────────────────────────────

	private Label _interactionPrompt;
	private PanelContainer _examinePanel;
	private Label _examineName;
	private Label _examineDesc;
	private Label _examineAction;
	private Label _eventLog;
	private Label _inventoryLabel;

	// ── Inventory screen fields ───────────────────────────

	private PanelContainer _inventoryScreen;
	private InventoryUI _inventoryGrid;
	private Label _inventoryWeightLabel;
	private Label _inventoryItemInfo;

	// ── Cached player references ──────────────────────────

	private PlayerController _player;
	private InteractionManager _interaction;
	private ExaminingState _examiningState;
	private InventoryState _inventoryState;
	private PlayerInventory _inventory;

	// ── Event log state ───────────────────────────────────

	private readonly List<string> _events = new();
	private readonly List<float> _eventTimers = new();

	// ── Godot lifecycle ───────────────────────────────────

	public override void _Ready()
	{
		_staminaContainer = GetNode<Control>("StaminaContainer");
		_staminaBar = _staminaContainer.GetNode<ProgressBar>("StaminaBar");
		_debugLabel = GetNode<Label>("DebugLabel");
		_currentAlpha = 0f;
		_targetAlpha = 0f;

		_interactionPrompt = GetNode<Label>("InteractionPrompt");
		_examinePanel = GetNode<PanelContainer>("ExaminePanel");
		_examineName = _examinePanel.GetNode<Label>("VBox/ExamineName");
		_examineDesc = _examinePanel.GetNode<Label>("VBox/ExamineDesc");
		_examineAction = _examinePanel.GetNode<Label>("VBox/ExamineAction");
		_eventLog = GetNode<Label>("EventLog");
		_inventoryLabel = GetNode<Label>("InventoryLabel");

		_inventoryScreen = GetNode<PanelContainer>("InventoryScreen");
		_inventoryGrid = _inventoryScreen.GetNode<InventoryUI>(
			"MarginContainer/VBox/InventoryGrid");
		_inventoryWeightLabel = _inventoryScreen.GetNode<Label>(
			"MarginContainer/VBox/WeightLabel");
		_inventoryItemInfo = _inventoryScreen.GetNode<Label>(
			"MarginContainer/VBox/ItemInfoLabel");

		_interactionPrompt.Visible = false;
		_examinePanel.Visible = false;
		_inventoryScreen.Visible = false;
		_eventLog.Text = "";
		_inventoryLabel.Text = "Inventory (0)";

		ConnectPlayerSignals();
	}

	public override void _Process(double delta)
	{
		float dt = (float)delta;

		// Stamina bar fade
		if (!Mathf.IsEqualApprox(_currentAlpha, _targetAlpha))
		{
			float speed;
			if (_targetAlpha > _currentAlpha)
			{
				speed = FadeInSpeed;
			}
			else
			{
				speed = FadeOutSpeed;
			}

			_currentAlpha = Mathf.MoveToward(_currentAlpha, _targetAlpha, speed * dt);
			_staminaContainer.Modulate = new Color(1f, 1f, 1f, _currentAlpha);
		}

		// Expire old event log entries
		bool eventExpired = false;
		for (int i = _eventTimers.Count - 1; i >= 0; i--)
		{
			_eventTimers[i] -= dt;
			if (_eventTimers[i] <= 0f)
			{
				_eventTimers.RemoveAt(i);
				_events.RemoveAt(i);
				eventExpired = true;
			}
		}

		if (eventExpired)
		{
			RefreshEventLog();
		}
	}

	// ── Private: initialisation ───────────────────────────

	private void ConnectPlayerSignals()
	{
		Node playerNode = GetTree().GetFirstNodeInGroup("Player");
		if (playerNode == null)
		{
			GD.PushWarning("HUD: No node in group 'Player' found.");
			return;
		}

		_player = playerNode as PlayerController;
		if (_player == null)
		{
			GD.PushWarning("HUD: Node in group 'Player' is not a PlayerController.");
		}

		PlayerStamina stamina = playerNode.GetNode<PlayerStamina>("Stamina");
		if (stamina != null)
		{
			stamina.StaminaChanged += OnStaminaChanged;
		}

		_interaction = playerNode.GetNode<InteractionManager>("InteractionManager");
		if (_interaction != null)
		{
			_interaction.FocusChanged += OnFocusChanged;
		}

		_inventory = playerNode.GetNode<PlayerInventory>("Inventory");
		if (_inventory != null)
		{
			_inventory.ItemAdded += OnItemAdded;
			_inventory.Changed += OnInventoryChanged;
			_inventory.AddFailed += OnInventoryAddFailed;
			_inventoryGrid.Initialize(_inventory, _inventoryItemInfo);
		}

		_examiningState = playerNode.GetNode<ExaminingState>("States/Examining");
		if (_examiningState != null)
		{
			_examiningState.Started += OnExamineStarted;
			_examiningState.Stopped += OnExamineStopped;
		}

		_inventoryState = playerNode.GetNode<InventoryState>("States/Inventory");
		if (_inventoryState != null)
		{
			_inventoryState.Opened += OnInventoryOpened;
			_inventoryState.Closed += OnInventoryClosed;
		}

		_inventoryGrid.ItemDropRequested += OnItemDropRequested;
	}

	// ── Private: stamina ──────────────────────────────────

	private void OnStaminaChanged(float current, float currentMax, float baseMax)
	{
		if (baseMax > 0f)
		{
			_staminaBar.Value = current / baseMax * 100.0;
		}
		else
		{
			_staminaBar.Value = 0.0;
		}

		if (current < currentMax * 0.9f)
		{
			_targetAlpha = 1.0f;
		}
		else
		{
			_targetAlpha = 0.0f;
		}

		_debugLabel.Text =
			$"MaxStamina: {currentMax:F1} / {baseMax:F0}\n"
			+ $"Current:    {current:F1}";
	}

	// ── Private: interaction focus ────────────────────────

	private void OnFocusChanged()
	{
		if (_examinePanel.Visible || _inventoryScreen.Visible)
		{
			_interactionPrompt.Visible = false;
			return;
		}

		WorldObject focused = _interaction.Focused;
		if (focused == null)
		{
			_interactionPrompt.Visible = false;
			return;
		}

		_interactionPrompt.Visible = true;
		_interactionPrompt.Text = "[E] Examine " + focused.DisplayName;
	}

	// ── Private: examining ────────────────────────────────

	private void OnExamineStarted(
		string displayName, string description,
		string actionVerb, bool hasAction)
	{
		_interactionPrompt.Visible = false;
		_examinePanel.Visible = true;
		_examineName.Text = displayName;
		_examineDesc.Text = description;

		if (hasAction)
		{
			_examineAction.Text = "[E] " + actionVerb + "     [Esc] Close";
		}
		else
		{
			_examineAction.Text = "[Esc] Close";
		}

		PushEvent("Examining: " + displayName);
	}

	private void OnExamineStopped()
	{
		_examinePanel.Visible = false;
		PushEvent("Stopped examining");
		OnFocusChanged();
	}

	// ── Private: inventory items ──────────────────────────

	private void OnItemAdded(string itemId)
	{
		if (_inventory == null)
		{
			return;
		}
		int count = _inventory.Count(itemId);
		PushEvent("Picked up: " + itemId + " (x" + count + ")");
	}

	private void OnInventoryAddFailed(string itemId)
	{
		PushEvent("Inventory full! Cannot pick up " + itemId);
	}

	private void OnInventoryChanged()
	{
		if (_inventory == null)
		{
			return;
		}
		UpdateInventoryCountLabel();

		if (_inventoryScreen.Visible)
		{
			_inventoryGrid.Rebuild();
			UpdateInventoryWeight();
		}
	}

	private void UpdateInventoryCountLabel()
	{
		if (_inventory == null)
		{
			return;
		}
		IReadOnlyList<PlayerInventory.PlacedItem> items = _inventory.Items;
		int totalQuantity = 0;
		string lines = "";

		foreach (PlayerInventory.PlacedItem placed in items)
		{
			totalQuantity += placed.Quantity;
			lines += "\n  " + placed.Data.DisplayName + " x" + placed.Quantity;
		}

		_inventoryLabel.Text = "Inventory (" + totalQuantity + ")" + lines;
	}

	// ── Private: inventory screen ─────────────────────────

	private void OnInventoryOpened()
	{
		_inventoryGrid.ResetCursor();
		_inventoryGrid.Rebuild();
		UpdateInventoryWeight();
		_inventoryScreen.Visible = true;
	}

	private void OnInventoryClosed()
	{
		_inventoryScreen.Visible = false;
	}

	/// <summary>
	/// Spawns a world pickup after the grid removed the stack.
	/// </summary>
	private void OnItemDropRequested(ItemData itemData, int quantity)
	{
		if (_player == null || itemData == null)
		{
			return;
		}
		_player.DropItem(itemData, quantity);
		PushEvent("Dropped: " + itemData.DisplayName + " x" + quantity);
	}

	private void UpdateInventoryWeight()
	{
		if (_inventory == null)
		{
			return;
		}
		float total = _inventory.TotalWeight;
		float limit = _inventory.WeightLimit;

		float multiplier = 1.0f;
		if (limit > 0f)
		{
			multiplier = Mathf.Max(1.0f, total / limit);
		}

		string text = "Weight: " + total.ToString("F1")
			+ " / " + limit.ToString("F1") + " kg";
		if (multiplier > 1.0f)
		{
			text += "  (x" + multiplier.ToString("F2") + " drain)";
		}
		_inventoryWeightLabel.Text = text;

		if (total > limit)
		{
			_inventoryWeightLabel.AddThemeColorOverride(
				"font_color", new Color(1f, 0.3f, 0.3f));
		}
		else
		{
			_inventoryWeightLabel.RemoveThemeColorOverride("font_color");
		}
	}

	// ── Private: event log ────────────────────────────────

	private void PushEvent(string message)
	{
		_events.Add(message);
		_eventTimers.Add(EventDisplayDuration);
		RefreshEventLog();
	}

	private void RefreshEventLog()
	{
		_eventLog.Text = string.Join("\n", _events);
	}
}