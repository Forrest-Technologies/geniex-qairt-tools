namespace QairtTui.Domain;


/// <summary>
/// Parses model ids: the leaf repo name and the base name with trailing precision/quant tokens
/// stripped (used to search for a GGUF alternative of the same model).
/// </summary>
public static partial class ModelIdentity
{
    #region Private Fields

    private const string QuantTokens =
        "w4a16|w8a16|w4a8|fp8|fp16|bf16|int4|int8|awq|gptq|gguf|mlx|exl2|[0-9]+bit|nvfp4|mxfp4|qad|quantized";

    [GeneratedRegex($"(?i)[-_.]({QuantTokens})$", RegexOptions.CultureInvariant)]
    private static partial Regex TrailingQuantToken();

    #endregion

    #region Public Methods

    /// <summary>The last path segment of a repo id (e.g. "qualcomm/Qwen3-4B" => "Qwen3-4B").</summary>
    public static string Leaf(string modelId)
    {
        if (string.IsNullOrEmpty(modelId))
        {
            return string.Empty;
        }

        var slash = modelId.LastIndexOf('/');
        return slash >= 0 ? modelId[(slash + 1)..] : modelId;
    }

    /// <summary>
    /// The leaf name with all trailing precision/quant tokens removed
    /// (e.g. "North-Mini-Code-1.0-w4a16" => "North-Mini-Code-1.0").
    /// </summary>
    public static string BaseName(string modelId)
    {
        var name = Leaf(modelId);
        var regex = TrailingQuantToken();
        while (regex.IsMatch(name))
        {
            name = regex.Replace(name, string.Empty);
        }

        return name;
    }

    /// <summary>
    /// The repo id from a served id, dropping a trailing ":PRECISION" if present
    /// (e.g. "qualcomm/Qwen3-4B:Q4_0" => "qualcomm/Qwen3-4B"). The repo id never contains a colon.
    /// </summary>
    public static string StripPrecision(string servedId)
    {
        if (string.IsNullOrEmpty(servedId))
        {
            return string.Empty;
        }

        var colon = servedId.LastIndexOf(':');
        return colon >= 0 ? servedId[..colon] : servedId;
    }

    /// <summary>
    /// The precision token from a served id, or empty when absent
    /// (e.g. "qualcomm/Qwen3-4B:Q4_0" => "Q4_0").
    /// </summary>
    public static string Precision(string servedId)
    {
        if (string.IsNullOrEmpty(servedId))
        {
            return string.Empty;
        }

        var colon = servedId.LastIndexOf(':');
        return colon >= 0 && colon < servedId.Length - 1 ? servedId[(colon + 1)..] : string.Empty;
    }

    #endregion
}
