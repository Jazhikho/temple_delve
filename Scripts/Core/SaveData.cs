using System.Collections.Generic;

/// <summary>
/// Root document written to a save slot. Versioned; loads are rejected when
/// the schema version does not match the running build.
/// </summary>
public class SaveData
{
    public int Version { get; set; } = 1;

    public string GameVersion { get; set; } = "";

    public string SlotId { get; set; } = "";

    public string SaveName { get; set; } = "";

    public string SavedAtIso { get; set; } = "";

    public double PlayTimeSeconds { get; set; }

    public string CurrentSiteId { get; set; } = "";

    public string CurrentSiteDisplayName { get; set; } = "";

    public PlayerSaveData Player { get; set; } = new PlayerSaveData();

    public Dictionary<string, SiteStateSave> SiteStates { get; set; } =
        new Dictionary<string, SiteStateSave>();

    public Dictionary<string, PropertyBagEntry> Flags { get; set; } =
        new Dictionary<string, PropertyBagEntry>();

    /// <summary>
    /// Builds metadata for sidecar .meta.json files.
    /// </summary>
    /// <returns>Metadata mirroring header fields.</returns>
    public SaveMetadata BuildMetadata()
    {
        SaveMetadata metadata = new SaveMetadata();
        metadata.Version = Version;
        metadata.GameVersion = GameVersion;
        metadata.SlotId = SlotId;
        metadata.SaveName = SaveName;
        metadata.SavedAtIso = SavedAtIso;
        metadata.PlayTimeSeconds = PlayTimeSeconds;
        metadata.CurrentSiteId = CurrentSiteId;
        metadata.CurrentSiteDisplayName = CurrentSiteDisplayName;
        return metadata;
    }

    /// <summary>
    /// Validates that deserialized data is safe to apply for the current game build.
    /// </summary>
    /// <param name="data">Root save object, non-null.</param>
    /// <param name="expectedSchemaVersion">Schema version required by this build.</param>
    /// <param name="errorMessage">Populated when validation fails.</param>
    /// <returns>True when the save may be loaded.</returns>
    public static bool TryValidateForLoad(
        SaveData data,
        int expectedSchemaVersion,
        out string errorMessage)
    {
        errorMessage = "";

        if (data == null)
        {
            errorMessage = "SaveData.TryValidateForLoad: data is null.";
            return false;
        }

        if (data.Version != expectedSchemaVersion)
        {
            errorMessage =
                "Save file schema version "
                + data.Version
                + " does not match the running game schema version "
                + expectedSchemaVersion
                + ". This build only loads saves with an exact schema match.";
            return false;
        }

        if (data.Player == null)
        {
            errorMessage = "Save file is missing the Player section.";
            return false;
        }

        if (data.SiteStates == null)
        {
            errorMessage = "Save file is missing SiteStates (null).";
            return false;
        }

        if (data.Flags == null)
        {
            errorMessage = "Save file is missing Flags (null).";
            return false;
        }

        return true;
    }
}
