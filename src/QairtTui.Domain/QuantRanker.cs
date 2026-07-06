namespace QairtTui.Domain;


/// <summary>
/// Ranks GGUF quantization types by how well they use the Hexagon NPU (lower is better).
/// Only Q4_0 has real Hexagon kernels; K-quants fall back to CPU. Mirrors Get-QuantNpuRank.
/// </summary>
public static class QuantRanker
{
    #region Public Methods

    /// <summary>Lower is a better NPU fit. Q4_0 is best (0); float types are worst (6).</summary>
    public static int NpuRank(string quant)
    {
        if (string.IsNullOrWhiteSpace(quant))
        {
            return 4;
        }

        var q = quant.ToUpperInvariant();

        if (q.Contains("Q4_0"))
        {
            return 0;
        }

        if (q.Contains("Q4_K") || q.Contains("IQ4") || q.Contains("Q4_1") || q.Contains("Q4"))
        {
            return 1;
        }

        if (q.Contains("Q5"))
        {
            return 2;
        }

        if (q.Contains("Q6") || q.Contains("Q8_0"))
        {
            return 3;
        }

        if (q.Contains("Q3") || q.Contains("IQ3"))
        {
            return 4;
        }

        if (q.Contains("Q2") || q.Contains("IQ2") || q.Contains("IQ1"))
        {
            return 5;
        }

        if (q.Contains("F16") || q.Contains("BF16") || q.Contains("F32"))
        {
            return 6;
        }

        return 4;
    }

    /// <summary>
    /// Picks the NPU-best precision from a model's available quants (lowest <see cref="NpuRank"/>),
    /// so a served id targets the quant most likely to have real Hexagon kernels. Ties keep the first
    /// listed. Returns null for an empty list.
    /// </summary>
    public static string? BestNpuPrecision(IReadOnlyList<string> precisions)
    {
        if (precisions is not { Count: > 0 })
        {
            return null;
        }

        var best = precisions[0];
        var bestRank = NpuRank(best);

        foreach (var precision in precisions.Skip(1))
        {
            var rank = NpuRank(precision);
            if (rank < bestRank)
            {
                best = precision;
                bestRank = rank;
            }
        }

        return best;
    }

    #endregion
}
