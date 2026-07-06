namespace QairtTui.Models;


/// <summary>
/// The persisted contents of ~/.gqt/offload.json: the shelves the user has registered and the models
/// currently parked on them. A plain container so it round-trips cleanly through JsonFileStore.
/// </summary>
public sealed record OffloadManifest
{
    #region Properties

    public IReadOnlyList<ShelfLocation> Shelves { get; init; } = [];

    public IReadOnlyList<OffloadedModel> Offloaded { get; init; } = [];

    #endregion
}
