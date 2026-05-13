using Godot;
using System.Collections.Generic;

/// <summary>
/// Autoload service that owns all per-site persistence data.
/// Listens to SiteManager.TravelStarted to snapshot the departing site, and
/// reapplies dropped items after SiteIdentifier notifies a deferred load hook.
/// </summary>
public partial class WorldState : Node
{
    /// <summary>
    /// Scene instantiated for dropped items when ScenePath on the record is empty
    /// or when spawning live drops from inventory.
    /// </summary>
    [Export(PropertyHint.File, "*.tscn")]
    public string DefaultDroppedPickupScenePath { get; set; } = "res://Scenes/Objects/DroppedPickup.tscn";

    private readonly Dictionary<string, SiteState> _siteStates = new();

    /// <summary>
    /// Registered persistent objects keyed by PersistenceId for O(1) duplicate detection
    /// and fast lookup during site snapshots.
    /// </summary>
    private readonly Dictionary<string, PersistentObject> _registeredObjects = new();

    /// <summary>
    /// Godot lifecycle: subscribes to SiteManager travel events.
    /// </summary>
    public override void _Ready()
    {
        SiteManager siteManager = GetNodeOrNull<SiteManager>("/root/SiteManager");
        if (siteManager != null)
        {
            siteManager.TravelStarted += OnTravelStarted;
        }
    }

    /// <summary>
    /// Returns the SiteState for the given site, or null if none exists yet.
    /// </summary>
    /// <param name="siteId">Site identifier from SiteData / SiteIdentifier.</param>
    /// <returns>Stored site state, or null.</returns>
    public SiteState GetSiteState(string siteId)
    {
        _siteStates.TryGetValue(siteId, out SiteState state);
        return state;
    }

    /// <summary>
    /// Returns the SiteState for the given site, creating one when missing.
    /// </summary>
    /// <param name="siteId">Site identifier.</param>
    /// <returns>Existing or new SiteState instance.</returns>
    public SiteState GetOrCreateSiteState(string siteId)
    {
        if (_siteStates.TryGetValue(siteId, out SiteState existing))
        {
            return existing;
        }

        SiteState newState = new SiteState();
        newState.SiteId = siteId;
        _siteStates[siteId] = newState;
        return newState;
    }

    /// <summary>
    /// Returns the persisted record for an object, or null when none exists.
    /// </summary>
    /// <param name="siteId">Owning site id.</param>
    /// <param name="persistenceId">Object persistence id.</param>
    /// <returns>The object record, or null.</returns>
    public ObjectStateRecord GetObjectRecord(string siteId, string persistenceId)
    {
        SiteState state = GetSiteState(siteId);
        if (state == null)
        {
            return null;
        }

        return state.FindRecord(persistenceId);
    }

    /// <summary>
    /// Immediately marks a scene-native object as removed for the given site.
    /// </summary>
    /// <param name="siteId">Site that owns the object.</param>
    /// <param name="persistenceId">Stable id from PersistentObject.</param>
    public void MarkObjectRemoved(string siteId, string persistenceId)
    {
        SiteState state = GetOrCreateSiteState(siteId);
        ObjectStateRecord record = state.FindRecord(persistenceId);

        if (record == null)
        {
            record = new ObjectStateRecord();
            record.PersistenceId = persistenceId;
            state.ObjectRecords.Add(record);
        }

        record.IsRemoved = true;
    }

    /// <summary>
    /// Removes a spawned-item record so it is not recreated on next visit.
    /// </summary>
    /// <param name="siteId">Site that owns the record.</param>
    /// <param name="persistenceId">Spawned item id.</param>
    public void RemoveSpawnedItem(string siteId, string persistenceId)
    {
        SiteState state = GetSiteState(siteId);
        if (state == null)
        {
            return;
        }

        if (!state.RemoveSpawnedItem(persistenceId))
        {
            GD.PrintErr(
                $"WorldState: No spawned-item record found for '{persistenceId}' "
                + $"in site '{siteId}'.");
        }
    }

    /// <summary>
    /// Appends a spawned item record built by the caller.
    /// </summary>
    /// <param name="siteId">Target site id.</param>
    /// <param name="record">Spawn metadata.</param>
    public void RecordSpawnedItem(string siteId, SpawnedItemRecord record)
    {
        SiteState state = GetOrCreateSiteState(siteId);
        state.SpawnedItems.Add(record);
    }

    /// <summary>
    /// Records a dropped item and returns the generated persistence id.
    /// </summary>
    /// <param name="siteId">Site receiving the drop.</param>
    /// <param name="itemDataPath">res:// path to ItemData.</param>
    /// <param name="scenePath">Scene to instantiate on revisit (may be empty to use default).</param>
    /// <param name="position">World-space position stored for respawn.</param>
    /// <param name="rotationDegrees">Euler rotation in degrees for respawn.</param>
    /// <param name="quantity">Stack size for PickupItem.</param>
    /// <returns>New persistence id string.</returns>
    public string DropItem(
        string siteId,
        string itemDataPath,
        string scenePath,
        Vector3 position,
        Vector3 rotationDegrees,
        int quantity)
    {
        string generatedId = GenerateSpawnedItemId();

        SpawnedItemRecord record = new SpawnedItemRecord();
        record.PersistenceId = generatedId;
        record.ItemDataPath = itemDataPath;
        record.ScenePath = scenePath;
        record.Position = position;
        record.RotationDegrees = rotationDegrees;
        record.Quantity = quantity;

        RecordSpawnedItem(siteId, record);
        return generatedId;
    }

    /// <summary>
    /// Records a dropped item with quantity 1.
    /// </summary>
    /// <param name="siteId">Site receiving the drop.</param>
    /// <param name="itemDataPath">res:// path to ItemData.</param>
    /// <param name="scenePath">Scene path for respawn.</param>
    /// <param name="position">World position.</param>
    /// <param name="rotationDegrees">Euler degrees.</param>
    /// <returns>Generated persistence id.</returns>
    public string DropItem(
        string siteId,
        string itemDataPath,
        string scenePath,
        Vector3 position,
        Vector3 rotationDegrees)
    {
        return DropItem(siteId, itemDataPath, scenePath, position, rotationDegrees, 1);
    }

    /// <summary>
    /// Inserts a drop record and instantiates the configured pickup under the given parent.
    /// </summary>
    /// <param name="siteId">Active site id.</param>
    /// <param name="itemData">Item definition (also used when ResourcePath is missing).</param>
    /// <param name="quantity">Pickup quantity.</param>
    /// <param name="globalPosition">World-space position for the drop root.</param>
    /// <param name="rotationDegrees">World-space euler rotation in degrees.</param>
    /// <param name="parentNode">Node that will own the instantiated root (usually CurrentScene).</param>
    /// <returns>The instantiated root, or null on failure.</returns>
    public Node3D SpawnDroppedItemLive(
        string siteId,
        ItemData itemData,
        int quantity,
        Vector3 globalPosition,
        Vector3 rotationDegrees,
        Node parentNode)
    {
        if (itemData == null)
        {
            GD.PrintErr("WorldState.SpawnDroppedItemLive: itemData is null.");
            return null;
        }

        if (parentNode == null)
        {
            GD.PrintErr("WorldState.SpawnDroppedItemLive: parentNode is null.");
            return null;
        }

        string itemDataPath = itemData.ResourcePath;
        if (string.IsNullOrEmpty(itemDataPath))
        {
            GD.PrintErr(
                "WorldState.SpawnDroppedItemLive: ItemData has no ResourcePath; "
                + "drops cannot be restored after travel. Assign a saved .tres resource.");
        }

        string scenePath = DefaultDroppedPickupScenePath;
        string persistenceId = DropItem(
            siteId,
            itemDataPath,
            scenePath,
            globalPosition,
            rotationDegrees,
            quantity);

        SiteState state = GetOrCreateSiteState(siteId);
        SpawnedItemRecord record = state.FindSpawnedItem(persistenceId);
        if (record == null)
        {
            GD.PrintErr("WorldState.SpawnDroppedItemLive: Failed to locate new spawned record.");
            return null;
        }

        return SpawnItemFromRecord(record, parentNode, itemData);
    }

    /// <summary>
    /// Registers a PersistentObject for travel-time snapshots.
    /// </summary>
    /// <param name="persistentObject">Component to track.</param>
    public void RegisterPersistentObject(PersistentObject persistentObject)
    {
        if (string.IsNullOrEmpty(persistentObject.PersistenceId))
        {
            GD.PrintErr(
                $"WorldState: PersistentObject at '{persistentObject.GetPath()}' "
                + "has an empty PersistenceId and will not be tracked.");
            return;
        }

        if (_registeredObjects.TryGetValue(
                persistentObject.PersistenceId,
                out PersistentObject existing)
            && existing != persistentObject)
        {
            GD.PrintErr(
                $"WorldState: Duplicate PersistenceId '{persistentObject.PersistenceId}' "
                + $"between '{existing.GetPath()}' and '{persistentObject.GetPath()}'. "
                + "Skipping registration.");
            return;
        }

        _registeredObjects[persistentObject.PersistenceId] = persistentObject;
    }

    /// <summary>
    /// Unregisters a PersistentObject (typically on tree exit).
    /// </summary>
    /// <param name="persistentObject">Component leaving the tree.</param>
    public void UnregisterPersistentObject(PersistentObject persistentObject)
    {
        if (_registeredObjects.TryGetValue(
                persistentObject.PersistenceId,
                out PersistentObject stored)
            && stored == persistentObject)
        {
            _registeredObjects.Remove(persistentObject.PersistenceId);
        }
    }

    /// <summary>
    /// Called after the site scene has settled so dropped items can spawn.
    /// </summary>
    /// <param name="siteId">Site that finished loading.</param>
    /// <param name="sceneRoot">Root node passed from SiteIdentifier (its parent).</param>
    public void OnSiteSceneReady(string siteId, Node sceneRoot)
    {
        SiteState state = GetSiteState(siteId);
        if (state == null)
        {
            return;
        }

        foreach (SpawnedItemRecord itemRecord in state.SpawnedItems)
        {
            SpawnItemFromRecord(itemRecord, sceneRoot, null);
        }
    }

    /// <summary>
    /// Snapshots every registered PersistentObject into the given site's state.
    /// Preserves existing removal flags for objects no longer in the tree.
    /// </summary>
    /// <param name="siteId">Site being left.</param>
    public void CaptureCurrentSiteState(string siteId)
    {
        if (string.IsNullOrEmpty(siteId))
        {
            return;
        }

        SiteState state = GetOrCreateSiteState(siteId);

        foreach (PersistentObject obj in _registeredObjects.Values)
        {
            if (!IsInstanceValid(obj))
            {
                continue;
            }

            if (obj.IsSpawnedItem)
            {
                continue;
            }

            ObjectStateRecord existing = state.FindRecord(obj.PersistenceId);
            if (existing != null && existing.IsRemoved)
            {
                continue;
            }

            ObjectStateRecord captured = obj.CaptureState();
            state.SetRecord(captured);
        }
    }

    /// <summary>
    /// Builds a JSON-friendly mirror of all site states for inclusion in SaveData.
    /// </summary>
    /// <returns>Per-site snapshots keyed by site id.</returns>
    public Dictionary<string, SiteStateSave> BuildSnapshot()
    {
        Dictionary<string, SiteStateSave> snapshot = new Dictionary<string, SiteStateSave>();

        foreach (KeyValuePair<string, SiteState> pair in _siteStates)
        {
            SiteState state = pair.Value;
            SiteStateSave saveState = new SiteStateSave();
            saveState.SiteId = state.SiteId;

            foreach (ObjectStateRecord record in state.ObjectRecords)
            {
                ObjectStateRecordSave saveRecord = new ObjectStateRecordSave();
                saveRecord.PersistenceId = record.PersistenceId;
                saveRecord.IsRemoved = record.IsRemoved;
                saveRecord.HasTransformOverride = record.HasTransformOverride;
                saveRecord.Position = new Vec3Save(record.PositionOverride);
                saveRecord.RotationDegrees = new Vec3Save(record.RotationDegreesOverride);

                if (record.Properties != null)
                {
                    foreach (Variant propKey in record.Properties.Keys)
                    {
                        string propKeyString = propKey.AsString();
                        Variant propValue = record.Properties[propKey];
                        saveRecord.Properties[propKeyString] = PropertyBagEntry.FromVariant(propValue);
                    }
                }

                saveState.ObjectRecords.Add(saveRecord);
            }

            foreach (SpawnedItemRecord spawned in state.SpawnedItems)
            {
                SpawnedItemRecordSave saveSpawned = new SpawnedItemRecordSave();
                saveSpawned.PersistenceId = spawned.PersistenceId;
                saveSpawned.ItemDataPath = spawned.ItemDataPath;
                saveSpawned.ScenePath = spawned.ScenePath;
                saveSpawned.Quantity = spawned.Quantity;
                saveSpawned.Position = new Vec3Save(spawned.Position);
                saveSpawned.RotationDegrees = new Vec3Save(spawned.RotationDegrees);
                saveState.SpawnedItems.Add(saveSpawned);
            }

            snapshot[pair.Key] = saveState;
        }

        return snapshot;
    }

    /// <summary>
    /// Replaces all site state with data loaded from a save snapshot.
    /// </summary>
    /// <param name="snapshot">Deserialized site states, or null to clear only.</param>
    public void RestoreFromSnapshot(Dictionary<string, SiteStateSave> snapshot)
    {
        _siteStates.Clear();
        if (snapshot == null)
        {
            return;
        }

        foreach (KeyValuePair<string, SiteStateSave> pair in snapshot)
        {
            SiteStateSave saveState = pair.Value;
            SiteState state = new SiteState();
            state.SiteId = saveState.SiteId;

            foreach (ObjectStateRecordSave saveRecord in saveState.ObjectRecords)
            {
                ObjectStateRecord record = new ObjectStateRecord();
                record.PersistenceId = saveRecord.PersistenceId;
                record.IsRemoved = saveRecord.IsRemoved;
                record.HasTransformOverride = saveRecord.HasTransformOverride;
                record.PositionOverride = saveRecord.Position.ToVector3();
                record.RotationDegreesOverride = saveRecord.RotationDegrees.ToVector3();
                record.Properties = new Godot.Collections.Dictionary();
                foreach (KeyValuePair<string, PropertyBagEntry> propPair in saveRecord.Properties)
                {
                    record.Properties[propPair.Key] = propPair.Value.ToVariant();
                }

                state.ObjectRecords.Add(record);
            }

            foreach (SpawnedItemRecordSave saveSpawned in saveState.SpawnedItems)
            {
                SpawnedItemRecord spawned = new SpawnedItemRecord();
                spawned.PersistenceId = saveSpawned.PersistenceId;
                spawned.ItemDataPath = saveSpawned.ItemDataPath;
                spawned.ScenePath = saveSpawned.ScenePath;
                spawned.Quantity = saveSpawned.Quantity;
                spawned.Position = saveSpawned.Position.ToVector3();
                spawned.RotationDegrees = saveSpawned.RotationDegrees.ToVector3();
                state.SpawnedItems.Add(spawned);
            }

            _siteStates[pair.Key] = state;
        }
    }

    /// <summary>
    /// Clears all cached site state for a new session or return to boot.
    /// </summary>
    public void ResetAll()
    {
        _siteStates.Clear();
    }

    private void OnTravelStarted(string fromSiteId, string toSiteId)
    {
        CaptureCurrentSiteState(fromSiteId);
    }

    private Node3D SpawnItemFromRecord(SpawnedItemRecord record, Node parentNode, ItemData runtimeItemDataFallback)
    {
        string scenePath = record.ScenePath;
        if (string.IsNullOrEmpty(scenePath))
        {
            scenePath = DefaultDroppedPickupScenePath;
        }

        if (string.IsNullOrEmpty(scenePath))
        {
            GD.PrintErr(
                $"WorldState: SpawnedItemRecord '{record.PersistenceId}' has no ScenePath "
                + "and DefaultDroppedPickupScenePath is empty.");
            return null;
        }

        PackedScene packedScene = GD.Load<PackedScene>(scenePath);
        if (packedScene == null)
        {
            GD.PrintErr(
                $"WorldState: Failed to load scene '{scenePath}' "
                + $"for spawned item '{record.PersistenceId}'.");
            return null;
        }

        Node instance = packedScene.Instantiate();

        PersistentObject persistent = FindOrCreatePersistentChild(instance);
        persistent.PersistenceId = record.PersistenceId;
        persistent.IsSpawnedItem = true;

        ItemData appliedData = LoadItemDataForRecord(record, runtimeItemDataFallback);
        PickupItem pickup = FindPickupItemDeep(instance);
        if (pickup != null && appliedData != null)
        {
            pickup.Data = appliedData;
            pickup.Quantity = record.Quantity;
        }
        else
        {
            if (pickup == null)
            {
                GD.PrintErr(
                    $"WorldState: No PickupItem found under spawned instance for '{record.PersistenceId}'.");
            }

            if (appliedData == null && !string.IsNullOrEmpty(record.ItemDataPath))
            {
                GD.PrintErr(
                    $"WorldState: Could not resolve ItemData for spawned item '{record.PersistenceId}'.");
            }
        }

        parentNode.AddChild(instance);

        Node3D instance3D = instance as Node3D;
        if (instance3D != null)
        {
            instance3D.GlobalPosition = record.Position;
            Vector3 rotationRadians = record.RotationDegrees * (Mathf.Pi / 180f);
            instance3D.GlobalBasis = Basis.FromEuler(rotationRadians);
        }

        return instance3D;
    }

    private static PersistentObject FindOrCreatePersistentChild(Node parent)
    {
        foreach (Node child in parent.GetChildren())
        {
            if (child is PersistentObject existing)
            {
                return existing;
            }
        }

        PersistentObject created = new PersistentObject();
        created.Name = "PersistentObject";
        parent.AddChild(created);
        return created;
    }

    private static PickupItem FindPickupItemDeep(Node root)
    {
        if (root is PickupItem direct)
        {
            return direct;
        }

        foreach (Node child in root.GetChildren())
        {
            PickupItem found = FindPickupItemDeep(child);
            if (found != null)
            {
                return found;
            }
        }

        return null;
    }

    private ItemData LoadItemDataForRecord(SpawnedItemRecord record, ItemData runtimeFallback)
    {
        if (!string.IsNullOrEmpty(record.ItemDataPath))
        {
            Resource loaded = GD.Load<Resource>(record.ItemDataPath);
            if (loaded is ItemData fromDisk)
            {
                return fromDisk;
            }
        }

        return runtimeFallback;
    }

    private static string GenerateSpawnedItemId()
    {
        return "spawned_" + System.Guid.NewGuid().ToString("N");
    }
}
