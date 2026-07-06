namespace QairtTui.Models;


/// <summary>
/// A model present in the GenieX store, parsed from `geniex list`.
/// </summary>
public sealed record GeniexModel
{
    #region Properties

    public required string Name { get; init; }

    public long SizeBytes { get; init; }

    /// <summary>Raw size text as printed by geniex (e.g. "6.4 GiB").</summary>
    public string SizeText { get; init; } = string.Empty;

    /// <summary>Available precisions (e.g. ["Q4_0", "Q4_K_M"]). The first is used to disambiguate.</summary>
    public IReadOnlyList<string> Precisions { get; init; } = [];

    #endregion
}
