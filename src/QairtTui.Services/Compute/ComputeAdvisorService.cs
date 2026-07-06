namespace QairtTui.Services.Compute;


/// <summary>
/// Resolves the compute unit a model should run under, honouring the "auto" policy: when settings pin
/// a unit it is returned verbatim (Source=Forced); otherwise <see cref="ComputeAdvisor"/> is fed the
/// model's measurements and size and its recommendation is returned. Also remembers the most recent
/// resolution so cheap consumers (the header) can show it without re-querying the store.
/// </summary>
public interface IComputeAdvisorService
{
    #region Properties

    /// <summary>The most recently resolved advice, or null before the first resolution. Cheap to read.</summary>
    ComputeAdvice? LastAdvice { get; }

    #endregion

    #region Public Methods

    /// <summary>
    /// Resolves the compute advice for a served id (name:PRECISION). When settings compute is not
    /// "auto" the pinned unit is returned without touching the store or benchmarks.
    /// </summary>
    Task<ComputeAdvice> Advise(string modelWithPrecision, CancellationToken cancellationToken = default);

    #endregion
}


public sealed class ComputeAdvisorService(
    ISettingsAccessor settings,
    IBenchmarkRepository benchmarkRepository,
    IModelStoreService store,
    ILogger<ComputeAdvisorService> logger) : IComputeAdvisorService
{
    #region Private Fields

    private static readonly string[] AutoValues = ["auto", ""];

    private ComputeAdvice? lastAdvice;

    #endregion

    #region Properties

    public ComputeAdvice? LastAdvice => lastAdvice;

    #endregion

    #region Public Methods

    public async Task<ComputeAdvice> Advise(string modelWithPrecision, CancellationToken cancellationToken = default)
    {
        var configured = settings.Current.Compute;
        if (!IsAuto(configured))
        {
            var forced = new ComputeAdvice
            {
                Unit = configured.ToLowerInvariant(),
                Source = ComputeAdviceSource.Forced,
                Reason = $"pinned in settings ({configured.ToLowerInvariant()})"
            };
            lastAdvice = forced;
            return forced;
        }

        var precision = ModelIdentity.Precision(modelWithPrecision);
        var benchmarks = await benchmarkRepository.Load(cancellationToken);
        var sizeGb = await ResolveSizeGb(modelWithPrecision, cancellationToken);

        var advice = ComputeAdvisor.Advise(modelWithPrecision, precision, benchmarks, sizeGb);
        lastAdvice = advice;
        logger.LogInformation(
            "Auto compute for {Model} → {Unit} ({Source})", modelWithPrecision, advice.Unit, advice.Source);
        return advice;
    }

    #endregion

    #region Private Methods

    private static bool IsAuto(string compute) =>
        AutoValues.Contains(compute.Trim().ToLowerInvariant());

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
            logger.LogWarning(ex, "Could not resolve size for {Model}; advising without it", modelWithPrecision);
            return 0;
        }
    }

    #endregion
}
