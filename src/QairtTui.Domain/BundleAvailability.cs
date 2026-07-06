namespace QairtTui.Domain;


/// <summary>
/// What a HuggingFace repo's release_assets.json offers for a specific chipset. Computed by the
/// HuggingFace client from the manifest and fed into <see cref="ReadinessEvaluator"/>.
/// </summary>
public sealed record BundleAvailability
{
    #region Properties

    public bool HasQairt { get; init; }

    public bool HasGenie { get; init; }

    public bool HasGguf { get; init; }

    public string? Qairt { get; init; }

    public bool HasNpuBundle => HasQairt || HasGenie;

    #endregion

    #region Public Methods

    public static BundleAvailability None => new();

    #endregion
}
