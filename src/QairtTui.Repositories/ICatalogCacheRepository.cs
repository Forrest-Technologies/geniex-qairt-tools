namespace QairtTui.Repositories;


/// <summary>
/// Reads and writes the disk-cached Qualcomm catalog (data/catalog-cache.json).
/// </summary>
public interface ICatalogCacheRepository
{
    #region Public Methods

    Task<CatalogCache?> Load(CancellationToken cancellationToken = default);

    Task Save(CatalogCache cache, CancellationToken cancellationToken = default);

    #endregion
}
