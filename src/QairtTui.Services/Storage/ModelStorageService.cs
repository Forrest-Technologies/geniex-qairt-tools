namespace QairtTui.Services.Storage;


/// <summary>
/// A model directory in the local GenieX store, enumerated straight from disk (publisher\model),
/// with exact byte and file counts — the source of truth for copy/verify, independent of geniex list.
/// </summary>
public sealed record LocalModel
{
    #region Properties

    public required string Publisher { get; init; }

    public required string Name { get; init; }

    public required string Path { get; init; }

    public long Bytes { get; init; }

    public int FileCount { get; init; }

    /// <summary>The "publisher/name" id GenieX uses.</summary>
    public string ModelId => $"{Publisher}/{Name}";

    #endregion
}


/// <summary>The result of probing a shelf, always resolved within the probe timeout.</summary>
public sealed record ShelfStatus
{
    #region Properties

    public required ShelfLocation Shelf { get; init; }

    /// <summary>True when the shelf path is reachable within the timeout.</summary>
    public bool Online { get; init; }

    /// <summary>Free bytes on the shelf's volume, or null when offline / unknown.</summary>
    public long? FreeBytes { get; init; }

    #endregion
}


/// <summary>
/// Moves models between the local GenieX store and external shelves (local drives or UNC shares) to
/// reclaim disk and bring them back on demand. Every copy is verified before the source is deleted,
/// and shelf probes are strictly time-bounded so a disconnected NAS never blocks the UI.
/// </summary>
public interface IModelStorageService
{
    #region Properties

    string StoreDirectory { get; }

    #endregion

    #region Public Methods

    /// <summary>Local models on disk under the store root, largest first.</summary>
    Task<IReadOnlyList<LocalModel>> ListLocalModels(CancellationToken cancellationToken = default);

    /// <summary>Total bytes used by the local store, and free bytes on its volume.</summary>
    Task<(long UsedBytes, long FreeBytes)> GetStoreUsage(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ShelfLocation>> ListShelves(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OffloadedModel>> ListOffloaded(CancellationToken cancellationToken = default);

    /// <summary>Probes a shelf for reachability and free space within the probe timeout (never hangs).</summary>
    Task<ShelfStatus> ProbeShelf(ShelfLocation shelf, CancellationToken cancellationToken = default);

    /// <summary>Registers a shelf after validating and probing its path.</summary>
    Task<Result<ShelfLocation>> AddShelf(string path, string? name = null, CancellationToken cancellationToken = default);

    /// <summary>Removes a shelf; refuses while any model is still parked on it.</summary>
    Task<Result> RemoveShelf(string shelfId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Copies a local model to the shelf, verifies the copy, deletes the local dir, and records the
    /// entry. On cancel/failure the partial destination is removed and the local dir is left intact.
    /// </summary>
    Task<Result<OffloadedModel>> Offload(
        LocalModel model,
        ShelfLocation shelf,
        bool modelInUse,
        IProgress<(long Done, long Total, string File)>? progress = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Copies an offloaded model back into the store, verifies it, deletes the shelf copy, and removes
    /// the manifest entry. On cancel/failure the partial local dir is removed and the shelf copy stays.
    /// </summary>
    Task<Result> Onload(
        OffloadedModel entry,
        IProgress<(long Done, long Total, string File)>? progress = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Scans a shelf's geniex-shelf tree for shelf-entry.json markers and heals missing manifest
    /// entries (recovers after a lost ~/.gqt). Returns the number of entries added.
    /// </summary>
    Task<Result<int>> ImportShelf(string shelfPath, CancellationToken cancellationToken = default);

    #endregion
}


public sealed class ModelStorageService(
    IGeniexEnvironment environment,
    IModelStoreService modelStore,
    IOffloadManifestRepository manifest,
    ILogger<ModelStorageService> logger) : IModelStorageService
{
    #region Private Fields

    private const string ShelfSubdirectory = "geniex-shelf";
    private const string MarkerFileName = "shelf-entry.json";
    private const int CopyBufferBytes = 4 * 1024 * 1024;

    // Keep a little headroom on the target volume rather than filling it to the last byte.
    private const long SafetyMarginBytes = 256L * 1024 * 1024;

    private static readonly TimeSpan ProbeTimeout = TimeSpan.FromSeconds(2);

    // Marker files live on the shelf, outside ~/.gqt, so they can't use the infrastructure's GqtJson
    // without breaking layering. These options mirror it (verbatim PascalCase, indented) so the marker
    // stays human-readable and interchangeable.
    private static readonly JsonSerializerOptions MarkerJson = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    #endregion

    #region Properties

    public string StoreDirectory => environment.ModelStoreDirectory;

    #endregion

    #region Public Methods

    public Task<IReadOnlyList<LocalModel>> ListLocalModels(CancellationToken cancellationToken = default) =>
        Task.Run<IReadOnlyList<LocalModel>>(() => EnumerateLocalModels(cancellationToken), cancellationToken);

    public async Task<(long UsedBytes, long FreeBytes)> GetStoreUsage(CancellationToken cancellationToken = default)
    {
        var models = await ListLocalModels(cancellationToken);
        return (models.Sum(m => m.Bytes), GetFreeBytes(StoreDirectory) ?? 0);
    }

    public async Task<IReadOnlyList<ShelfLocation>> ListShelves(CancellationToken cancellationToken = default) =>
        (await manifest.Load(cancellationToken)).Shelves;

    public async Task<IReadOnlyList<OffloadedModel>> ListOffloaded(CancellationToken cancellationToken = default) =>
        (await manifest.Load(cancellationToken)).Offloaded;

    public async Task<ShelfStatus> ProbeShelf(ShelfLocation shelf, CancellationToken cancellationToken = default)
    {
        var online = await IsReachable(shelf.Path, cancellationToken);
        long? free = online ? await ProbeFreeBytes(shelf.Path, cancellationToken) : null;

        return new ShelfStatus { Shelf = shelf, Online = online, FreeBytes = free };
    }

    public async Task<Result<ShelfLocation>> AddShelf(string path, string? name = null, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return Result.Fail<ShelfLocation>("Enter a shelf path.");
        }

        var normalized = NormalizePath(path);
        var existing = await ListShelves(cancellationToken);
        if (existing.Any(s => PathsEqual(s.Path, normalized)))
        {
            return Result.Fail<ShelfLocation>("That path is already a shelf.");
        }

        if (!await IsReachable(normalized, cancellationToken))
        {
            return Result.Fail<ShelfLocation>(
                $"'{normalized}' is not reachable. Check the drive is connected or the share is mapped.");
        }

        var shelf = new ShelfLocation
        {
            Id = Guid.NewGuid().ToString("N"),
            Name = string.IsNullOrWhiteSpace(name) ? DeriveName(normalized) : name.Trim(),
            Path = normalized,
            AddedAt = DateTimeOffset.Now
        };

        var stored = await manifest.AddShelf(shelf, cancellationToken);
        logger.LogInformation("Added shelf {Name} at {Path}", stored.Name, stored.Path);
        return Result.Ok(stored);
    }

    public async Task<Result> RemoveShelf(string shelfId, CancellationToken cancellationToken = default)
    {
        var document = await manifest.Load(cancellationToken);
        if (document.Offloaded.Any(e => e.ShelfId == shelfId))
        {
            var count = document.Offloaded.Count(e => e.ShelfId == shelfId);
            return Result.Fail($"{count} model(s) are still parked on this shelf. Onload them first.");
        }

        await manifest.RemoveShelf(shelfId, cancellationToken);
        logger.LogInformation("Removed shelf {ShelfId}", shelfId);
        return Result.Ok();
    }

    public async Task<Result<OffloadedModel>> Offload(
        LocalModel model,
        ShelfLocation shelf,
        bool modelInUse,
        IProgress<(long Done, long Total, string File)>? progress = null,
        CancellationToken cancellationToken = default)
    {
        if (modelInUse)
        {
            return Result.Fail<OffloadedModel>(
                $"'{model.ModelId}' looks like it is in use by a running server. Stop the server first.");
        }

        var offloaded = await ListOffloaded(cancellationToken);
        if (offloaded.Any(e => e.Publisher == model.Publisher && e.Name == model.Name))
        {
            return Result.Fail<OffloadedModel>($"'{model.ModelId}' is already offloaded.");
        }

        if (!await IsReachable(shelf.Path, cancellationToken))
        {
            return Result.Fail<OffloadedModel>($"Shelf '{shelf.Name}' is offline.");
        }

        var free = GetFreeBytes(shelf.Path);
        if (free is { } bytes && bytes < model.Bytes + SafetyMarginBytes)
        {
            return Result.Fail<OffloadedModel>(
                $"Not enough space on '{shelf.Name}' ({SizeText.Humanize(bytes)} free, need {SizeText.Humanize(model.Bytes)}).");
        }

        var relativePath = Path.Combine(ShelfSubdirectory, model.Publisher, model.Name);
        var destination = Path.Combine(shelf.Path, relativePath);

        if (Directory.Exists(destination) && HasFiles(destination))
        {
            return Result.Fail<OffloadedModel>(
                $"A copy already exists at '{destination}'. Import from this shelf, or clear it first.");
        }

        var precisions = await LookupPrecisions(model.ModelId, cancellationToken);

        try
        {
            await CopyTree(model.Path, destination, model.Bytes, progress, cancellationToken);

            var verification = VerifyCopy(model.Path, destination);
            if (verification.Failed)
            {
                CleanupDirectory(destination);
                return Result.Fail<OffloadedModel>(verification.Error ?? "Verification failed.");
            }

            var entry = new OffloadedModel
            {
                Publisher = model.Publisher,
                Name = model.Name,
                ShelfId = shelf.Id,
                ShelfPath = shelf.Path,
                RelativePath = relativePath,
                Precisions = precisions,
                Bytes = model.Bytes,
                FileCount = model.FileCount,
                OffloadedAt = DateTimeOffset.Now
            };

            await WriteMarker(destination, entry, cancellationToken);

            // Source is only deleted after a fully verified copy exists on the shelf.
            DeleteTree(model.Path);

            await manifest.AddOffloaded(entry, cancellationToken);
            logger.LogInformation("Offloaded {ModelId} ({Bytes} bytes) to {Destination}",
                model.ModelId, model.Bytes, destination);
            return Result.Ok(entry);
        }
        catch (OperationCanceledException)
        {
            logger.LogInformation("Offload of {ModelId} cancelled; cleaning partial copy", model.ModelId);
            CleanupDirectory(destination);
            return Result.Fail<OffloadedModel>("Cancelled. The model was left on local disk.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Offload of {ModelId} failed", model.ModelId);
            CleanupDirectory(destination);
            return Result.Fail<OffloadedModel>($"Offload failed: {ex.Message}. The model was left on local disk.");
        }
    }

    public async Task<Result> Onload(
        OffloadedModel entry,
        IProgress<(long Done, long Total, string File)>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var source = Path.Combine(entry.ShelfPath, entry.RelativePath);
        if (!await IsReachable(entry.ShelfPath, cancellationToken) || !Directory.Exists(source))
        {
            return Result.Fail($"The shelf for '{entry.ModelId}' is offline or the copy is missing.");
        }

        var destination = Path.Combine(StoreDirectory, entry.Publisher, entry.Name);
        if (Directory.Exists(destination) && HasFiles(destination))
        {
            return Result.Fail($"'{entry.ModelId}' already exists locally.");
        }

        var free = GetFreeBytes(StoreDirectory);
        if (free is { } bytes && bytes < entry.Bytes + SafetyMarginBytes)
        {
            return Result.Fail(
                $"Not enough local disk ({SizeText.Humanize(bytes)} free, need {SizeText.Humanize(entry.Bytes)}).");
        }

        try
        {
            await CopyTree(source, destination, entry.Bytes, progress, cancellationToken, skip: MarkerFileName);

            var verification = VerifyCounts(source, destination, expectMarkerInSource: true);
            if (verification.Failed)
            {
                CleanupDirectory(destination);
                return Result.Fail(verification.Error ?? "Verification failed.");
            }

            // Shelf copy is only removed after a fully verified local copy exists.
            DeleteTree(source);
            PruneEmptyParents(entry.ShelfPath, source);

            await manifest.RemoveOffloaded(entry.Publisher, entry.Name, cancellationToken);
            logger.LogInformation("Onloaded {ModelId} back to {Destination}", entry.ModelId, destination);
            return Result.Ok();
        }
        catch (OperationCanceledException)
        {
            logger.LogInformation("Onload of {ModelId} cancelled; cleaning partial copy", entry.ModelId);
            CleanupDirectory(destination);
            return Result.Fail("Cancelled. The model was left on the shelf.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Onload of {ModelId} failed", entry.ModelId);
            CleanupDirectory(destination);
            return Result.Fail($"Onload failed: {ex.Message}. The model was left on the shelf.");
        }
    }

    public async Task<Result<int>> ImportShelf(string shelfPath, CancellationToken cancellationToken = default)
    {
        var normalized = NormalizePath(shelfPath);
        if (!await IsReachable(normalized, cancellationToken))
        {
            return Result.Fail<int>($"'{normalized}' is offline.");
        }

        var root = Path.Combine(normalized, ShelfSubdirectory);
        if (!Directory.Exists(root))
        {
            return Result.Ok(0);
        }

        // Make sure the shelf is registered so imported entries reference a real shelf.
        var shelves = await ListShelves(cancellationToken);
        var shelf = shelves.FirstOrDefault(s => PathsEqual(s.Path, normalized));
        if (shelf is null)
        {
            var added = await AddShelf(normalized, cancellationToken: cancellationToken);
            if (!added.TryGet(out shelf))
            {
                return Result.Fail<int>(added.Error ?? "Could not register the shelf.");
            }
        }

        var existing = await ListOffloaded(cancellationToken);
        var known = existing
            .Select(e => $"{e.Publisher}/{e.Name}".ToLowerInvariant())
            .ToHashSet();

        var imported = 0;
        foreach (var markerPath in EnumerateMarkers(root, cancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var marker = await ReadMarker(markerPath, cancellationToken);
            if (marker is null)
            {
                continue;
            }

            if (!known.Add($"{marker.Publisher}/{marker.Name}".ToLowerInvariant()))
            {
                continue;
            }

            var modelDirectory = Path.GetDirectoryName(markerPath)!;
            var relativePath = Path.GetRelativePath(normalized, modelDirectory);

            await manifest.AddOffloaded(new OffloadedModel
            {
                Publisher = marker.Publisher,
                Name = marker.Name,
                ShelfId = shelf.Id,
                ShelfPath = normalized,
                RelativePath = relativePath,
                Precisions = marker.Precisions,
                Bytes = marker.Bytes,
                FileCount = marker.FileCount,
                OffloadedAt = marker.OffloadedAt,
                Note = marker.Note
            }, cancellationToken);
            imported++;
        }

        logger.LogInformation("Imported {Count} offloaded entries from {Shelf}", imported, normalized);
        return Result.Ok(imported);
    }

    #endregion

    #region Private Methods

    private IReadOnlyList<LocalModel> EnumerateLocalModels(CancellationToken cancellationToken)
    {
        var storeRoot = StoreDirectory;
        if (!Directory.Exists(storeRoot))
        {
            return [];
        }

        List<LocalModel> models = [];
        foreach (var publisherDirectory in Directory.EnumerateDirectories(storeRoot))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var publisher = Path.GetFileName(publisherDirectory);

            foreach (var modelDirectory in Directory.EnumerateDirectories(publisherDirectory))
            {
                cancellationToken.ThrowIfCancellationRequested();
                var (bytes, files) = MeasureTree(modelDirectory, cancellationToken);
                if (files == 0)
                {
                    continue;
                }

                models.Add(new LocalModel
                {
                    Publisher = publisher,
                    Name = Path.GetFileName(modelDirectory),
                    Path = modelDirectory,
                    Bytes = bytes,
                    FileCount = files
                });
            }
        }

        return [.. models.OrderByDescending(m => m.Bytes)];
    }

    private static (long Bytes, int Files) MeasureTree(string directory, CancellationToken cancellationToken)
    {
        long bytes = 0;
        var files = 0;
        foreach (var file in Directory.EnumerateFiles(directory, "*", SearchOption.AllDirectories))
        {
            cancellationToken.ThrowIfCancellationRequested();
            bytes += new FileInfo(file).Length;
            files++;
        }

        return (bytes, files);
    }

    private static async Task CopyTree(
        string source,
        string destination,
        long totalBytes,
        IProgress<(long Done, long Total, string File)>? progress,
        CancellationToken cancellationToken,
        string? skip = null)
    {
        Directory.CreateDirectory(destination);
        long done = 0;

        foreach (var sourceFile in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories))
        {
            cancellationToken.ThrowIfCancellationRequested();

            var relative = Path.GetRelativePath(source, sourceFile);
            if (skip is not null && string.Equals(Path.GetFileName(sourceFile), skip, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var targetFile = Path.Combine(destination, relative);
            Directory.CreateDirectory(Path.GetDirectoryName(targetFile)!);

            done += await CopyFile(sourceFile, targetFile, relative, done, totalBytes, progress, cancellationToken);
        }

        progress?.Report((done, totalBytes, "done"));
    }

    private static async Task<long> CopyFile(
        string sourceFile,
        string targetFile,
        string label,
        long doneBefore,
        long totalBytes,
        IProgress<(long Done, long Total, string File)>? progress,
        CancellationToken cancellationToken)
    {
        await using var input = new FileStream(sourceFile, FileMode.Open, FileAccess.Read, FileShare.Read, CopyBufferBytes, FileOptions.SequentialScan);
        await using var output = new FileStream(targetFile, FileMode.Create, FileAccess.Write, FileShare.None, CopyBufferBytes, FileOptions.SequentialScan);

        var buffer = new byte[CopyBufferBytes];
        long copied = 0;
        int read;
        while ((read = await input.ReadAsync(buffer, cancellationToken)) > 0)
        {
            await output.WriteAsync(buffer.AsMemory(0, read), cancellationToken);
            copied += read;
            progress?.Report((doneBefore + copied, totalBytes, label));
        }

        return copied;
    }

    private Result VerifyCopy(string source, string destination)
    {
        var sourceFiles = Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories)
            .ToDictionary(f => Path.GetRelativePath(source, f), f => new FileInfo(f).Length, StringComparer.OrdinalIgnoreCase);

        var destinationFiles = Directory.EnumerateFiles(destination, "*", SearchOption.AllDirectories)
            .Where(f => !string.Equals(Path.GetFileName(f), MarkerFileName, StringComparison.OrdinalIgnoreCase))
            .ToDictionary(f => Path.GetRelativePath(destination, f), f => new FileInfo(f).Length, StringComparer.OrdinalIgnoreCase);

        if (sourceFiles.Count != destinationFiles.Count)
        {
            logger.LogWarning("Verify mismatch: {Source} files vs {Dest} at {Destination}",
                sourceFiles.Count, destinationFiles.Count, destination);
            return Result.Fail($"Copy verification failed: {sourceFiles.Count} files expected, {destinationFiles.Count} copied.");
        }

        foreach (var (relative, length) in sourceFiles)
        {
            if (!destinationFiles.TryGetValue(relative, out var copiedLength) || copiedLength != length)
            {
                return Result.Fail($"Copy verification failed on '{relative}'.");
            }
        }

        return Result.Ok();
    }

    private Result VerifyCounts(string source, string destination, bool expectMarkerInSource)
    {
        var sourceFiles = Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories)
            .Where(f => !expectMarkerInSource || !string.Equals(Path.GetFileName(f), MarkerFileName, StringComparison.OrdinalIgnoreCase))
            .ToDictionary(f => Path.GetRelativePath(source, f), f => new FileInfo(f).Length, StringComparer.OrdinalIgnoreCase);

        var destinationFiles = Directory.EnumerateFiles(destination, "*", SearchOption.AllDirectories)
            .ToDictionary(f => Path.GetRelativePath(destination, f), f => new FileInfo(f).Length, StringComparer.OrdinalIgnoreCase);

        if (sourceFiles.Count != destinationFiles.Count)
        {
            return Result.Fail($"Copy verification failed: {sourceFiles.Count} files expected, {destinationFiles.Count} copied.");
        }

        foreach (var (relative, length) in sourceFiles)
        {
            if (!destinationFiles.TryGetValue(relative, out var copiedLength) || copiedLength != length)
            {
                return Result.Fail($"Copy verification failed on '{relative}'.");
            }
        }

        return Result.Ok();
    }

    private async Task WriteMarker(string destination, OffloadedModel entry, CancellationToken cancellationToken)
    {
        var marker = new ShelfEntryMarker
        {
            Publisher = entry.Publisher,
            Name = entry.Name,
            Precisions = entry.Precisions,
            Bytes = entry.Bytes,
            FileCount = entry.FileCount,
            OffloadedAt = entry.OffloadedAt,
            Note = entry.Note
        };

        var path = Path.Combine(destination, MarkerFileName);
        await using var stream = File.Create(path);
        await JsonSerializer.SerializeAsync(stream, marker, MarkerJson, cancellationToken);
    }

    private async Task<ShelfEntryMarker?> ReadMarker(string markerPath, CancellationToken cancellationToken)
    {
        try
        {
            await using var stream = File.OpenRead(markerPath);
            return await JsonSerializer.DeserializeAsync<ShelfEntryMarker>(stream, MarkerJson, cancellationToken);
        }
        catch (Exception ex) when (ex is JsonException or IOException)
        {
            logger.LogWarning(ex, "Could not read shelf marker {Path}", markerPath);
            return null;
        }
    }

    private static IEnumerable<string> EnumerateMarkers(string root, CancellationToken cancellationToken)
    {
        foreach (var marker in Directory.EnumerateFiles(root, MarkerFileName, SearchOption.AllDirectories))
        {
            cancellationToken.ThrowIfCancellationRequested();
            yield return marker;
        }
    }

    private async Task<IReadOnlyList<string>> LookupPrecisions(string modelId, CancellationToken cancellationToken)
    {
        try
        {
            var models = await modelStore.GetModels(cancellationToken);
            var match = models?.FirstOrDefault(m => string.Equals(m.Name, modelId, StringComparison.OrdinalIgnoreCase));
            return match?.Precisions ?? [];
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Could not read precisions for {ModelId}; storing none", modelId);
            return [];
        }
    }

    private async Task<bool> IsReachable(string path, CancellationToken cancellationToken)
    {
        // A dead UNC path can block Directory.Exists indefinitely, so it runs under the probe timeout;
        // a timeout is treated as offline.
        return await RaceTimeout(() => Directory.Exists(path), cancellationToken) is true;
    }

    private Task<long?> ProbeFreeBytes(string path, CancellationToken cancellationToken) =>
        RaceTimeout(() => GetFreeBytes(path), cancellationToken);

    /// <summary>
    /// Runs a filesystem probe on a worker and races it against the probe timeout so a dead UNC path
    /// can never block the caller. Returns null on timeout or probe failure.
    /// </summary>
    private async Task<T?> RaceTimeout<T>(Func<T> probe, CancellationToken cancellationToken)
    {
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        var work = Task.Run(probe, linked.Token);
        var timeout = Task.Delay(ProbeTimeout, linked.Token);

        var finished = await Task.WhenAny(work, timeout);
        if (finished != work)
        {
            logger.LogWarning("Shelf probe timed out after {Timeout}s", ProbeTimeout.TotalSeconds);
            linked.Cancel();
            return default;
        }

        linked.Cancel();
        try
        {
            return await work;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            logger.LogWarning(ex, "Shelf probe failed");
            return default;
        }
    }

    private long? GetFreeBytes(string path)
    {
        try
        {
            var root = Path.GetPathRoot(Path.GetFullPath(path));
            if (string.IsNullOrEmpty(root))
            {
                return null;
            }

            return new DriveInfo(root).AvailableFreeSpace;
        }
        catch (Exception ex) when (ex is ArgumentException or IOException or UnauthorizedAccessException)
        {
            logger.LogWarning(ex, "Could not read free space for {Path}", path);
            return null;
        }
    }

    private void CleanupDirectory(string path)
    {
        try
        {
            if (Directory.Exists(path))
            {
                Directory.Delete(path, recursive: true);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            logger.LogWarning(ex, "Could not clean up partial directory {Path}", path);
        }
    }

    private static void DeleteTree(string path)
    {
        if (Directory.Exists(path))
        {
            Directory.Delete(path, recursive: true);
        }
    }

    private static void PruneEmptyParents(string shelfRoot, string leafPath)
    {
        var boundary = Path.GetFullPath(Path.Combine(shelfRoot, ShelfSubdirectory));
        var current = Path.GetDirectoryName(Path.GetFullPath(leafPath));

        while (!string.IsNullOrEmpty(current)
            && current.StartsWith(boundary, StringComparison.OrdinalIgnoreCase)
            && current.Length > boundary.Length)
        {
            try
            {
                if (Directory.Exists(current) && !Directory.EnumerateFileSystemEntries(current).Any())
                {
                    Directory.Delete(current);
                    current = Path.GetDirectoryName(current);
                }
                else
                {
                    break;
                }
            }
            catch (IOException)
            {
                break;
            }
        }
    }

    private static bool HasFiles(string path) =>
        Directory.Exists(path) && Directory.EnumerateFiles(path, "*", SearchOption.AllDirectories).Any();

    private static string NormalizePath(string path) =>
        path.Trim().TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

    private static bool PathsEqual(string a, string b) =>
        string.Equals(NormalizePath(a), NormalizePath(b), StringComparison.OrdinalIgnoreCase);

    private static string DeriveName(string path)
    {
        var leaf = Path.GetFileName(NormalizePath(path));
        return string.IsNullOrWhiteSpace(leaf) ? path : leaf;
    }

    #endregion
}
