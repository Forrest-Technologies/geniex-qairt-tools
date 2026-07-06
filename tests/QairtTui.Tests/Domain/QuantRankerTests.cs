namespace QairtTui.Tests.Domain;


public class QuantRankerTests
{
    #region Public Methods

    [Theory]
    [InlineData("Q4_0", 0)]
    [InlineData("q4_0", 0)]
    [InlineData("Q4_K_M", 1)]
    [InlineData("IQ4_XS", 1)]
    [InlineData("Q5_K_M", 2)]
    [InlineData("Q6_K", 3)]
    [InlineData("Q8_0", 3)]
    [InlineData("Q3_K_L", 4)]
    [InlineData("Q2_K", 5)]
    [InlineData("F16", 6)]
    [InlineData("BF16", 6)]
    [InlineData("mystery", 4)]
    public void NpuRank_orders_quants(string quant, int expected)
    {
        Assert.Equal(expected, QuantRanker.NpuRank(quant));
    }

    [Fact]
    public void Q4_0_beats_Q4_K()
    {
        Assert.True(QuantRanker.NpuRank("Q4_0") < QuantRanker.NpuRank("Q4_K_M"));
    }

    [Fact]
    public void BestNpuPrecision_prefers_q4_0_over_k_quants()
    {
        Assert.Equal("Q4_0", QuantRanker.BestNpuPrecision(["Q4_K_M", "Q4_0", "Q8_0"]));
    }

    [Fact]
    public void BestNpuPrecision_keeps_first_on_a_tie()
    {
        Assert.Equal("Q4_K_M", QuantRanker.BestNpuPrecision(["Q4_K_M", "IQ4_XS"]));
    }

    [Fact]
    public void BestNpuPrecision_is_null_for_empty()
    {
        Assert.Null(QuantRanker.BestNpuPrecision([]));
    }

    #endregion
}
