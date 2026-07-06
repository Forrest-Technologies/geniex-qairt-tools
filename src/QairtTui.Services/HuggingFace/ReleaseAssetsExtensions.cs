namespace QairtTui.Services.HuggingFace;


/// <summary>
/// Maps a raw release_assets manifest onto the domain's <see cref="BundleAvailability"/> and
/// resolves concrete download URLs for a chipset/runtime/precision.
/// </summary>
public static class ReleaseAssetsExtensions
{
    #region Public Methods

    /// <summary>What this manifest offers for a chipset: NPU bundles (qairt/genie), a GGUF, and QAIRT version.</summary>
    public static BundleAvailability ResolveBundle(this ReleaseAssets? assets, string chipset)
    {
        if (assets?.Precisions is null)
        {
            return BundleAvailability.None;
        }

        var hasQairt = false;
        var hasGenie = false;
        var hasGguf = false;
        string? qairt = null;

        foreach (var precision in assets.Precisions.Values)
        {
            if (!string.IsNullOrEmpty(precision.UniversalAssets?.GeniexLlamacpp?.DownloadUrl))
            {
                hasGguf = true;
            }

            if (precision.ChipsetAssets is null || !precision.ChipsetAssets.TryGetValue(chipset, out var runtimes))
            {
                continue;
            }

            foreach (var (runtime, asset) in runtimes)
            {
                if (runtime.Equals("geniex_qairt", StringComparison.OrdinalIgnoreCase))
                {
                    hasQairt = true;
                }
                else if (runtime.Equals("genie", StringComparison.OrdinalIgnoreCase))
                {
                    hasGenie = true;
                }

                if (!string.IsNullOrEmpty(asset.ToolVersions?.Qairt))
                {
                    qairt = asset.ToolVersions.Qairt;
                }
            }
        }

        return new BundleAvailability { HasQairt = hasQairt, HasGenie = hasGenie, HasGguf = hasGguf, Qairt = qairt };
    }

    /// <summary>
    /// Enumerates every (precision, runtime, url, qairt) available for a chipset, so a downloader
    /// can pick the requested runtime/precision with graceful fallback.
    /// </summary>
    public static IReadOnlyList<BundleAsset> ResolveAssets(this ReleaseAssets? assets, string chipset)
    {
        if (assets?.Precisions is null)
        {
            return [];
        }

        List<BundleAsset> result = [];
        foreach (var (precisionName, precision) in assets.Precisions)
        {
            if (precision.ChipsetAssets is null || !precision.ChipsetAssets.TryGetValue(chipset, out var runtimes))
            {
                continue;
            }

            foreach (var (runtime, asset) in runtimes)
            {
                if (!string.IsNullOrEmpty(asset.DownloadUrl))
                {
                    result.Add(new BundleAsset
                    {
                        Precision = precisionName,
                        Runtime = runtime,
                        Url = asset.DownloadUrl,
                        Qairt = asset.ToolVersions?.Qairt
                    });
                }
            }
        }

        return result;
    }

    #endregion
}


/// <summary>A concrete downloadable bundle asset for a chipset.</summary>
public sealed record BundleAsset
{
    #region Properties

    public required string Precision { get; init; }

    public required string Runtime { get; init; }

    public required string Url { get; init; }

    public string? Qairt { get; init; }

    #endregion
}
