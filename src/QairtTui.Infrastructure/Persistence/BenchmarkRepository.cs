namespace QairtTui.Infrastructure.Persistence;


public sealed class BenchmarkRepository(IAppPaths paths, JsonFileStore store) : IBenchmarkRepository
{
    #region Private Fields

    // Serializes the load-append-save so quick successive appends (e.g. a shootout writing several
    // rows in a burst) never race and lose records.
    private readonly SemaphoreSlim gate = new(1, 1);

    #endregion

    #region Public Methods

    public async Task<IReadOnlyList<BenchmarkRecord>> Load(CancellationToken cancellationToken = default) =>
        await store.Read<List<BenchmarkRecord>>(paths.BenchmarksFile, cancellationToken) ?? [];

    public async Task Append(BenchmarkRecord record, CancellationToken cancellationToken = default)
    {
        await gate.WaitAsync(cancellationToken);
        try
        {
            var existing = await Load(cancellationToken);
            List<BenchmarkRecord> updated = [.. existing, record];
            await store.Write(paths.BenchmarksFile, updated, cancellationToken);
        }
        finally
        {
            gate.Release();
        }
    }

    public Task Save(IReadOnlyList<BenchmarkRecord> records, CancellationToken cancellationToken = default) =>
        store.Write(paths.BenchmarksFile, records, cancellationToken);

    #endregion
}
