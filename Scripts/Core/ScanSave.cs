/// <summary>
/// Persistable record of a single PlayerScanLibrary entry.
/// </summary>
public class ScanSave
{
    public string Id { get; set; } = "";

    public string Name { get; set; } = "";

    public string Description { get; set; } = "";

    public string LocationTag { get; set; } = "";

    public string FunctionTag { get; set; } = "";

    public string PeriodTag { get; set; } = "";

    public string ScenePath { get; set; } = "";

    public string ThumbnailPath { get; set; } = "";

    public string PreviewMeshPath { get; set; } = "";
}
