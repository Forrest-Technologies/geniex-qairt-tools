namespace QairtTui.Repositories;


/// <summary>
/// Reads the static chipset/runtime/precision reference shipped in data/chipsets.json.
/// </summary>
public interface IChipsetCatalogRepository
{
    #region Public Methods

    Task<ChipsetCatalog> GetCatalog(CancellationToken cancellationToken = default);

    #endregion
}
