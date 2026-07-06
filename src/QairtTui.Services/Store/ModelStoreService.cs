namespace QairtTui.Services.Store;


/// <summary>
/// A snapshot of the GenieX model store. <see cref="Models"/> is null when the store could not be
/// read (geniex missing/errored) versus an empty list when it is readable but empty.
/// </summary>
public sealed record ModelStoreInfo
{
    #region Properties

    public required string StorePath { get; init; }

    public IReadOnlyList<GeniexModel>? Models { get; init; }

    public long TotalBytes { get; init; }

    public long DiskFreeBytes { get; init; }

    #endregion
}


/// <summary>
/// Manages the GenieX model store: listing (via `geniex list`), sizes, and deletion.
/// Mirrors Get-GeniexModels / Get-StoreInfo / Remove-GeniexModel.
/// </summary>
public interface IModelStoreService
{
    #region Properties

    string StoreDirectory { get; }

    #endregion

    #region Public Methods

    /// <summary>Parsed models, or null when the store is unreadable.</summary>
    Task<IReadOnlyList<GeniexModel>?> GetModels(CancellationToken cancellationToken = default);

    Task<ModelStoreInfo> GetStoreInfo(CancellationToken cancellationToken = default);

    Task<Result> Remove(string name, CancellationToken cancellationToken = default);

    /// <summary>Pulls a model (optionally with a :PRECISION suffix) into the store via `geniex pull`.</summary>
    Task<Result> Pull(string modelWithPrecision, Action<string>? onOutput = null, CancellationToken cancellationToken = default);

    #endregion
}


public sealed class ModelStoreService(
    IGeniexRunner geniex,
    IGeniexEnvironment environment,
    ILogger<ModelStoreService> logger) : IModelStoreService
{
    #region Properties

    public string StoreDirectory => environment.ModelStoreDirectory;

    #endregion

    #region Public Methods

    public async Task<IReadOnlyList<GeniexModel>?> GetModels(CancellationToken cancellationToken = default)
    {
        var result = await geniex.Capture(["list", "--skip-update"], cancellationToken);
        if (!result.Started)
        {
            logger.LogWarning("geniex list could not run: {Error}", result.StandardError);
            return null;
        }

        return GeniexListParser.Parse(result.CombinedOutput);
    }

    public async Task<ModelStoreInfo> GetStoreInfo(CancellationToken cancellationToken = default)
    {
        var models = await GetModels(cancellationToken);
        return new ModelStoreInfo
        {
            StorePath = StoreDirectory,
            Models = models,
            TotalBytes = models?.Sum(m => m.SizeBytes) ?? 0,
            DiskFreeBytes = GetDiskFree(StoreDirectory)
        };
    }

    public async Task<Result> Remove(string name, CancellationToken cancellationToken = default)
    {
        var result = await geniex.Capture(["remove", name, "-y", "--skip-update"], cancellationToken);

        var remaining = await GetModels(cancellationToken);
        if (remaining is not null && remaining.Any(m => string.Equals(m.Name, name, StringComparison.OrdinalIgnoreCase)))
        {
            logger.LogWarning("Model {Name} still present after remove", name);
            return Result.Fail($"'{name}' is still in the store.\n{Tail(result.CombinedOutput)}");
        }

        return Result.Ok();
    }

    public async Task<Result> Pull(string modelWithPrecision, Action<string>? onOutput = null, CancellationToken cancellationToken = default)
    {
        var result = await geniex.Run(["pull", modelWithPrecision, "--skip-update"], onOutput, cancellationToken: cancellationToken);
        return result.Succeeded
            ? Result.Ok()
            : Result.Fail($"Pull failed (exit {result.ExitCode}).\n{Tail(result.CombinedOutput)}");
    }

    #endregion

    #region Private Methods

    private long GetDiskFree(string path)
    {
        try
        {
            var root = Path.GetPathRoot(Path.GetFullPath(path));
            if (string.IsNullOrEmpty(root))
            {
                return 0;
            }

            return new DriveInfo(root).AvailableFreeSpace;
        }
        catch (Exception ex) when (ex is ArgumentException or IOException or UnauthorizedAccessException)
        {
            logger.LogWarning(ex, "Could not read free space for {Path}", path);
            return 0;
        }
    }

    private static string Tail(string text, int lines = 8)
    {
        var all = text.Split('\n');
        return string.Join('\n', all.TakeLast(lines)).Trim();
    }

    #endregion
}
