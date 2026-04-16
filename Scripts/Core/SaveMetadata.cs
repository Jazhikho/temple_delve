/// <summary>
/// Lightweight slot summary used by menus without loading the full save.
/// </summary>
public class SaveMetadata
{
    public int Version { get; set; }

    public string GameVersion { get; set; } = "";

    public string SlotId { get; set; } = "";

    public string SaveName { get; set; } = "";

    public string SavedAtIso { get; set; } = "";

    public double PlayTimeSeconds { get; set; }

    public string CurrentSiteId { get; set; } = "";

    public string CurrentSiteDisplayName { get; set; } = "";
}
