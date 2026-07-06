namespace QairtTui.Domain;


/// <summary>
/// Stats parsed from `geniex infer --verbose` output, used by the compute shootout.
/// </summary>
public sealed record GeniexInferStats
{
    #region Properties

    public double? DecodeTps { get; init; }

    public double? PrefillTps { get; init; }

    public int? DecodeTokens { get; init; }

    public bool HasDecode => DecodeTps is > 0;

    #endregion
}


/// <summary>
/// Parses the verbose stats GenieX prints for a one-shot inference:
/// "decode speed: N tok/s", "prompt speed: N tok/s", "decode tokens: N".
/// </summary>
public static partial class GeniexStats
{
    #region Private Fields

    [GeneratedRegex(@"(?i)decode speed:\s*([\d.]+)\s*tok/s", RegexOptions.CultureInvariant)]
    private static partial Regex DecodeSpeed();

    [GeneratedRegex(@"(?i)prompt speed:\s*([\d.]+)\s*tok/s", RegexOptions.CultureInvariant)]
    private static partial Regex PromptSpeed();

    [GeneratedRegex(@"(?i)decode tokens:\s*(\d+)", RegexOptions.CultureInvariant)]
    private static partial Regex DecodeTokens();

    #endregion

    #region Public Methods

    public static GeniexInferStats ParseVerbose(string output)
    {
        if (string.IsNullOrEmpty(output))
        {
            return new GeniexInferStats();
        }

        return new GeniexInferStats
        {
            DecodeTps = ParseDouble(DecodeSpeed().Match(output)),
            PrefillTps = ParseDouble(PromptSpeed().Match(output)),
            DecodeTokens = ParseInt(DecodeTokens().Match(output))
        };
    }

    #endregion

    #region Private Methods

    private static double? ParseDouble(Match match) =>
        match.Success ? double.Parse(match.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture) : null;

    private static int? ParseInt(Match match) =>
        match.Success ? int.Parse(match.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture) : null;

    #endregion
}
