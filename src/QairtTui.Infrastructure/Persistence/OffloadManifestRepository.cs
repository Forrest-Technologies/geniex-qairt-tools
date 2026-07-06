namespace QairtTui.Infrastructure.Persistence;


/// <summary>
/// JSON-file backing for the offload manifest (offload.json), using the shared atomic JsonFileStore
/// and GqtJson conventions so the file stays interchangeable and crash-safe like the rest of ~/.gqt.
/// </summary>
public sealed class OffloadManifestRepository(IAppPaths paths, JsonFileStore store) : IOffloadManifestRepository
{
    #region Private Fields

    // Serializes the load-modify-save mutators so concurrent shelf/offload edits never race and clobber
    // each other's changes on the single manifest document.
    private readonly SemaphoreSlim gate = new(1, 1);

    #endregion

    #region Public Methods

    public async Task<OffloadManifest> Load(CancellationToken cancellationToken = default) =>
        await store.Read<OffloadManifest>(paths.OffloadManifestFile, cancellationToken) ?? new OffloadManifest();

    public Task Save(OffloadManifest manifest, CancellationToken cancellationToken = default) =>
        store.Write(paths.OffloadManifestFile, manifest, cancellationToken);

    public async Task<ShelfLocation> AddShelf(ShelfLocation shelf, CancellationToken cancellationToken = default)
    {
        await gate.WaitAsync(cancellationToken);
        try
        {
            var manifest = await Load(cancellationToken);
            List<ShelfLocation> shelves = [.. manifest.Shelves.Where(s => s.Id != shelf.Id), shelf];
            await Save(manifest with { Shelves = shelves }, cancellationToken);
            return shelf;
        }
        finally
        {
            gate.Release();
        }
    }

    public async Task RemoveShelf(string shelfId, CancellationToken cancellationToken = default)
    {
        await gate.WaitAsync(cancellationToken);
        try
        {
            var manifest = await Load(cancellationToken);
            List<ShelfLocation> shelves = [.. manifest.Shelves.Where(s => s.Id != shelfId)];
            await Save(manifest with { Shelves = shelves }, cancellationToken);
        }
        finally
        {
            gate.Release();
        }
    }

    public async Task AddOffloaded(OffloadedModel entry, CancellationToken cancellationToken = default)
    {
        await gate.WaitAsync(cancellationToken);
        try
        {
            var manifest = await Load(cancellationToken);
            List<OffloadedModel> offloaded =
            [
                .. manifest.Offloaded.Where(e => !SameModel(e, entry.Publisher, entry.Name)),
                entry
            ];
            await Save(manifest with { Offloaded = offloaded }, cancellationToken);
        }
        finally
        {
            gate.Release();
        }
    }

    public async Task RemoveOffloaded(string publisher, string name, CancellationToken cancellationToken = default)
    {
        await gate.WaitAsync(cancellationToken);
        try
        {
            var manifest = await Load(cancellationToken);
            List<OffloadedModel> offloaded = [.. manifest.Offloaded.Where(e => !SameModel(e, publisher, name))];
            await Save(manifest with { Offloaded = offloaded }, cancellationToken);
        }
        finally
        {
            gate.Release();
        }
    }

    #endregion

    #region Private Methods

    private static bool SameModel(OffloadedModel entry, string publisher, string name) =>
        string.Equals(entry.Publisher, publisher, StringComparison.OrdinalIgnoreCase)
        && string.Equals(entry.Name, name, StringComparison.OrdinalIgnoreCase);

    #endregion
}
