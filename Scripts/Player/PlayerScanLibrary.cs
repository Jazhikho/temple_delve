using Godot;
using System.Collections.Generic;

/// <summary>
/// Stores 3D scan records collected by the player.
/// Each scan carries a preview mesh (or scene path), an auto-assigned location tag,
/// and player-editable classification tags.
/// </summary>
public partial class PlayerScanLibrary : Node
{
    [Signal] public delegate void ScanAddedEventHandler(string scanId);
    [Signal] public delegate void ScanRemovedEventHandler(string scanId);
    [Signal] public delegate void ChangedEventHandler();

    public class ScanEntry
    {
        public string Id;
        public string Name;
        public string Description;
        public Texture2D Thumbnail;

        /// <summary>Stand-in geometry rendered in the viewer. Optional if ScenePath is set.</summary>
        public Mesh PreviewMesh;

        /// <summary>Optional resource path to a full 3D scene for future use.</summary>
        public string ScenePath;

        /// <summary>Auto-assigned at capture time; read-only in UI.</summary>
        public string LocationTag;

        /// <summary>Player-assigned classification. Empty string means unset.</summary>
        public string FunctionTag;

        /// <summary>Player-assigned classification. Empty string means unset.</summary>
        public string PeriodTag;
    }

    private readonly Dictionary<string, ScanEntry> _scans = new();
    public IReadOnlyDictionary<string, ScanEntry> Scans => _scans;

    /// <summary>
    /// Registers a new scan. Rejects duplicates by id.
    /// </summary>
    public void Add(
        string id,
        string name,
        string description,
        Texture2D thumbnail,
        Mesh previewMesh,
        string locationTag,
        string scenePath = "")
    {
        if (_scans.ContainsKey(id))
        {
            GD.PrintErr($"PlayerScanLibrary.Add: Scan '{id}' already exists; ignoring duplicate.");
            return;
        }

        _scans[id] = new ScanEntry
        {
            Id = id,
            Name = name,
            Description = description,
            Thumbnail = thumbnail,
            PreviewMesh = previewMesh,
            ScenePath = scenePath,
            LocationTag = locationTag,
            FunctionTag = "",
            PeriodTag = ""
        };

        EmitSignal(SignalName.ScanAdded, id);
        EmitSignal(SignalName.Changed);
    }

    public bool Remove(string id)
    {
        if (!_scans.Remove(id))
        {
            return false;
        }
        EmitSignal(SignalName.ScanRemoved, id);
        EmitSignal(SignalName.Changed);
        return true;
    }

    public bool Has(string id)
    {
        return _scans.ContainsKey(id);
    }

    public ScanEntry Get(string id)
    {
        if (_scans.TryGetValue(id, out ScanEntry entry))
        {
            return entry;
        }
        return null;
    }

    /// <summary>
    /// Updates the player-assigned function tag for a scan and emits Changed.
    /// </summary>
    public void SetFunctionTag(string id, string functionTag)
    {
        ScanEntry entry = Get(id);
        if (entry == null)
        {
            GD.PrintErr($"PlayerScanLibrary.SetFunctionTag: Scan '{id}' not found.");
            return;
        }
        entry.FunctionTag = functionTag;
        EmitSignal(SignalName.Changed);
    }

    /// <summary>
    /// Updates the player-assigned period tag for a scan and emits Changed.
    /// </summary>
    public void SetPeriodTag(string id, string periodTag)
    {
        ScanEntry entry = Get(id);
        if (entry == null)
        {
            GD.PrintErr($"PlayerScanLibrary.SetPeriodTag: Scan '{id}' not found.");
            return;
        }
        entry.PeriodTag = periodTag;
        EmitSignal(SignalName.Changed);
    }

    /// <summary>
    /// Serializes scan entries into save-ready records.
    /// </summary>
    /// <returns>List of scan saves; mesh/texture only when ResourcePath is set.</returns>
    public System.Collections.Generic.List<ScanSave> CaptureSaveState()
    {
        System.Collections.Generic.List<ScanSave> result =
            new System.Collections.Generic.List<ScanSave>();

        foreach (System.Collections.Generic.KeyValuePair<string, ScanEntry> pair in _scans)
        {
            ScanEntry entry = pair.Value;
            ScanSave save = new ScanSave();
            save.Id = entry.Id;
            save.Name = entry.Name;
            save.Description = entry.Description;
            save.LocationTag = entry.LocationTag;
            save.FunctionTag = entry.FunctionTag;
            save.PeriodTag = entry.PeriodTag;
            save.ScenePath = entry.ScenePath;

            if (entry.Thumbnail != null)
            {
                save.ThumbnailPath = entry.Thumbnail.ResourcePath;
            }

            if (entry.PreviewMesh != null)
            {
                save.PreviewMeshPath = entry.PreviewMesh.ResourcePath;
            }

            result.Add(save);
        }

        return result;
    }

    /// <summary>
    /// Replaces all scan entries with saved data, reloading resources when paths exist.
    /// </summary>
    /// <param name="savedScans">Serialized scans from disk.</param>
    public void ApplySaveState(System.Collections.Generic.List<ScanSave> savedScans)
    {
        _scans.Clear();
        if (savedScans != null)
        {
            foreach (ScanSave save in savedScans)
            {
                ScanEntry entry = new ScanEntry();
                entry.Id = save.Id;
                entry.Name = save.Name;
                entry.Description = save.Description;
                entry.LocationTag = save.LocationTag;
                entry.FunctionTag = save.FunctionTag;
                entry.PeriodTag = save.PeriodTag;
                entry.ScenePath = save.ScenePath;

                if (!string.IsNullOrEmpty(save.ThumbnailPath))
                {
                    entry.Thumbnail = GD.Load<Texture2D>(save.ThumbnailPath);
                }

                if (!string.IsNullOrEmpty(save.PreviewMeshPath))
                {
                    entry.PreviewMesh = GD.Load<Mesh>(save.PreviewMeshPath);
                }

                _scans[save.Id] = entry;
            }
        }

        EmitSignal(SignalName.Changed);
    }
}
