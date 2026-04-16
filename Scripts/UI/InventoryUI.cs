using Godot;
using System.Collections.Generic;

/// <summary>
/// Draws the inventory grid, item panels, and a keyboard cursor.
/// Handles cursor movement and drop input while visible.
/// </summary>
public partial class InventoryUI : Control
{
    [Export] public int CellSize = 48;

    /// <summary>
    /// Emitted when the player requests dropping the stack under the cursor.
    /// </summary>
    [Signal]
    public delegate void ItemDropRequestedEventHandler(ItemData itemData, int quantity);

    private PlayerInventory _inventory;
    private Label _itemInfoLabel;
    private int _fontSize = 11;
    private readonly List<Control> _itemPanels = new();

    private int _cursorX;
    private int _cursorY;

    // ── Public API ────────────────────────────────────────

    /// <summary>
    /// Binds inventory data and the label used for cursor cell details.
    /// </summary>
    /// <param name="inventory">Player inventory to render.</param>
    /// <param name="itemInfoLabel">Label updated when the cursor moves.</param>
    public void Initialize(PlayerInventory inventory, Label itemInfoLabel)
    {
        _inventory = inventory;
        _itemInfoLabel = itemInfoLabel;
        CustomMinimumSize = new Vector2(
            inventory.GridColumns * CellSize,
            inventory.GridRows * CellSize);
    }

    /// <summary>
    /// Resets the keyboard cursor to the top-left cell.
    /// </summary>
    public void ResetCursor()
    {
        _cursorX = 0;
        _cursorY = 0;
    }

    /// <summary>
    /// Clears and recreates all item panels, then redraws grid lines.
    /// </summary>
    public void Rebuild()
    {
        ClearItemPanels();

        if (_inventory == null)
        {
            return;
        }

        foreach (PlayerInventory.PlacedItem placed in _inventory.Items)
        {
            CreateItemPanel(placed);
        }

        _cursorX = Mathf.Clamp(_cursorX, 0, _inventory.GridColumns - 1);
        _cursorY = Mathf.Clamp(_cursorY, 0, _inventory.GridRows - 1);

        UpdateItemInfo();
        QueueRedraw();
    }

    // ── Godot lifecycle ───────────────────────────────────

    public override void _Process(double delta)
    {
        if (!IsVisibleInTree() || _inventory == null)
        {
            return;
        }

        bool moved = false;

        if (Input.IsActionJustPressed("move_left"))
        {
            _cursorX = Mathf.Max(_cursorX - 1, 0);
            moved = true;
        }
        if (Input.IsActionJustPressed("move_right"))
        {
            _cursorX = Mathf.Min(_cursorX + 1, _inventory.GridColumns - 1);
            moved = true;
        }
        if (Input.IsActionJustPressed("move_forward"))
        {
            _cursorY = Mathf.Max(_cursorY - 1, 0);
            moved = true;
        }
        if (Input.IsActionJustPressed("move_back"))
        {
            _cursorY = Mathf.Min(_cursorY + 1, _inventory.GridRows - 1);
            moved = true;
        }

        if (moved)
        {
            UpdateItemInfo();
            QueueRedraw();
        }

        if (Input.IsActionJustPressed("drop"))
        {
            TryDrop();
        }
    }

    public override void _Draw()
    {
        if (_inventory == null)
        {
            return;
        }

        int columns = _inventory.GridColumns;
        int rows = _inventory.GridRows;
        float gridWidth = columns * CellSize;
        float gridHeight = rows * CellSize;

        DrawRect(
            new Rect2(Vector2.Zero, new Vector2(gridWidth, gridHeight)),
            new Color(0.1f, 0.1f, 0.13f, 1f));

        Color lineColor = new Color(0.28f, 0.28f, 0.32f, 1f);
        for (int x = 0; x <= columns; x++)
        {
            float xPos = x * CellSize;
            DrawLine(new Vector2(xPos, 0f), new Vector2(xPos, gridHeight), lineColor);
        }
        for (int y = 0; y <= rows; y++)
        {
            float yPos = y * CellSize;
            DrawLine(new Vector2(0f, yPos), new Vector2(gridWidth, yPos), lineColor);
        }

        Rect2 cursorRect = new Rect2(
            _cursorX * CellSize + 1,
            _cursorY * CellSize + 1,
            CellSize - 2,
            CellSize - 2);
        DrawRect(cursorRect, new Color(1f, 1f, 1f, 0.35f), false, 2.0f);
    }

    // ── Private: item panels ──────────────────────────────

    private void CreateItemPanel(PlayerInventory.PlacedItem placed)
    {
        Panel panel = new Panel();
        panel.Position = new Vector2(
            placed.GridX * CellSize + 1,
            placed.GridY * CellSize + 1);
        panel.Size = new Vector2(
            placed.Data.GridWidth * CellSize - 2,
            placed.Data.GridHeight * CellSize - 2);
        panel.ClipContents = true;

        StyleBoxFlat style = new StyleBoxFlat();
        style.BgColor = DeriveColor(placed.Data.Id);
        style.CornerRadiusTopLeft = 3;
        style.CornerRadiusTopRight = 3;
        style.CornerRadiusBottomLeft = 3;
        style.CornerRadiusBottomRight = 3;
        panel.AddThemeStyleboxOverride("panel", style);

        Label nameLabel = new Label();
        string displayText = placed.Data.DisplayName;
        if (placed.Quantity > 1)
        {
            displayText += "\nx" + placed.Quantity;
        }
        nameLabel.Text = displayText;
        nameLabel.HorizontalAlignment = HorizontalAlignment.Center;
        nameLabel.VerticalAlignment = VerticalAlignment.Center;
        nameLabel.AddThemeFontSizeOverride("font_size", _fontSize);
        nameLabel.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        nameLabel.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        panel.AddChild(nameLabel);

        AddChild(panel);
        _itemPanels.Add(panel);
    }

    private void ClearItemPanels()
    {
        foreach (Control panel in _itemPanels)
        {
            panel.Visible = false;
            panel.QueueFree();
        }
        _itemPanels.Clear();
    }

    // ── Private: cursor actions ───────────────────────────

    private void TryDrop()
    {
        if (_inventory == null)
        {
            return;
        }

        PlayerInventory.PlacedItem dropped = _inventory.DropAt(_cursorX, _cursorY);
        if (dropped == null)
        {
            return;
        }

        EmitSignal(SignalName.ItemDropRequested, dropped.Data, dropped.Quantity);
    }

    private void UpdateItemInfo()
    {
        if (_itemInfoLabel == null || _inventory == null)
        {
            return;
        }

        PlayerInventory.PlacedItem placed = _inventory.GetCell(_cursorX, _cursorY);
        if (placed == null)
        {
            _itemInfoLabel.Text = "";
            return;
        }

        string info = placed.Data.DisplayName;
        if (placed.Quantity > 1)
        {
            info += " x" + placed.Quantity;
        }
        info += "  (" + (placed.Data.Weight * placed.Quantity).ToString("F1") + " kg)";
        info += "    [Q] Drop";
        _itemInfoLabel.Text = info;
    }

    // ── Private: helpers ──────────────────────────────────

    private static Color DeriveColor(string itemId)
    {
        uint hash = (uint)itemId.GetHashCode();
        float hue = (hash % 360) / 360f;
        return Color.FromHsv(hue, 0.45f, 0.7f);
    }
}
