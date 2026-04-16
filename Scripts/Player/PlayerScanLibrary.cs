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
}