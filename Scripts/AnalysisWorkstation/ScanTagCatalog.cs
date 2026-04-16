/// <summary>
/// Single source of truth for selectable scan classification tag values.
/// Skeleton implementation; migrate to a Resource (.tres) registry when the tag
/// vocabulary becomes data-driven.
/// </summary>
public static class ScanTagCatalog
{
    public const string UnsetLabel = "(Unset)";

    public static readonly string[] FunctionTags =
    {
        "Ceremonial",
        "Domestic",
        "Military",
        "Funerary",
        "Decorative",
        "Structural",
        "Unknown"
    };

    public static readonly string[] PeriodTags =
    {
        "Archaic",
        "Classical",
        "Imperial",
        "Late",
        "Unknown"
    };
}