namespace QairtTui.Models;


/// <summary>
/// One ranked model in the Qualcomm-published catalog for a chipset.
/// </summary>
public sealed record CatalogEntry
{
    #region Properties

    public required string Model { get; init; }

    /// <summary>Estimated parameter count in billions; null when unknown (sorts last, renders "?").</summary>
    public double? SizeB { get; init; }

    public ReadinessTier Tier { get; init; } = ReadinessTier.None;

    /// <summary>Human label for the best path: "NPU best" / "NPU legacy" / "gguf only" / "none".</summary>
    public string Best { get; init; } = string.Empty;

    /// <summary>Comma-separated runtimes available (geniex_qairt/genie/llamacpp).</summary>
    public string Runtimes { get; init; } = string.Empty;

    public string? Qairt { get; init; }

    public int Likes { get; init; }

    public int Downloads { get; init; }

    #endregion
}


/// <summary>
/// The disk-cached catalog (data/catalog-cache.json). 6h TTL, invalidated on chipset change.
/// </summary>
public sealed record CatalogCache
{
    #region Properties

    public DateTimeOffset FetchedAt { get; init; }

    public string Chipset { get; init; } = string.Empty;

    public IReadOnlyList<CatalogEntry> Rows { get; init; } = [];

    #endregion
}
