using System.Collections.Generic;

/// <summary>
/// JSON-friendly mirror of SiteState.
/// </summary>
public class SiteStateSave
{
    public string SiteId { get; set; } = "";

    public List<ObjectStateRecordSave> ObjectRecords { get; set; } =
        new List<ObjectStateRecordSave>();

    public List<SpawnedItemRecordSave> SpawnedItems { get; set; } =
        new List<SpawnedItemRecordSave>();
}
