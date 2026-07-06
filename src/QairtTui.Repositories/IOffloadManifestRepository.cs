namespace QairtTui.Repositories;


/// <summary>
/// Persists the offload manifest (~/.gqt/offload.json): the registered shelves and the models parked
/// on them. Mutators load-modify-save the whole document so callers never race a partial write.
/// </summary>
public interface IOffloadManifestRepository
{
    #region Public Methods

    /// <summary>The whole manifest; an empty (non-null) manifest when the file is absent.</summary>
    Task<OffloadManifest> Load(CancellationToken cancellationToken = default);

    Task Save(OffloadManifest manifest, CancellationToken cancellationToken = default);

    /// <summary>Adds (or, on matching id, replaces) a shelf. Returns the stored shelf.</summary>
    Task<ShelfLocation> AddShelf(ShelfLocation shelf, CancellationToken cancellationToken = default);

    /// <summary>Removes a shelf by id. No-op when it is unknown.</summary>
    Task RemoveShelf(string shelfId, CancellationToken cancellationToken = default);

    /// <summary>Records an offloaded model, replacing any existing entry for the same model id.</summary>
    Task AddOffloaded(OffloadedModel entry, CancellationToken cancellationToken = default);

    /// <summary>Removes the offloaded entry for a model id. No-op when it is unknown.</summary>
    Task RemoveOffloaded(string publisher, string name, CancellationToken cancellationToken = default);

    #endregion
}
