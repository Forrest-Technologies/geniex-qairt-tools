namespace QairtTui.Domain;


/// <summary>
/// Token-throughput math shared by the endpoint benchmark. The first decoded token overlaps
/// prefill, so decode tok/s divides (completionTokens - 1) by the post-first-token window.
/// </summary>
public static class BenchmarkMath
{
    #region Public Methods

    /// <summary>Decode tok/s = (completionTokens - 1) / decodeSeconds; 0 unless meaningfully measurable.</summary>
    public static double DecodeTps(int completionTokens, double decodeMs) =>
        completionTokens > 1 && decodeMs > 200
            ? (completionTokens - 1) / (decodeMs / 1000.0)
            : 0;

    /// <summary>Prefill tok/s = promptTokens / timeToFirstToken.</summary>
    public static double PrefillTps(int promptTokens, double ttftMs) =>
        ttftMs > 0 ? promptTokens / (ttftMs / 1000.0) : 0;

    #endregion
}
