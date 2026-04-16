using Godot;
using Godot.Collections;

/// <summary>
/// Holds all persistence data for a single site — which objects were removed,
/// which were moved or had their state changed, and which items were dropped
/// into the scene by the player.
/// </summary>
[GlobalClass]
public partial class SiteState : Resource
{
    [Export] public string SiteId { get; set; } = "";

    /// <summary>Per-object state snapshots keyed internally by PersistenceId.</summary>
    [Export] public Array<ObjectStateRecord> ObjectRecords { get; set; } = new();

    /// <summary>Items dropped by the player that need to be re-spawned on revisit.</summary>
    [Export] public Array<SpawnedItemRecord> SpawnedItems { get; set; } = new();

    /// <summary>
    /// Finds the record for a given persistence ID, or null if none exists.
    /// </summary>
    /// <param name="persistenceId">Stable id for the object within the site.</param>
    /// <returns>The matching record, or null.</returns>
    public ObjectStateRecord FindRecord(string persistenceId)
    {
        foreach (ObjectStateRecord record in ObjectRecords)
        {
            if (record.PersistenceId == persistenceId)
            {
                return record;
            }
        }

        return null;
    }

    /// <summary>
    /// Replaces an existing record with the same PersistenceId, or appends a new one.
    /// </summary>
    /// <param name="record">Snapshot to store.</param>
    public void SetRecord(ObjectStateRecord record)
    {
        for (int i = 0; i < ObjectRecords.Count; i++)
        {
            if (ObjectRecords[i].PersistenceId == record.PersistenceId)
            {
                ObjectRecords[i] = record;
                return;
            }
        }

        ObjectRecords.Add(record);
    }

    /// <summary>
    /// Finds a spawned-item record by persistence ID, or null.
    /// </summary>
    /// <param name="persistenceId">Runtime id assigned when the item was dropped.</param>
    /// <returns>The matching spawned record, or null.</returns>
    public SpawnedItemRecord FindSpawnedItem(string persistenceId)
    {
        foreach (SpawnedItemRecord item in SpawnedItems)
        {
            if (item.PersistenceId == persistenceId)
            {
                return item;
            }
        }

        return null;
    }

    /// <summary>
    /// Removes a spawned-item record by persistence ID.
    /// Returns true if a record was found and removed.
    /// </summary>
    /// <param name="persistenceId">Runtime id of the dropped item.</param>
    /// <returns>True when a record was removed.</returns>
    public bool RemoveSpawnedItem(string persistenceId)
    {
        for (int i = 0; i < SpawnedItems.Count; i++)
        {
            if (SpawnedItems[i].PersistenceId == persistenceId)
            {
                SpawnedItems.RemoveAt(i);
                return true;
            }
        }

        return false;
    }
}
