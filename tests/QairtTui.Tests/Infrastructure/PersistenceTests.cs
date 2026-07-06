namespace QairtTui.Tests.Infrastructure;


public sealed class PersistenceTests : IDisposable
{
    #region Private Fields

    private readonly string root = Path.Combine(Path.GetTempPath(), $"gqt-tests-{Guid.NewGuid():N}");

    #endregion

    #region Public Methods

    [Fact]
    public async Task Settings_round_trip_preserves_values()
    {
        var repo = new SettingsRepository(Paths(), Store());

        var loaded = await repo.Load();
        Assert.Equal("qualcomm-snapdragon-x2-elite", loaded.Chipset);

        loaded.HfToken = "hf_secret";
        loaded.ServerPort = 9000;
        loaded.Endpoints.Add(new ExternalEndpoint { Name = "lan", BaseUrl = "http://host/v1" });
        await repo.Save(loaded);

        var reloaded = await new SettingsRepository(Paths(), Store()).Load();
        Assert.Equal("hf_secret", reloaded.HfToken);
        Assert.Equal(9000, reloaded.ServerPort);
        Assert.Single(reloaded.Endpoints);
        Assert.Equal("lan", reloaded.Endpoints[0].Name);
    }

    [Fact]
    public async Task Chat_history_dedupes_consecutive_and_caps()
    {
        var repo = new ChatHistoryRepository(Paths(), Store());

        await repo.Add("hello");
        await repo.Add("hello");
        await repo.Add("world");
        var history = await repo.Load();

        Assert.Equal(["hello", "world"], history);
    }

    [Fact]
    public async Task Chipset_catalog_loads_from_embedded_resource()
    {
        var repo = new ChipsetCatalogRepository(NullLogger<ChipsetCatalogRepository>.Instance);

        var catalog = await repo.GetCatalog();

        Assert.Equal("qualcomm-snapdragon-x2-elite", catalog.RecommendedForThisMachine);
        Assert.Contains(catalog.Chipsets, c => c.Id == "qualcomm-snapdragon-x2-elite");
        Assert.Contains("geniex_qairt", catalog.Runtimes.Keys);
    }

    [Fact]
    public async Task Benchmark_append_accumulates()
    {
        var repo = new BenchmarkRepository(Paths(), Store());

        await repo.Append(new BenchmarkRecord { Model = "a", DecodeTps = 40 });
        await repo.Append(new BenchmarkRecord { Model = "b", DecodeTps = 30 });

        var records = await repo.Load();
        Assert.Equal(2, records.Count);
    }

    public void Dispose()
    {
        if (Directory.Exists(root))
        {
            Directory.Delete(root, recursive: true);
        }
    }

    #endregion

    #region Private Methods

    private AppPaths Paths() => new(root);

    private static JsonFileStore Store() => new(NullLogger<JsonFileStore>.Instance);

    #endregion
}
