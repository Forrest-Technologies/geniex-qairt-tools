using QairtTui.Services;
using QairtTui.Services.Store;
using QairtTui.Services.Storage;

namespace QairtTui.Tests.Services;


/// <summary>
/// Exercises the offload/onload shelf service against real temp directories: round-trip byte
/// preservation, safe cleanup on cancel, refusal rules, offline-probe timeouts, and shelf import.
/// </summary>
public sealed class ModelStorageServiceTests : IDisposable
{
    #region Private Fields

    private readonly string root = Path.Combine(Path.GetTempPath(), $"gqt-shelf-{Guid.NewGuid():N}");
    private readonly string storeDirectory;
    private readonly string shelfDirectory;
    private readonly string gqtHome;

    #endregion

    #region Constructors

    public ModelStorageServiceTests()
    {
        storeDirectory = Path.Combine(root, "store");
        shelfDirectory = Path.Combine(root, "shelf");
        gqtHome = Path.Combine(root, "gqt");
        Directory.CreateDirectory(storeDirectory);
        Directory.CreateDirectory(shelfDirectory);
    }

    #endregion

    #region Public Methods

    [Fact]
    public async Task Offload_then_onload_round_trip_preserves_bytes()
    {
        var service = CreateService();
        var (publisher, name) = ("qualcomm", "Qwen3-4B");
        var expected = SeedModel(publisher, name,
            ("weights.bin", 2_000_000),
            ("tokenizer.json", 4_096),
            ("config/config.json", 512));

        var shelf = (await service.AddShelf(shelfDirectory)).Value!;
        var model = (await service.ListLocalModels()).Single();

        var offload = await service.Offload(model, shelf, modelInUse: false);
        Assert.True(offload.Succeeded, offload.Error);

        // Local copy is gone; shelf copy plus marker exists.
        Assert.False(Directory.Exists(Path.Combine(storeDirectory, publisher, name)));
        var entry = (await service.ListOffloaded()).Single();
        Assert.Equal(expected.Bytes, entry.Bytes);
        Assert.Equal(expected.Files, entry.FileCount);
        Assert.True(File.Exists(Path.Combine(shelf.Path, entry.RelativePath, "shelf-entry.json")));

        var onload = await service.Onload(entry);
        Assert.True(onload.Succeeded, onload.Error);

        // Back on local disk with identical bytes; shelf copy removed; manifest cleared.
        Assert.Empty(await service.ListOffloaded());
        Assert.False(Directory.Exists(Path.Combine(shelf.Path, entry.RelativePath)));

        var restored = (await service.ListLocalModels()).Single();
        Assert.Equal(expected.Bytes, restored.Bytes);
        Assert.Equal(expected.Files, restored.FileCount);
        Assert.Equal(new byte[2_000_000].Length,
            new FileInfo(Path.Combine(restored.Path, "weights.bin")).Length);
    }

    [Fact]
    public async Task Offload_cancel_removes_partial_destination_and_keeps_source()
    {
        var service = CreateService();
        SeedModel("acme", "big", ("a.bin", 1_000_000), ("b.bin", 1_000_000));

        var shelf = (await service.AddShelf(shelfDirectory)).Value!;
        var model = (await service.ListLocalModels()).Single();

        using var cts = new CancellationTokenSource();
        // Cancel as soon as the first bytes are reported.
        var progress = new Progress<(long Done, long Total, string File)>(_ => cts.Cancel());

        var result = await service.Offload(model, shelf, modelInUse: false, progress, cts.Token);

        Assert.True(result.Failed);
        // Source is intact.
        Assert.True(Directory.Exists(model.Path));
        Assert.Equal(2, Directory.GetFiles(model.Path).Length);
        // Partial destination was cleaned up and nothing was recorded.
        Assert.False(Directory.Exists(Path.Combine(shelf.Path, "geniex-shelf", "acme", "big")));
        Assert.Empty(await service.ListOffloaded());
    }

    [Fact]
    public async Task Offload_refuses_when_model_in_use()
    {
        var service = CreateService();
        SeedModel("acme", "served", ("w.bin", 10_000));
        var shelf = (await service.AddShelf(shelfDirectory)).Value!;
        var model = (await service.ListLocalModels()).Single();

        var result = await service.Offload(model, shelf, modelInUse: true);

        Assert.True(result.Failed);
        Assert.Contains("in use", result.Error);
        Assert.True(Directory.Exists(model.Path));
    }

    [Fact]
    public async Task Offload_refuses_when_already_offloaded()
    {
        var service = CreateService();
        SeedModel("acme", "twice", ("w.bin", 10_000));
        var shelf = (await service.AddShelf(shelfDirectory)).Value!;
        var model = (await service.ListLocalModels()).Single();

        var first = await service.Offload(model, shelf, modelInUse: false);
        Assert.True(first.Succeeded, first.Error);

        // Re-seed locally and try again while the manifest still records it as offloaded.
        SeedModel("acme", "twice", ("w.bin", 10_000));
        var reseeded = (await service.ListLocalModels()).Single();
        var second = await service.Offload(reseeded, shelf, modelInUse: false);

        Assert.True(second.Failed);
        Assert.Contains("already offloaded", second.Error);
    }

    [Fact]
    public async Task RemoveShelf_refuses_while_models_are_parked()
    {
        var service = CreateService();
        SeedModel("acme", "parked", ("w.bin", 10_000));
        var shelf = (await service.AddShelf(shelfDirectory)).Value!;
        var model = (await service.ListLocalModels()).Single();
        await service.Offload(model, shelf, modelInUse: false);

        var result = await service.RemoveShelf(shelf.Id);

        Assert.True(result.Failed);
        Assert.Single(await service.ListShelves());
    }

    [Fact(Timeout = 15_000)]
    public async Task Probe_of_offline_unc_path_times_out_fast()
    {
        var service = CreateService();
        // A non-routable UNC host: reachable within the ~2s probe timeout must resolve to offline.
        var shelf = new ShelfLocation
        {
            Id = "offline",
            Name = "nas",
            Path = @"\\gqt-nonexistent-host-9f3a\share\models",
            AddedAt = DateTimeOffset.Now
        };

        var started = System.Diagnostics.Stopwatch.StartNew();
        var status = await service.ProbeShelf(shelf);
        started.Stop();

        Assert.False(status.Online);
        Assert.Null(status.FreeBytes);
        // The 2s probe timeout must bound the wait well under the test's own timeout.
        Assert.True(started.Elapsed < TimeSpan.FromSeconds(10),
            $"Probe took {started.Elapsed.TotalSeconds:0.#}s; it must respect its short timeout.");
    }

    [Fact]
    public async Task ImportShelf_heals_missing_manifest_entries()
    {
        var service = CreateService();
        SeedModel("acme", "recover", ("w.bin", 50_000), ("t.json", 200));
        var shelf = (await service.AddShelf(shelfDirectory)).Value!;
        var model = (await service.ListLocalModels()).Single();
        var offload = await service.Offload(model, shelf, modelInUse: false);
        Assert.True(offload.Succeeded, offload.Error);

        // Simulate a lost ~/.gqt: wipe the manifest but leave the shelf copy + marker intact.
        var freshManifest = new OffloadManifestRepository(new AppPaths(gqtHome), Store());
        await freshManifest.Save(new OffloadManifest());
        Assert.Empty(await service.ListOffloaded());

        var imported = await service.ImportShelf(shelfDirectory);

        Assert.True(imported.Succeeded, imported.Error);
        Assert.Equal(1, imported.Value);
        var healed = (await service.ListOffloaded()).Single();
        Assert.Equal("acme", healed.Publisher);
        Assert.Equal("recover", healed.Name);
        Assert.Equal(offload.Value!.Bytes, healed.Bytes);
    }

    [Fact]
    public async Task ListLocalModels_sorts_by_size_descending()
    {
        var service = CreateService();
        SeedModel("pub", "small", ("s.bin", 1_000));
        SeedModel("pub", "large", ("l.bin", 9_000_000));
        SeedModel("pub", "medium", ("m.bin", 500_000));

        var models = await service.ListLocalModels();

        Assert.Equal(["large", "medium", "small"], models.Select(m => m.Name));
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

    private ModelStorageService CreateService()
    {
        var environment = new FakeGeniexEnvironment(storeDirectory);
        var modelStore = new FakeModelStore();
        var repository = new OffloadManifestRepository(new AppPaths(gqtHome), Store());
        return new ModelStorageService(environment, modelStore, repository,
            NullLogger<ModelStorageService>.Instance);
    }

    private (long Bytes, int Files) SeedModel(string publisher, string name, params (string Relative, int Bytes)[] files)
    {
        var directory = Path.Combine(storeDirectory, publisher, name);
        Directory.CreateDirectory(directory);

        long total = 0;
        foreach (var (relative, bytes) in files)
        {
            var path = Path.Combine(directory, relative);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllBytes(path, new byte[bytes]);
            total += bytes;
        }

        return (total, files.Length);
    }

    private static JsonFileStore Store() => new(NullLogger<JsonFileStore>.Instance);

    #endregion

    #region Nested Types

    private sealed class FakeGeniexEnvironment(string storeDirectory) : IGeniexEnvironment
    {
        public bool IsGeniexAvailable => false;

        public bool IsPythonAvailable => false;

        public string ModelStoreDirectory => storeDirectory;

        public IReadOnlyList<string>? BuildInvocation(IReadOnlyList<string> geniexArgs) => null;
    }

    private sealed class FakeModelStore : IModelStoreService
    {
        public string StoreDirectory => string.Empty;

        public Task<IReadOnlyList<GeniexModel>?> GetModels(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<GeniexModel>?>([]);

        public Task<ModelStoreInfo> GetStoreInfo(CancellationToken cancellationToken = default) =>
            Task.FromResult(new ModelStoreInfo { StorePath = string.Empty });

        public Task<Result> Remove(string name, CancellationToken cancellationToken = default) =>
            Task.FromResult(Result.Ok());

        public Task<Result> Pull(string modelWithPrecision, Action<string>? onOutput = null, CancellationToken cancellationToken = default) =>
            Task.FromResult(Result.Ok());
    }

    #endregion
}
