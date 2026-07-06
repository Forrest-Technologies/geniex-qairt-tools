namespace QairtTui.Models;


/// <summary>
/// How well a model is expected to fit in available RAM. Ordered best-to-worst so callers can
/// compare (e.g. "fits or tight" == rank &lt;= Tight).
/// </summary>
public enum RamFitVerdict
{
    Fits,
    Tight,
    Evict,
    Disk,
    Unknown
}


/// <summary>
/// The result of a RAM-fit calculation for a model of a given size at a given context length.
/// Color is derived from <see cref="Verdict"/> in the presentation layer.
/// </summary>
public sealed record RamFit
{
    #region Properties

    public required RamFitVerdict Verdict { get; init; }

    /// <summary>Short badge: "RAM OK" / "TIGHT" / "SWAPPY" / "ON DISK" / "?".</summary>
    public required string Badge { get; init; }

    /// <summary>Longer explanation shown next to the badge.</summary>
    public string Detail { get; init; } = string.Empty;

    #endregion
}
