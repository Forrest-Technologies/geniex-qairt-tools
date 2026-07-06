namespace QairtTui.Domain;


/// <summary>
/// Classifies and ranks Qualcomm catalog entries by readiness on the target chipset.
/// Mirrors the tier logic in Get-Catalog / Find-Models.
/// </summary>
public static class CatalogClassification
{
    #region Public Methods

    /// <summary>
    /// Determines the readiness tier, human label, and runtime list for a model given which
    /// asset kinds exist for the target chipset.
    /// </summary>
    public static (ReadinessTier Tier, string Best, string Runtimes) Classify(bool hasQairt, bool hasGenie, bool hasGguf)
    {
        List<string> runtimes = [];
        if (hasQairt)
        {
            runtimes.Add("geniex_qairt");
        }

        if (hasGenie)
        {
            runtimes.Add("genie");
        }

        if (hasGguf)
        {
            runtimes.Add("llamacpp");
        }

        var (tier, best) =
            hasQairt ? (ReadinessTier.BestNpu, "NPU best") :
            hasGenie ? (ReadinessTier.NpuLegacy, "NPU legacy") :
            hasGguf ? (ReadinessTier.GgufOnly, "gguf only") :
            (ReadinessTier.None, "none");

        return (tier, best, string.Join(", ", runtimes));
    }

    /// <summary>Ranks catalog entries: best tier first, then smallest model, then most liked.</summary>
    public static IReadOnlyList<CatalogEntry> Rank(IEnumerable<CatalogEntry> entries) =>
        [.. entries
            .OrderBy(e => (int)e.Tier)
            // Unknown size (null) sorts last, matching the old +Infinity sentinel.
            .ThenBy(e => e.SizeB ?? double.PositiveInfinity)
            .ThenByDescending(e => e.Likes)];

    #endregion
}
