namespace QairtTui.Models;


/// <summary>
/// A single benchmark or compute-shootout result row (data/benchmarks.json).
/// </summary>
public sealed record BenchmarkRecord
{
    #region Properties

    public DateTimeOffset At { get; init; }

    public string Model { get; init; } = string.Empty;

    public double LoadS { get; init; }

    public double TtftS { get; init; }

    public double DecodeTps { get; init; }

    public double PrefillTps { get; init; }

    public int Tokens { get; init; }

    public int Nctx { get; init; }

    /// <summary>"server" for the endpoint path, or npu/hybrid/cpu/gpu for a shootout row.</summary>
    public string Compute { get; init; } = "server";

    public double SizeGB { get; init; }

    #endregion
}
