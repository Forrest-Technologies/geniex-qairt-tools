namespace QairtTui.Domain;


/// <summary>
/// Estimates whether a model fits in RAM. Mirrors the PowerShell Get-RamFit thresholds exactly
/// so the badge shown before a download matches what the user saw in the original console.
/// </summary>
public static class RamFitCalculator
{
    #region Private Fields

    private const long Megabyte = 1024L * 1024L;
    private const int DefaultNctx = 4096;

    #endregion

    #region Public Methods

    /// <summary>
    /// Evaluates the RAM fit for a model. Pass 0 (or negative) for unknown size/total to get an
    /// "unknown" verdict. All byte inputs are physical bytes.
    /// </summary>
    public static RamFit Evaluate(long sizeBytes, int nctx, long freeBytes, long totalBytes)
    {
        if (sizeBytes <= 0 || totalBytes <= 0)
        {
            return new RamFit { Verdict = RamFitVerdict.Unknown, Badge = "?", Detail = string.Empty };
        }

        var effectiveNctx = nctx > 0 ? nctx : DefaultNctx;
        var overhead = Math.Max(768L * Megabyte, (long)(sizeBytes * 0.08)) + (long)((double)effectiveNctx / DefaultNctx * 512 * Megabyte);
        var need = sizeBytes + overhead;

        if (need <= freeBytes * 0.92)
        {
            return new RamFit { Verdict = RamFitVerdict.Fits, Badge = "RAM OK", Detail = "fits in free RAM" };
        }

        if (need <= freeBytes * 1.15)
        {
            return new RamFit { Verdict = RamFitVerdict.Tight, Badge = "TIGHT", Detail = "close other apps" };
        }

        if (need <= totalBytes * 0.9)
        {
            return new RamFit { Verdict = RamFitVerdict.Evict, Badge = "SWAPPY", Detail = "Windows will page other apps out" };
        }

        return new RamFit { Verdict = RamFitVerdict.Disk, Badge = "ON DISK", Detail = "will stream from disk, SLOW" };
    }

    #endregion
}
