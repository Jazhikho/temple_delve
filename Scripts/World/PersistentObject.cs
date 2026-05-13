using Godot;

/// <summary>
/// Attach as a child of any Node3D that needs its state to survive
/// scene reloads. Handles removal when picked up or destroyed, transform
/// overrides when pushed or moved, and arbitrary property bags for
/// gameplay state such as levers or doors.
/// </summary>
public partial class PersistentObject : Node
{
    /// <summary>
    /// Stable identifier unique within the site. Must be set in the editor
    /// for scene-native objects. Assigned at runtime for spawned items.
    /// </summary>
    [Export] public string PersistenceId { get; set; } = "";

    /// <summary>When true, the parent Node3D's transform is captured and restored.</summary>
    [Export] public bool TrackTransform { get; set; } = true;

    /// <summary>
    /// Set to true by WorldState when this object was spawned from a
    /// SpawnedItemRecord rather than being part of the original scene.
    /// Controls whether MarkRemoved deletes a spawned-item record or creates
    /// a removal record.
    /// </summary>
    [Export] public bool IsSpawnedItem { get; set; }

    /// <summary>
    /// Emitted after persisted state has been applied during scene load.
    /// Connect from sibling scripts that need to update visuals or logic.
    /// </summary>
    [Signal]
    public delegate void StateRestoredEventHandler();

    /// <summary>True after RestoreState has run at least once this scene load.</summary>
    public bool IsRestored { get; private set; }

    private Godot.Collections.Dictionary _stateProperties = new();

    private WorldState _worldState;

    private SiteManager _siteManager;

    /// <summary>
    /// Godot lifecycle: caches autoloads and registers with WorldState.
    /// </summary>
    public override void _EnterTree()
    {
        _worldState = GetNodeOrNull<WorldState>("/root/WorldState");
        _siteManager = GetNodeOrNull<SiteManager>("/root/SiteManager");
        _worldState?.RegisterPersistentObject(this);
    }

    /// <summary>
    /// Godot lifecycle: unregisters from WorldState.
    /// </summary>
    public override void _ExitTree()
    {
        _worldState?.UnregisterPersistentObject(this);
    }

    /// <summary>
    /// Godot lifecycle: schedules restore after SiteManager knows the active site.
    /// </summary>
    public override void _Ready()
    {
        if (string.IsNullOrEmpty(PersistenceId))
        {
            GD.PrintErr(
                $"PersistentObject: PersistenceId is empty on '{GetPath()}'. "
                + "This object will not be tracked.");
            return;
        }

        CallDeferred(MethodName.RestoreState);
    }

    /// <summary>
    /// Stores an arbitrary property captured on the next site snapshot.
    /// </summary>
    /// <param name="key">Stable key such as "is_pulled".</param>
    /// <param name="value">Variant-compatible value.</param>
    public void SetProperty(string key, Variant value)
    {
        _stateProperties[key] = value;
    }

    /// <summary>
    /// Reads a previously stored property, or defaultValue when missing.
    /// </summary>
    /// <param name="key">Property key.</param>
    /// <param name="defaultValue">Value returned when the key is absent.</param>
    /// <returns>The stored value or the default.</returns>
    public Variant GetProperty(string key, Variant defaultValue = default)
    {
        if (_stateProperties.ContainsKey(key))
        {
            return _stateProperties[key];
        }

        return defaultValue;
    }

    /// <summary>
    /// Returns true when the given key exists in the property bag.
    /// </summary>
    /// <param name="key">Property key.</param>
    /// <returns>True when the key is present.</returns>
    public bool HasProperty(string key)
    {
        return _stateProperties.ContainsKey(key);
    }

    /// <summary>
    /// Marks this object as removed and updates WorldState immediately.
    /// The caller must still free the owning node when appropriate.
    /// </summary>
    public void MarkRemoved()
    {
        if (_worldState == null)
        {
            return;
        }

        string siteId = GetCurrentSiteId();
        if (string.IsNullOrEmpty(siteId))
        {
            GD.PrintErr(
                "PersistentObject: Cannot mark removal — current site ID is unknown "
                + $"(object '{PersistenceId}').");
            return;
        }

        if (IsSpawnedItem)
        {
            _worldState.RemoveSpawnedItem(siteId, PersistenceId);
        }
        else
        {
            _worldState.MarkObjectRemoved(siteId, PersistenceId);
        }
    }

    /// <summary>
    /// Builds an ObjectStateRecord reflecting this object's current state.
    /// </summary>
    /// <returns>A new snapshot for storage in SiteState.</returns>
    public ObjectStateRecord CaptureState()
    {
        ObjectStateRecord record = new ObjectStateRecord();
        record.PersistenceId = PersistenceId;
        record.IsRemoved = false;
        record.Properties = _stateProperties.Duplicate();

        if (TrackTransform && GetParent() is Node3D parent3D)
        {
            record.HasTransformOverride = true;
            record.PositionOverride = parent3D.Position;
            record.RotationDegreesOverride = parent3D.RotationDegrees;
        }

        return record;
    }

    private void RestoreState()
    {
        if (_worldState == null || _siteManager == null)
        {
            GD.PrintErr(
                $"PersistentObject '{PersistenceId}': WorldState or SiteManager is null during "
                + "RestoreState — persistence will not be applied for this object.");
            IsRestored = true;
            EmitSignal(SignalName.StateRestored);
            return;
        }

        string siteId = GetCurrentSiteId();
        if (string.IsNullOrEmpty(siteId))
        {
            IsRestored = true;
            EmitSignal(SignalName.StateRestored);
            return;
        }

        ObjectStateRecord record = _worldState.GetObjectRecord(siteId, PersistenceId);
        if (record == null)
        {
            IsRestored = true;
            EmitSignal(SignalName.StateRestored);
            return;
        }

        if (record.IsRemoved)
        {
            Node owner = GetParent();
            if (owner != null)
            {
                owner.QueueFree();
            }

            return;
        }

        if (record.HasTransformOverride && GetParent() is Node3D parent3D)
        {
            parent3D.Position = record.PositionOverride;
            parent3D.RotationDegrees = record.RotationDegreesOverride;
        }

        if (record.Properties != null)
        {
            _stateProperties = record.Properties.Duplicate();
        }

        IsRestored = true;
        EmitSignal(SignalName.StateRestored);
    }

    private string GetCurrentSiteId()
    {
        if (_siteManager == null)
        {
            return "";
        }

        return _siteManager.CurrentSiteId;
    }
}
