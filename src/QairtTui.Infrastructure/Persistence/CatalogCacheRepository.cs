namespace QairtTui.Infrastructure.Persistence;


public sealed class CatalogCacheRepository(IAppPaths paths, JsonFileStore store) : ICatalogCacheRepository
{
    #region Public Methods

    public Task<CatalogCache?> Load(CancellationToken cancellationToken = default) =>
        store.Read<CatalogCache>(paths.CatalogCacheFile, cancellationToken);

    public Task Save(CatalogCache cache, CancellationToken cancellationToken = default) =>
        store.Write(paths.CatalogCacheFile, cache, cancellationToken);

    #endregion
}
