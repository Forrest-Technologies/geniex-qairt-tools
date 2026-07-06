using System.Text.Json;

namespace QairtTui.Tests.Domain;


public class ReadinessAndCatalogTests
{
    #region Readiness

    [Fact]
    public void Missing_when_repo_not_found()
    {
        var r = ReadinessEvaluator.Evaluate("x/y-w4a16", repoFound: false, [], [], BundleAvailability.None);
        Assert.Equal(ReadinessStatus.Missing, r.Status);
        Assert.Equal("y", r.BaseName);
    }

    [Fact]
    public void Bundle_when_chipset_has_qairt()
    {
        var bundle = new BundleAvailability { HasQairt = true, Qairt = "2.45" };
        var r = ReadinessEvaluator.Evaluate("qualcomm/Qwen3-4B", true, ["model.bin"], ["llm"], bundle);
        Assert.Equal(ReadinessStatus.Bundle, r.Status);
        Assert.Contains("geniex_qairt", r.Runtimes);
        Assert.Equal("2.45", r.Qairt);
    }

    [Fact]
    public void Gguf_when_files_have_gguf()
    {
        var r = ReadinessEvaluator.Evaluate("unsloth/Qwen3-4B-GGUF", true, ["Qwen3-4B-Q4_0.gguf"], ["gguf"], BundleAvailability.None);
        Assert.Equal(ReadinessStatus.Gguf, r.Status);
    }

    [Fact]
    public void Blocked_when_only_quantized_safetensors()
    {
        var r = ReadinessEvaluator.Evaluate("CohereLabs/North-Mini-Code-1.0-w4a16", true, ["model.safetensors"], ["compressed-tensors"], BundleAvailability.None);
        Assert.Equal(ReadinessStatus.Blocked, r.Status);
        Assert.True(r.HasSafetensors);
        Assert.Contains("compressed-tensors", r.QuantFormats);
    }

    #endregion

    #region Catalog

    [Theory]
    [InlineData(true, false, false, ReadinessTier.BestNpu, "NPU best")]
    [InlineData(false, true, false, ReadinessTier.NpuLegacy, "NPU legacy")]
    [InlineData(false, false, true, ReadinessTier.GgufOnly, "gguf only")]
    [InlineData(false, false, false, ReadinessTier.None, "none")]
    public void Classify_assigns_tier(bool qairt, bool genie, bool gguf, ReadinessTier tier, string best)
    {
        var (actualTier, actualBest, _) = CatalogClassification.Classify(qairt, genie, gguf);
        Assert.Equal(tier, actualTier);
        Assert.Equal(best, actualBest);
    }

    [Fact]
    public void Rank_orders_by_tier_then_size_then_likes()
    {
        List<CatalogEntry> entries =
        [
            new() { Model = "big-npu", Tier = ReadinessTier.BestNpu, SizeB = 8, Likes = 5 },
            new() { Model = "small-npu", Tier = ReadinessTier.BestNpu, SizeB = 4, Likes = 1 },
            new() { Model = "gguf", Tier = ReadinessTier.GgufOnly, SizeB = 1, Likes = 99 }
        ];

        var ranked = CatalogClassification.Rank(entries);

        Assert.Equal("small-npu", ranked[0].Model);
        Assert.Equal("big-npu", ranked[1].Model);
        Assert.Equal("gguf", ranked[2].Model);
    }

    [Fact]
    public void Unknown_size_sorts_last()
    {
        List<CatalogEntry> entries =
        [
            new() { Model = "unknown", Tier = ReadinessTier.BestNpu, SizeB = null, Likes = 5 },
            new() { Model = "small", Tier = ReadinessTier.BestNpu, SizeB = 4, Likes = 1 }
        ];

        var ranked = CatalogClassification.Rank(entries);

        Assert.Equal("small", ranked[0].Model);
        Assert.Equal("unknown", ranked[1].Model);
    }

    [Fact]
    public void Catalog_entry_with_unknown_size_round_trips_through_gqt_json()
    {
        // Regression: an unknown model size (previously double.PositiveInfinity) must never break the
        // catalog cache save. Sanitized to null at the CatalogService boundary, it serializes cleanly.
        var entry = new CatalogEntry { Model = "acme/nosize", SizeB = null, Tier = ReadinessTier.GgufOnly };

        var json = JsonSerializer.Serialize(entry, GqtJson.Options);
        var restored = JsonSerializer.Deserialize<CatalogEntry>(json, GqtJson.Options);

        Assert.NotNull(restored);
        Assert.Null(restored!.SizeB);
        Assert.Equal("acme/nosize", restored.Model);
    }

    [Fact]
    public void Gqt_json_tolerates_non_finite_doubles_defensively()
    {
        // Even if a non-finite value slips through (e.g. a shared file the PowerShell front end wrote),
        // the options must round-trip it as a named literal rather than throwing.
        var value = double.PositiveInfinity;

        var json = JsonSerializer.Serialize(value, GqtJson.Options);
        var restored = JsonSerializer.Deserialize<double>(json, GqtJson.Options);

        Assert.True(double.IsPositiveInfinity(restored));
    }

    #endregion
}
