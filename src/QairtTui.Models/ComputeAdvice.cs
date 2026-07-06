namespace QairtTui.Models;


/// <summary>
/// Where a compute recommendation came from.
/// </summary>
public enum ComputeAdviceSource
{
    /// <summary>The user pinned a specific unit in settings (Compute != "auto"); no analysis was done.</summary>
    Forced,

    /// <summary>Chosen from real per-model shootout measurements.</summary>
    Measured,

    /// <summary>Chosen from the quant/size heuristic because no measurements exist yet.</summary>
    Heuristic
}


/// <summary>
/// A recommendation for which GenieX compute unit to run a model on, resolved fresh whenever a model
/// is loaded under the "auto" policy. Pure data — the advisor computes it, screens render it.
/// </summary>
public sealed record ComputeAdvice
{
    #region Properties

    /// <summary>The recommended unit: npu / gpu / cpu / hybrid.</summary>
    public required string Unit { get; init; }

    /// <summary>How the recommendation was reached.</summary>
    public required ComputeAdviceSource Source { get; init; }

    /// <summary>A short human-readable justification, e.g. "measured: cpu 53 tok/s (npu 41, gpu 34, hybrid 34)".</summary>
    public required string Reason { get; init; }

    /// <summary>
    /// Measured decode throughput per compute unit (tok/s), when measurements exist. Empty for a
    /// forced or heuristic advice.
    /// </summary>
    public IReadOnlyDictionary<string, double> MeasuredTps { get; init; } = new Dictionary<string, double>();

    #endregion
}
