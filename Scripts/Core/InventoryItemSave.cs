/// <summary>
/// Persistable placement of a single inventory stack.
/// </summary>
public class InventoryItemSave
{
    public string ItemDataPath { get; set; } = "";

    public int GridX { get; set; }

    public int GridY { get; set; }

    public int Quantity { get; set; }
}
