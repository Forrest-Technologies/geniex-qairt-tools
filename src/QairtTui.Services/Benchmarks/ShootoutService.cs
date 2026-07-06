namespace QairtTui.Services.Benchmarks;


/// <summary>
/// Runs a model on every compute unit and compares decode throughput. Mirrors Invoke-ComputeShootout.
/// </summary>
public interface IShootoutService
{
    #region Public Methods

    Task<Result<IReadOnlyList<BenchmarkRecord>>> Run(
        string modelWithPrecision, Action<string>? onProgress = null, CancellationToken cancellationToken = default);

    #endregion
}


public sealed class ShootoutService(
    IGeniexRunner geniex,
    IBenchmarkRepository benchmarkRepository,
    IModelStoreService store,
    ISettingsAccessor settings,
    ILogger<ShootoutService> logger) : IShootoutService
{
    #region Private Fields

    private static readonly string[] ComputeUnits = ["npu", "hybrid", "cpu", "gpu"];
    private static readonly TimeSpan PerUnitTimeout = TimeSpan.FromSeconds(180);
    private const string ShortStoryPrompt = "Write a short story about a lighthouse keeper.";

    #endregion

    #region Public Methods

    public async Task<Result<IReadOnlyList<BenchmarkRecord>>> Run(
        string modelWithPrecision, Action<string>? onProgress = null, CancellationToken cancellationToken = default)
    {
        var sizeGb = await ResolveSizeGb(modelWithPrecision, cancellationToken);
        var nctx = settings.Current.Nctx;

        List<BenchmarkRecord> rows = [];

        foreach (var unit in ComputeUnits)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                logger.LogInformation("Shootout cancelled before running compute unit {Unit}", unit);
                break;
            }

            onProgress?.Invoke($"Running on {unit}...");

            var result = await geniex.Run(
                [
                    "infer", modelWithPrecision,
                    "-p", ShortStoryPrompt,
                    "--max-tokens", "128",
                    "-c", unit,
                    "--verbose",
                    "--skip-update"
                ],
                onProgress,
                timeout: PerUnitTimeout,
                cancellationToken: cancellationToken);

            if (result.TimedOut)
            {
                logger.LogWarning("geniex infer timed out on compute unit {Unit} after {Seconds}s", unit, PerUnitTimeout.TotalSeconds);
                onProgress?.Invoke($"{unit} timed out — skipping.");
                continue;
            }

            if (!result.Started)
            {
                logger.LogWarning("geniex infer could not run for compute unit {Unit}: {Error}", unit, result.StandardError);
                continue;
            }

            var stats = GeniexStats.ParseVerbose(result.CombinedOutput);
            if (!stats.HasDecode)
            {
                logger.LogInformation("No decode stats for compute unit {Unit}", unit);
                continue;
            }

            var record = new BenchmarkRecord
            {
                At = DateTimeOffset.Now,
                Model = modelWithPrecision,
                DecodeTps = stats.DecodeTps ?? 0,
                PrefillTps = stats.PrefillTps ?? 0,
                Tokens = stats.DecodeTokens ?? 0,
                Nctx = nctx,
                SizeGB = sizeGb,
                Compute = unit
            };

            await benchmarkRepository.Append(record, cancellationToken);
            rows.Add(record);
        }

        return rows.Count > 0
            ? Result.Ok<IReadOnlyList<BenchmarkRecord>>(rows)
            : Result.Fail<IReadOnlyList<BenchmarkRecord>>("None of the compute units produced usable results.");
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Looks up the model's on-disk size so the persisted rows carry it (used later by the RAM-fit and
    /// compute advisors). Best-effort — a store read failure just leaves size at 0.
    /// </summary>
    private async Task<double> ResolveSizeGb(string modelWithPrecision, CancellationToken cancellationToken)
    {
        try
        {
            var models = await store.GetModels(cancellationToken);
            if (models is null)
            {
                return 0;
            }

            var name = ModelIdentity.StripPrecision(modelWithPrecision);
            var match = models.FirstOrDefault(m => string.Equals(m.Name, name, StringComparison.OrdinalIgnoreCase));
            return match is { SizeBytes: > 0 } ? match.SizeBytes / (1024.0 * 1024 * 1024) : 0;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Could not resolve size for {Model}; persisting shootout rows without it", modelWithPrecision);
            return 0;
        }
    }

    #endregion
}
