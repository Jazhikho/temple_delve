/// <summary>
/// JSON-friendly mirror of SpawnedItemRecord.
/// </summary>
public class SpawnedItemRecordSave
{
    public string PersistenceId { get; set; } = "";

    public string ItemDataPath { get; set; } = "";

    public string ScenePath { get; set; } = "";

    public int Quantity { get; set; } = 1;

    public Vec3Save Position { get; set; } = new Vec3Save();

    public Vec3Save RotationDegrees { get; set; } = new Vec3Save();
}
