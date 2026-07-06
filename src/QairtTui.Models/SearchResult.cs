namespace QairtTui.Models;


/// <summary>
/// One HuggingFace search/browse hit, annotated with a size estimate and RAM-fit badge.
/// </summary>
public sealed record SearchResult
{
    #region Properties

    public required string Model { get; init; }

    /// <summary>Format badge: "GGUF", "QC" (a qualcomm/* repo), or empty.</summary>
    public string Format { get; init; } = string.Empty;

    public DateTimeOffset? CreatedAt { get; init; }

    public int Downloads { get; init; }

    public int Likes { get; init; }

    /// <summary>Rough size estimate in GB from the model name (~0.62 GB per billion params).</summary>
    public double? ApproxSizeGB { get; init; }

    public RamFit? Fit { get; init; }

    #endregion
}
