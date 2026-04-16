using System.Collections.Generic;

/// <summary>
/// Full serializable player snapshot captured per save.
/// </summary>
public class PlayerSaveData
{
    public Vec3Save Position { get; set; } = new Vec3Save();

    public Vec3Save RotationDegrees { get; set; } = new Vec3Save();

    public float StaminaCurrent { get; set; }

    public float StaminaCurrentMax { get; set; }

    public List<InventoryItemSave> Inventory { get; set; } = new List<InventoryItemSave>();

    public List<ScanSave> Scans { get; set; } = new List<ScanSave>();

    public Dictionary<string, string> KnowledgeGuesses { get; set; } =
        new Dictionary<string, string>();

    public List<string> KnowledgeFound { get; set; } = new List<string>();
}
