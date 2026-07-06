namespace QairtTui.Domain;


/// <summary>
/// Decides which GenieX compute unit (npu/gpu/cpu/hybrid) a model should run on. Pure policy with no
/// side effects so it can be unit-tested exhaustively and re-resolved on every "auto" load.
///
/// Ground truth this encodes:
/// - Only Q4_0 GGUF has real Hexagon NPU kernels; K-quants fall back to CPU kernels, so forcing "npu"
///   on a non-Q4_0 precision is pointless or slower — never recommend it.
/// - Per-model measurement is the only reliable selector (a small model can decode faster on CPU than
///   on NPU); NPU still wins prefill/power, so when it ties (within 10% of the best decode) prefer it.
/// </summary>
public static class ComputeAdvisor
{
    #region Private Fields

    /// <summary>Units the advisor is allowed to recommend, in a stable display order.</summary>
    private static readonly string[] SelectableUnits = ["npu", "hybrid", "cpu", "gpu"];

    /// <summary>NPU is preferred as a tie-break when its decode is within this fraction of the best.</summary>
    private const double NpuTieBreakMargin = 0.10;

    /// <summary>Below this size a non-Q4_0 model defaults to CPU; at or above it defaults to hybrid.</summary>
    private const double SmallModelGb = 5.0;

    private const string Npu = "npu";
    private const string Hybrid = "hybrid";
    private const string Cpu = "cpu";

    #endregion

    #region Public Methods

    /// <summary>
    /// Resolves the recommended compute unit for a model.
    /// </summary>
    /// <param name="modelWithPrecision">The served id (name:PRECISION) the measurements are keyed on.</param>
    /// <param name="precision">The GGUF precision (e.g. "Q4_0", "Q4_K_M"). Drives the NPU-kernel heuristic.</param>
    /// <param name="benchmarks">All known benchmark rows; shootout rows for this model are filtered out here.</param>
    /// <param name="sizeGb">The model's on-disk size in GB, or 0/negative when unknown.</param>
    public static ComputeAdvice Advise(
        string modelWithPrecision,
        string precision,
        IReadOnlyList<BenchmarkRecord> benchmarks,
        double sizeGb)
    {
        var measured = MeasuredByUnit(modelWithPrecision, benchmarks);
        return measured.Count > 0
            ? FromMeasurements(precision, measured)
            : FromHeuristic(precision, sizeGb);
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Collapses shootout rows for this model to the best decode tok/s seen per unit. Only real
    /// per-unit shootout rows count (Compute is a unit, not "server"), and only positive decode rates.
    /// </summary>
    private static Dictionary<string, double> MeasuredByUnit(
        string modelWithPrecision, IReadOnlyList<BenchmarkRecord> benchmarks)
    {
        Dictionary<string, double> best = [];

        foreach (var record in benchmarks)
        {
            if (record.DecodeTps <= 0
                || string.Equals(record.Compute, "server", StringComparison.OrdinalIgnoreCase)
                || !string.Equals(record.Model, modelWithPrecision, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var unit = record.Compute.ToLowerInvariant();
            if (!best.TryGetValue(unit, out var current) || record.DecodeTps > current)
            {
                best[unit] = record.DecodeTps;
            }
        }

        return best;
    }

    private static ComputeAdvice FromMeasurements(string precision, Dictionary<string, double> measured)
    {
        var bestUnit = measured.MaxBy(kvp => kvp.Value).Key;
        var bestTps = measured[bestUnit];

        // Power-efficiency tie-break: prefer NPU when it is close enough to the winner, but only if
        // its own kernels are real for this precision (Q4_0). Forcing npu on a K-quant is pointless.
        if (bestUnit != Npu
            && SupportsNpuKernels(precision)
            && measured.TryGetValue(Npu, out var npuTps)
            && npuTps >= bestTps * (1 - NpuTieBreakMargin))
        {
            return new ComputeAdvice
            {
                Unit = Npu,
                Source = ComputeAdviceSource.Measured,
                Reason = $"measured: npu {Format(npuTps)} tok/s ties {bestUnit} {Format(bestTps)} — npu for power ({DescribeMeasured(measured)})",
                MeasuredTps = measured
            };
        }

        return new ComputeAdvice
        {
            Unit = bestUnit,
            Source = ComputeAdviceSource.Measured,
            Reason = $"measured: {DescribeMeasured(measured)}",
            MeasuredTps = measured
        };
    }

    private static ComputeAdvice FromHeuristic(string precision, double sizeGb)
    {
        if (SupportsNpuKernels(precision))
        {
            return new ComputeAdvice
            {
                Unit = Hybrid,
                Source = ComputeAdviceSource.Heuristic,
                Reason = "unmeasured — hybrid default (Q4_0 has NPU kernels); calibrate for best",
                MeasuredTps = new Dictionary<string, double>()
            };
        }

        // Non-Q4_0: K-quants have no Hexagon kernels, so the NPU can't help. Small models decode
        // fastest on CPU; larger ones spread better across hybrid.
        var small = sizeGb > 0 && sizeGb < SmallModelGb;
        return new ComputeAdvice
        {
            Unit = small ? Cpu : Hybrid,
            Source = ComputeAdviceSource.Heuristic,
            Reason = small
                ? "unmeasured — cpu default (K-quants have no NPU kernels, small model); calibrate for best"
                : "unmeasured — hybrid default (K-quants have no NPU kernels); calibrate for best",
            MeasuredTps = new Dictionary<string, double>()
        };
    }

    /// <summary>True only for Q4_0, the one precision with real Hexagon NPU kernels (NpuRank == 0).</summary>
    private static bool SupportsNpuKernels(string precision) => QuantRanker.NpuRank(precision) == 0;

    /// <summary>Renders the per-unit measurements best-first, e.g. "cpu 53 tok/s (npu 41, gpu 34, hybrid 34)".</summary>
    private static string DescribeMeasured(Dictionary<string, double> measured)
    {
        var ordered = OrderForDisplay(measured);
        var head = ordered[0];
        var rest = ordered.Skip(1).Select(kvp => $"{kvp.Key} {Format(kvp.Value)}");
        var tail = rest.Any() ? $" ({string.Join(", ", rest)})" : string.Empty;
        return $"{head.Key} {Format(head.Value)} tok/s{tail}";
    }

    /// <summary>Best decode first, then remaining units in the canonical unit order for stable text.</summary>
    private static List<KeyValuePair<string, double>> OrderForDisplay(Dictionary<string, double> measured)
    {
        var bestUnit = measured.MaxBy(kvp => kvp.Value).Key;
        List<KeyValuePair<string, double>> ordered = [new(bestUnit, measured[bestUnit])];
        ordered.AddRange(SelectableUnits
            .Where(unit => unit != bestUnit && measured.ContainsKey(unit))
            .Select(unit => new KeyValuePair<string, double>(unit, measured[unit])));
        return ordered;
    }

    private static string Format(double tps) => tps.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture);

    #endregion
}
