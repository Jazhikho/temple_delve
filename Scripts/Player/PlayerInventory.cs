using Godot;
using System.Collections.Generic;

public partial class PlayerInventory : Node
{
    [Export] public int GridColumns = 8;
    [Export] public int GridRows = 5;
    [Export] public float WeightLimit = 15.0f;

    [Signal] public delegate void ItemAddedEventHandler(string itemId);
    [Signal] public delegate void ItemRemovedEventHandler(string itemId);
    [Signal] public delegate void ChangedEventHandler();
    [Signal] public delegate void WeightChangedEventHandler(float totalWeight, float limit);
    [Signal] public delegate void AddFailedEventHandler(string itemId);

    /// <summary>
    /// One contiguous placement of an item on the grid.
    /// </summary>
    public class PlacedItem
    {
        public ItemData Data;
        public int GridX;
        public int GridY;
        public int Quantity;
    }

    private readonly List<PlacedItem> _items = new();
    private PlacedItem[,] _grid;

    public IReadOnlyList<PlacedItem> Items => _items;
    public float TotalWeight { get; private set; }
    public bool IsOverweight => TotalWeight > WeightLimit;
    public float ExcessWeight => Mathf.Max(0f, TotalWeight - WeightLimit);

    public override void _Ready()
    {
        _grid = new PlacedItem[GridColumns, GridRows];
    }

    // ── Public API ────────────────────────────────────────

    /// <summary>
    /// Returns the placed item occupying the given cell, or null.
    /// </summary>
    public PlacedItem GetCell(int x, int y)
    {
        if (x < 0 || x >= GridColumns || y < 0 || y >= GridRows)
        {
            return null;
        }
        return _grid[x, y];
    }

    /// <summary>
    /// All-or-nothing add. Stacks first, then finds open grid space.
    /// Returns false and emits AddFailed if the full quantity cannot fit.
    /// </summary>
    public bool TryAdd(ItemData data, int quantity = 1)
    {
        if (data == null)
        {
            GD.PushError("PlayerInventory.TryAdd: ItemData is null.");
            return false;
        }

        int remaining = quantity;

        // Phase 1 — plan stacking into existing slots
        List<PlacedItem> stackTargets = new();
        List<int> stackAmounts = new();

        if (data.Stackable)
        {
            foreach (PlacedItem existing in _items)
            {
                if (remaining <= 0)
                {
                    break;
                }
                if (existing.Data.Id != data.Id)
                {
                    continue;
                }
                if (existing.Quantity >= data.MaxStack)
                {
                    continue;
                }

                int space = data.MaxStack - existing.Quantity;
                int toAdd = Mathf.Min(remaining, space);
                stackTargets.Add(existing);
                stackAmounts.Add(toAdd);
                remaining -= toAdd;
            }
        }

        // Phase 2 — plan new grid placements for the remainder
        List<Vector2I> newPositions = new();
        List<int> newQuantities = new();

        if (remaining > 0)
        {
            bool[,] snapshot = CreateOccupancySnapshot();

            while (remaining > 0)
            {
                if (!FindFitInSnapshot(snapshot, data.GridWidth, data.GridHeight,
                        out int fitX, out int fitY))
                {
                    EmitSignal(SignalName.AddFailed, data.Id);
                    return false;
                }

                int placeQty;
                if (data.Stackable)
                {
                    placeQty = Mathf.Min(remaining, data.MaxStack);
                }
                else
                {
                    placeQty = 1;
                }

                newPositions.Add(new Vector2I(fitX, fitY));
                newQuantities.Add(placeQty);
                MarkInSnapshot(snapshot, fitX, fitY, data.GridWidth, data.GridHeight);
                remaining -= placeQty;
            }
        }

        // Phase 3 — commit
        for (int i = 0; i < stackTargets.Count; i++)
        {
            stackTargets[i].Quantity += stackAmounts[i];
        }

        for (int i = 0; i < newPositions.Count; i++)
        {
            PlacedItem placed = new PlacedItem
            {
                Data = data,
                GridX = newPositions[i].X,
                GridY = newPositions[i].Y,
                Quantity = newQuantities[i]
            };
            _items.Add(placed);
            OccupyCells(placed);
        }

        RecalculateWeight();
        EmitSignal(SignalName.ItemAdded, data.Id);
        EmitSignal(SignalName.Changed);
        EmitSignal(SignalName.WeightChanged, TotalWeight, WeightLimit);
        return true;
    }

    /// <summary>
    /// Removes the specified quantity. Returns false if insufficient stock.
    /// </summary>
    public bool Remove(string id, int quantity = 1)
    {
        if (Count(id) < quantity)
        {
            return false;
        }

        int remaining = quantity;
        for (int i = _items.Count - 1; i >= 0 && remaining > 0; i--)
        {
            PlacedItem item = _items[i];
            if (item.Data.Id != id)
            {
                continue;
            }

            if (item.Quantity <= remaining)
            {
                remaining -= item.Quantity;
                FreeCells(item);
                _items.RemoveAt(i);
            }
            else
            {
                item.Quantity -= remaining;
                remaining = 0;
            }
        }

        RecalculateWeight();
        EmitSignal(SignalName.ItemRemoved, id);
        EmitSignal(SignalName.Changed);
        EmitSignal(SignalName.WeightChanged, TotalWeight, WeightLimit);
        return true;
    }

    public bool Has(string id, int quantity = 1)
    {
        return Count(id) >= quantity;
    }

    public int Count(string id)
    {
        int total = 0;
        foreach (PlacedItem item in _items)
        {
            if (item.Data.Id == id)
            {
                total += item.Quantity;
            }
        }
        return total;
    }

    /// <summary>
    /// Removes the entire placed stack occupying the given grid cell.
    /// </summary>
    /// <param name="gridX">Column index (top-left origin of item if multi-cell).</param>
    /// <param name="gridY">Row index.</param>
    /// <returns>The removed placement, or null when the cell is empty.</returns>
    public PlacedItem DropAt(int gridX, int gridY)
    {
        PlacedItem placed = GetCell(gridX, gridY);
        if (placed == null)
        {
            return null;
        }

        FreeCells(placed);
        _items.Remove(placed);
        RecalculateWeight();
        EmitSignal(SignalName.ItemRemoved, placed.Data.Id);
        EmitSignal(SignalName.Changed);
        EmitSignal(SignalName.WeightChanged, TotalWeight, WeightLimit);
        return placed;
    }

    // ── Private: cell bookkeeping ─────────────────────────

    private void OccupyCells(PlacedItem placed)
    {
        for (int dx = 0; dx < placed.Data.GridWidth; dx++)
        {
            for (int dy = 0; dy < placed.Data.GridHeight; dy++)
            {
                _grid[placed.GridX + dx, placed.GridY + dy] = placed;
            }
        }
    }

    private void FreeCells(PlacedItem placed)
    {
        for (int dx = 0; dx < placed.Data.GridWidth; dx++)
        {
            for (int dy = 0; dy < placed.Data.GridHeight; dy++)
            {
                int cx = placed.GridX + dx;
                int cy = placed.GridY + dy;
                if (_grid[cx, cy] == placed)
                {
                    _grid[cx, cy] = null;
                }
            }
        }
    }

    private void RecalculateWeight()
    {
        float weight = 0f;
        foreach (PlacedItem item in _items)
        {
            weight += item.Data.Weight * item.Quantity;
        }
        TotalWeight = weight;
    }

    // ── Private: fit planning ─────────────────────────────

    private bool[,] CreateOccupancySnapshot()
    {
        bool[,] snapshot = new bool[GridColumns, GridRows];
        for (int x = 0; x < GridColumns; x++)
        {
            for (int y = 0; y < GridRows; y++)
            {
                snapshot[x, y] = _grid[x, y] != null;
            }
        }
        return snapshot;
    }

    private bool FindFitInSnapshot(bool[,] snapshot, int width, int height,
        out int fitX, out int fitY)
    {
        fitX = 0;
        fitY = 0;
        for (int y = 0; y <= GridRows - height; y++)
        {
            for (int x = 0; x <= GridColumns - width; x++)
            {
                if (RegionFreeInSnapshot(snapshot, x, y, width, height))
                {
                    fitX = x;
                    fitY = y;
                    return true;
                }
            }
        }
        return false;
    }

    private bool RegionFreeInSnapshot(bool[,] snapshot,
        int originX, int originY, int width, int height)
    {
        for (int dx = 0; dx < width; dx++)
        {
            for (int dy = 0; dy < height; dy++)
            {
                if (snapshot[originX + dx, originY + dy])
                {
                    return false;
                }
            }
        }
        return true;
    }

    private void MarkInSnapshot(bool[,] snapshot,
        int originX, int originY, int width, int height)
    {
        for (int dx = 0; dx < width; dx++)
        {
            for (int dy = 0; dy < height; dy++)
            {
                snapshot[originX + dx, originY + dy] = true;
            }
        }
    }
}