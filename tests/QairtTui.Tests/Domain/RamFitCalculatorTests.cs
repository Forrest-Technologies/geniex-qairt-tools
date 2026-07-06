namespace QairtTui.Tests.Domain;


public class RamFitCalculatorTests
{
    #region Private Fields

    private const long Gb = 1024L * 1024L * 1024L;

    #endregion

    #region Public Methods

    [Fact]
    public void Unknown_when_size_is_zero()
    {
        var fit = RamFitCalculator.Evaluate(0, 4096, 16 * Gb, 32 * Gb);
        Assert.Equal(RamFitVerdict.Unknown, fit.Verdict);
        Assert.Equal("?", fit.Badge);
    }

    [Fact]
    public void Fits_when_plenty_of_free_ram()
    {
        var fit = RamFitCalculator.Evaluate(3 * Gb, 4096, 24 * Gb, 32 * Gb);
        Assert.Equal(RamFitVerdict.Fits, fit.Verdict);
        Assert.Equal("RAM OK", fit.Badge);
    }

    [Fact]
    public void Disk_when_model_exceeds_total_ram()
    {
        var fit = RamFitCalculator.Evaluate(40 * Gb, 4096, 8 * Gb, 32 * Gb);
        Assert.Equal(RamFitVerdict.Disk, fit.Verdict);
        Assert.Equal("ON DISK", fit.Badge);
    }

    [Fact]
    public void Tight_sits_between_fits_and_evict()
    {
        // need is just above free*0.92 but within free*1.15.
        var fit = RamFitCalculator.Evaluate(7 * Gb, 4096, 8 * Gb, 64 * Gb);
        Assert.Equal(RamFitVerdict.Tight, fit.Verdict);
    }

    [Fact]
    public void Evict_when_over_free_but_under_total()
    {
        var fit = RamFitCalculator.Evaluate(18 * Gb, 4096, 6 * Gb, 32 * Gb);
        Assert.Equal(RamFitVerdict.Evict, fit.Verdict);
        Assert.Equal("SWAPPY", fit.Badge);
    }

    #endregion
}
