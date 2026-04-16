using Godot;
using System.Collections.Generic;

/// <summary>
/// Embedded browser with Inventory and Scans tabs.
/// Single-click on an entry emits EntrySelected.
/// Rebuilds automatically when either backing collection emits Changed.
/// </summary>
public partial class SourceListPanel : PanelContainer
{
    public enum SourceType
    {
        InventoryItem,
        Scan
    }

    [Signal] public delegate void EntrySelectedEventHandler(int sourceType, string id);

    private ItemList _inventoryList;
    private ItemList _scanList;

    private PlayerInventory _inventory;
    private PlayerScanLibrary _scanLibrary;

    private readonly List<string> _inventoryIdsByIndex = new();
    private readonly List<string> _scanIdsByIndex = new();

    public override void _Ready()
    {
        _inventoryList = GetNode<ItemList>("VBox/TabContainer/Inventory");
        _scanList = GetNode<ItemList>("VBox/TabContainer/Scans");

        _inventoryList.ItemSelected += OnInventoryItemSelected;
        _scanList.ItemSelected += OnScanItemSelected;
    }

    /// <summary>
    /// Provides backing collections and subscribes to their change signals.
    /// </summary>
    public void Initialize(PlayerInventory inventory, PlayerScanLibrary scanLibrary)
    {
        _inventory = inventory;
        _scanLibrary = scanLibrary;

        if (_inventory != null)
        {
            _inventory.Changed += RebuildInventoryList;
        }
        if (_scanLibrary != null)
        {
            _scanLibrary.Changed += RebuildScanList;
        }

        RebuildInventoryList();
        RebuildScanList();
    }

    private void RebuildInventoryList()
    {
        _inventoryList.Clear();
        _inventoryIdsByIndex.Clear();

        if (_inventory == null)
        {
            return;
        }

        foreach (PlayerInventory.PlacedItem item in _inventory.Items)
        {
            string displayText = item.Data.DisplayName + "  (x" + item.Quantity.ToString() + ")";
            _inventoryList.AddItem(displayText, item.Data.Icon);
            _inventoryIdsByIndex.Add(item.Data.Id);
        }
    }

    private void RebuildScanList()
    {
        _scanList.Clear();
        _scanIdsByIndex.Clear();

        if (_scanLibrary == null)
        {
            return;
        }

        foreach (KeyValuePair<string, PlayerScanLibrary.ScanEntry> pair in _scanLibrary.Scans)
        {
            PlayerScanLibrary.ScanEntry entry = pair.Value;
            _scanList.AddItem(entry.Name, entry.Thumbnail);
            _scanIdsByIndex.Add(entry.Id);
        }
    }

    private void OnInventoryItemSelected(long index)
    {
        int listIndex = (int)index;
        if (listIndex < 0 || listIndex >= _inventoryIdsByIndex.Count)
        {
            GD.PrintErr($"SourceListPanel: Inventory index {listIndex} out of range (count {_inventoryIdsByIndex.Count}).");
            return;
        }
        EmitSignal(SignalName.EntrySelected, (int)SourceType.InventoryItem, _inventoryIdsByIndex[listIndex]);
    }

    private void OnScanItemSelected(long index)
    {
        int listIndex = (int)index;
        if (listIndex < 0 || listIndex >= _scanIdsByIndex.Count)
        {
            GD.PrintErr($"SourceListPanel: Scan index {listIndex} out of range (count {_scanIdsByIndex.Count}).");
            return;
        }
        EmitSignal(SignalName.EntrySelected, (int)SourceType.Scan, _scanIdsByIndex[listIndex]);
    }
}