namespace QairtTui.Tests.Domain;


public class ComputeAdvisorTests
{
    #region Private Fields

    private const string Model = "qualcomm/Qwen3-4B:Q4_0";

    #endregion

    #region Public Methods

    [Fact]
    public void Picks_argmax_decode_when_no_npu_tie()
    {
        // cpu clearly best, npu far below the 10% tie-break window.
        List<BenchmarkRecord> rows =
        [
            Row("cpu", 53),
            Row("npu", 41),
            Row("gpu", 34),
            Row("hybrid", 34)
        ];

        var advice = ComputeAdvisor.Advise(Model, "Q4_0", rows, sizeGb: 3);

        Assert.Equal("cpu", advice.Unit);
        Assert.Equal(ComputeAdviceSource.Measured, advice.Source);
        Assert.Contains("cpu 53 tok/s", advice.Reason);
        Assert.Contains("npu 41", advice.Reason);
        Assert.Equal(53, advice.MeasuredTps["cpu"]);
    }

    [Fact]
    public void Prefers_npu_on_a_power_tie_for_q4_0()
    {
        // npu within 10% of the best decode → prefer npu for power efficiency.
        List<BenchmarkRecord> rows =
        [
            Row("cpu", 50),
            Row("npu", 47),
            Row("gpu", 30)
        ];

        var advice = ComputeAdvisor.Advise(Model, "Q4_0", rows, sizeGb: 3);

        Assert.Equal("npu", advice.Unit);
        Assert.Equal(ComputeAdviceSource.Measured, advice.Source);
        Assert.Contains("npu", advice.Reason);
    }

    [Fact]
    public void Does_not_prefer_npu_tie_for_non_q4_0()
    {
        // Even though npu ties on decode, a K-quant has no NPU kernels — argmax wins instead.
        List<BenchmarkRecord> rows =
        [
            Row("cpu", 50, "some/model:Q4_K_M"),
            Row("npu", 47, "some/model:Q4_K_M"),
            Row("gpu", 30, "some/model:Q4_K_M")
        ];

        var advice = ComputeAdvisor.Advise("some/model:Q4_K_M", "Q4_K_M", rows, sizeGb: 3);

        Assert.Equal("cpu", advice.Unit);
        Assert.Equal(ComputeAdviceSource.Measured, advice.Source);
    }

    [Fact]
    public void Npu_wins_outright_stays_npu()
    {
        List<BenchmarkRecord> rows =
        [
            Row("npu", 60),
            Row("cpu", 40)
        ];

        var advice = ComputeAdvisor.Advise(Model, "Q4_0", rows, sizeGb: 3);

        Assert.Equal("npu", advice.Unit);
        Assert.Contains("npu 60 tok/s", advice.Reason);
    }

    [Fact]
    public void Ignores_server_rows_and_other_models()
    {
        List<BenchmarkRecord> rows =
        [
            Row("server", 999),                       // endpoint row — must be ignored
            Row("cpu", 20, "other/model:Q4_0"),       // wrong model — must be ignored
            Row("hybrid", 30)
        ];

        var advice = ComputeAdvisor.Advise(Model, "Q4_0", rows, sizeGb: 3);

        Assert.Equal("hybrid", advice.Unit);
        Assert.Single(advice.MeasuredTps);
        Assert.False(advice.MeasuredTps.ContainsKey("server"));
    }

    [Fact]
    public void Ignores_zero_decode_rows()
    {
        List<BenchmarkRecord> rows =
        [
            Row("cpu", 0),
            Row("npu", 41)
        ];

        var advice = ComputeAdvisor.Advise(Model, "Q4_0", rows, sizeGb: 3);

        Assert.Equal("npu", advice.Unit);
        Assert.False(advice.MeasuredTps.ContainsKey("cpu"));
    }

    [Fact]
    public void Uses_best_seen_when_a_unit_has_multiple_rows()
    {
        List<BenchmarkRecord> rows =
        [
            Row("cpu", 30),
            Row("cpu", 55),   // a later, faster run for the same unit
            Row("npu", 41)
        ];

        var advice = ComputeAdvisor.Advise(Model, "Q4_0", rows, sizeGb: 3);

        Assert.Equal("cpu", advice.Unit);
        Assert.Equal(55, advice.MeasuredTps["cpu"]);
    }

    [Fact]
    public void Heuristic_q4_0_is_hybrid_when_unmeasured()
    {
        var advice = ComputeAdvisor.Advise(Model, "Q4_0", [], sizeGb: 3);

        Assert.Equal("hybrid", advice.Unit);
        Assert.Equal(ComputeAdviceSource.Heuristic, advice.Source);
        Assert.Contains("NPU kernels", advice.Reason);
        Assert.Empty(advice.MeasuredTps);
    }

    [Fact]
    public void Heuristic_small_non_q4_0_is_cpu()
    {
        var advice = ComputeAdvisor.Advise("some/model:Q4_K_M", "Q4_K_M", [], sizeGb: 3);

        Assert.Equal("cpu", advice.Unit);
        Assert.Equal(ComputeAdviceSource.Heuristic, advice.Source);
        Assert.Contains("K-quants have no NPU kernels", advice.Reason);
    }

    [Fact]
    public void Heuristic_large_non_q4_0_is_hybrid()
    {
        var advice = ComputeAdvisor.Advise("some/model:Q6_K", "Q6_K", [], sizeGb: 12);

        Assert.Equal("hybrid", advice.Unit);
        Assert.Equal(ComputeAdviceSource.Heuristic, advice.Source);
        Assert.Contains("K-quants have no NPU kernels", advice.Reason);
    }

    [Fact]
    public void Heuristic_unknown_size_non_q4_0_defaults_to_hybrid()
    {
        // Unknown size (0) must not be treated as "small" — falls through to hybrid.
        var advice = ComputeAdvisor.Advise("some/model:Q5_K_M", "Q5_K_M", [], sizeGb: 0);

        Assert.Equal("hybrid", advice.Unit);
        Assert.Equal(ComputeAdviceSource.Heuristic, advice.Source);
    }

    #endregion

    #region Private Methods

    private static BenchmarkRecord Row(string compute, double decodeTps, string model = Model) => new()
    {
        At = DateTimeOffset.Now,
        Model = model,
        Compute = compute,
        DecodeTps = decodeTps
    };

    #endregion
}
