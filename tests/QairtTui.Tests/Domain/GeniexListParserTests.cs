namespace QairtTui.Tests.Domain;


public class GeniexListParserTests
{
    #region Public Methods

    [Fact]
    public void Parses_box_table_rows()
    {
        var output =
            "┌────────────────┬─────────┬───────────────┐\n" +
            "│ NAME           │ SIZE    │ PRECISIONS    │\n" +
            "├────────────────┼─────────┼───────────────┤\n" +
            "│ gemma-3-4b     │ 6.4 GiB │ Q4_0, Q4_K_M  │\n" +
            "│ Qwen3-8B       │ 29 GiB  │ Q4_0          │\n" +
            "└────────────────┴─────────┴───────────────┘\n";

        var models = GeniexListParser.Parse(output);

        Assert.NotNull(models);
        Assert.Equal(2, models.Count);
        Assert.Equal("gemma-3-4b", models[0].Name);
        Assert.Equal((long)(6.4 * 1024 * 1024 * 1024), models[0].SizeBytes);
        Assert.Equal(["Q4_0", "Q4_K_M"], models[0].Precisions);
        Assert.Equal("Qwen3-8B", models[1].Name);
    }

    [Fact]
    public void Returns_null_when_store_unreadable()
    {
        Assert.Null(GeniexListParser.Parse("GenieX is not installed"));
        Assert.Null(GeniexListParser.Parse("geniex error: something broke"));
        Assert.Null(GeniexListParser.Parse(null));
    }

    [Fact]
    public void Returns_empty_when_no_models()
    {
        var models = GeniexListParser.Parse("┌──────┐\n│ NAME │\n└──────┘\n");
        Assert.NotNull(models);
        Assert.Empty(models);
    }

    #endregion
}
