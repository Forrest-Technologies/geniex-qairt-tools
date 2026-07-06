namespace QairtTui.Models;


/// <summary>
/// A place large models can be parked to reclaim local disk: a local directory (e.g. E:\ai-models)
/// or a UNC share (e.g. \\nasbox\shared\models). Shelves may be offline (a disconnected NAS), which
/// is a first-class state — probes always run with a short timeout so a dead path never hangs.
/// </summary>
public sealed record ShelfLocation
{
    #region Properties

    /// <summary>Stable id (a GUID) so entries can reference a shelf even if it is renamed.</summary>
    public required string Id { get; init; }

    /// <summary>Friendly display name (defaults to the leaf of the path when the user gives none).</summary>
    public required string Name { get; init; }

    /// <summary>Absolute local directory or UNC path the shelf lives at.</summary>
    public required string Path { get; init; }

    public DateTimeOffset AddedAt { get; init; }

    #endregion
}


/// <summary>
/// A model that has been copied out to a shelf and removed from the local GenieX store. The record
/// carries everything needed to bring it back and to verify the shelf copy is intact (byte and file
/// counts), independent of whether the shelf is currently online.
/// </summary>
public sealed record OffloadedModel
{
    #region Properties

    /// <summary>Publisher segment of the store path (the &lt;publisher&gt; directory).</summary>
    public required string Publisher { get; init; }

    /// <summary>Model segment of the store path (the &lt;model&gt; directory under the publisher).</summary>
    public required string Name { get; init; }

    /// <summary>Id of the <see cref="ShelfLocation"/> this model was offloaded to.</summary>
    public required string ShelfId { get; init; }

    /// <summary>The shelf's path captured at offload time (so the entry is self-describing).</summary>
    public required string ShelfPath { get; init; }

    /// <summary>Path of the copy relative to the shelf root (e.g. geniex-shelf\publisher\model).</summary>
    public required string RelativePath { get; init; }

    /// <summary>Precisions summary when cheaply known (from geniex list at offload time); may be empty.</summary>
    public IReadOnlyList<string> Precisions { get; init; } = [];

    public long Bytes { get; init; }

    public int FileCount { get; init; }

    public DateTimeOffset OffloadedAt { get; init; }

    public string? Note { get; init; }

    /// <summary>The "publisher/name" id used everywhere GenieX identifies a model.</summary>
    public string ModelId => $"{Publisher}/{Name}";

    #endregion
}


/// <summary>
/// The marker file (shelf-entry.json) written INTO every offloaded copy on the shelf. It makes the
/// shelf self-describing so a lost ~/.gqt can be rebuilt by scanning shelves (see ImportShelf).
/// </summary>
public sealed record ShelfEntryMarker
{
    #region Properties

    public required string Publisher { get; init; }

    public required string Name { get; init; }

    public IReadOnlyList<string> Precisions { get; init; } = [];

    public long Bytes { get; init; }

    public int FileCount { get; init; }

    public DateTimeOffset OffloadedAt { get; init; }

    public string? Note { get; init; }

    #endregion
}
