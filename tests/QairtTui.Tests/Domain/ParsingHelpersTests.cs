namespace QairtTui.Tests.Domain;


public class ParsingHelpersTests
{
    #region GGUF quant extraction

    [Fact]
    public void Extract_groups_multipart_and_sums_sizes()
    {
        (string, long)[] files =
        [
            ("Qwen3-8B-Q4_0-00001-of-00002.gguf", 100),
            ("Qwen3-8B-Q4_0-00002-of-00002.gguf", 50),
            ("Qwen3-8B-Q8_0.gguf", 400),
            ("Qwen3-8B.imatrix.gguf", 999),
            ("README.md", 10)
        ];

        var quants = GgufQuantExtractor.Extract(files);

        Assert.Equal(2, quants.Count);
        var q40 = quants.Single(q => q.Quant == "Q4_0");
        Assert.Equal(150, q40.SizeBytes);
        Assert.Equal(2, q40.Files);
        Assert.DoesNotContain(quants, q => q.Quant.Contains("IMATRIX", StringComparison.OrdinalIgnoreCase));
    }

    #endregion

    #region geniex verbose stats

    [Fact]
    public void ParseVerbose_reads_speeds_and_tokens()
    {
        var output = "prompt speed: 120.5 tok/s\ndecode speed: 41.2 tok/s\ndecode tokens: 128\n";
        var stats = GeniexStats.ParseVerbose(output);

        Assert.Equal(41.2, stats.DecodeTps);
        Assert.Equal(120.5, stats.PrefillTps);
        Assert.Equal(128, stats.DecodeTokens);
        Assert.True(stats.HasDecode);
    }

    [Fact]
    public void ParseVerbose_handles_missing_stats()
    {
        var stats = GeniexStats.ParseVerbose("no numbers here");
        Assert.Null(stats.DecodeTps);
        Assert.False(stats.HasDecode);
    }

    #endregion

    #region Benchmark math

    [Fact]
    public void DecodeTps_excludes_first_token()
    {
        // 129 tokens over 3200ms => 128 / 3.2 = 40 tok/s
        Assert.Equal(40, BenchmarkMath.DecodeTps(129, 3200), 3);
    }

    [Fact]
    public void DecodeTps_zero_when_too_few_tokens()
    {
        Assert.Equal(0, BenchmarkMath.DecodeTps(1, 5000));
    }

    #endregion

    #region Token cleaning

    [Theory]
    [InlineData("hf_abcDEF123", "hf_abcDEF123")]
    [InlineData("hf_abc\r\n", "hf_abc")]
    [InlineData("﻿hf_token", "hf_token")]
    public void Clean_strips_non_printable_ascii(string input, string expected)
    {
        Assert.Equal(expected, TokenCleaner.Clean(input));
    }

    #endregion

    #region Approx size

    [Fact]
    public void ApproxSize_scales_with_params()
    {
        Assert.Equal(4 * 0.62, ApproxSize.FromName("Qwen3-4B")!.Value, 3);
        Assert.Null(ApproxSize.FromName("mystery-model"));
    }

    #endregion
}
