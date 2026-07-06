namespace QairtTui.Models;


/// <summary>
/// A Qualcomm chipset entry from data/chipsets.json. Used for qai-hub-models --chipset and
/// release_assets.json chipset_assets keys.
/// </summary>
public sealed record ChipsetInfo
{
    #region Properties

    public required string Id { get; init; }

    public IReadOnlyList<string> Aka { get; init; } = [];

    public string Class { get; init; } = string.Empty;

    public string Notes { get; init; } = string.Empty;

    #endregion
}


/// <summary>
/// The static chipset/runtime/precision reference loaded from data/chipsets.json.
/// </summary>
public sealed record ChipsetCatalog
{
    #region Properties

    public string RecommendedForThisMachine { get; init; } = "qualcomm-snapdragon-x2-elite";

    public IReadOnlyList<ChipsetInfo> Chipsets { get; init; } = [];

    public IReadOnlyDictionary<string, string> Runtimes { get; init; } = new Dictionary<string, string>();

    public IReadOnlyDictionary<string, string> Precisions { get; init; } = new Dictionary<string, string>();

    #endregion
}
