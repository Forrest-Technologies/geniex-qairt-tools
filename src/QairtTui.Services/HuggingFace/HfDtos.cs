namespace QairtTui.Services.HuggingFace;


/// <summary>Sort keys accepted by the HuggingFace models API.</summary>
public static class HfSort
{
    public const string Trending = "trendingScore";
    public const string Newest = "createdAt";
    public const string Downloads = "downloads";
}


/// <summary>A HuggingFace search/browse request.</summary>
public sealed record HfSearchQuery
{
    #region Properties

    /// <summary>Free-text query; when empty the client browses GGUF text-generation models instead.</summary>
    public string? Query { get; init; }

    public string Sort { get; init; } = HfSort.Downloads;

    public int Limit { get; init; } = 40;

    /// <summary>When true, restricts a name search to GGUF-tagged repos (browse mode always does this).</summary>
    public bool GgufOnly { get; init; }

    #endregion
}


/// <summary>A model summary as returned by the models list/search endpoints.</summary>
public sealed class HfModelSummary
{
    #region Properties

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("likes")]
    public int Likes { get; set; }

    [JsonPropertyName("downloads")]
    public int Downloads { get; set; }

    [JsonPropertyName("tags")]
    public List<string> Tags { get; set; } = [];

    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; set; }

    [JsonPropertyName("pipeline_tag")]
    public string? PipelineTag { get; set; }

    #endregion
}


/// <summary>Full model info (models/&lt;id&gt;), optionally including blob sizes.</summary>
public sealed class HfModelInfo
{
    #region Properties

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("tags")]
    public List<string> Tags { get; set; } = [];

    [JsonPropertyName("library_name")]
    public string? LibraryName { get; set; }

    [JsonPropertyName("siblings")]
    public List<HfSibling> Siblings { get; set; } = [];

    #endregion
}


public sealed class HfSibling
{
    #region Properties

    [JsonPropertyName("rfilename")]
    public string RFilename { get; set; } = string.Empty;

    [JsonPropertyName("size")]
    public long? Size { get; set; }

    #endregion
}


/// <summary>The release_assets.json manifest Qualcomm publishes per model.</summary>
public sealed class ReleaseAssets
{
    #region Properties

    [JsonPropertyName("precisions")]
    public Dictionary<string, PrecisionAssets>? Precisions { get; set; }

    #endregion
}


public sealed class PrecisionAssets
{
    #region Properties

    [JsonPropertyName("chipset_assets")]
    public Dictionary<string, Dictionary<string, RuntimeAsset>>? ChipsetAssets { get; set; }

    [JsonPropertyName("universal_assets")]
    public UniversalAssets? UniversalAssets { get; set; }

    #endregion
}


public sealed class UniversalAssets
{
    #region Properties

    [JsonPropertyName("geniex_llamacpp")]
    public RuntimeAsset? GeniexLlamacpp { get; set; }

    #endregion
}


public sealed class RuntimeAsset
{
    #region Properties

    [JsonPropertyName("download_url")]
    public string? DownloadUrl { get; set; }

    [JsonPropertyName("tool_versions")]
    public ToolVersions? ToolVersions { get; set; }

    #endregion
}


public sealed class ToolVersions
{
    #region Properties

    [JsonPropertyName("qairt")]
    public string? Qairt { get; set; }

    #endregion
}
