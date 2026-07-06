namespace QairtTui.Services.Catalog;


/// <summary>
/// Builds the Qualcomm-published catalog ranked for the target chipset, with a 6h disk cache.
/// Mirrors Get-Catalog (and Find-Models.ps1).
/// </summary>
public interface ICatalogService
{
    #region Public Methods

    Task<IReadOnlyList<CatalogEntry>> GetCatalog(
        bool refresh = false,
        IProgress<(int Done, int Total)>? progress = null,
        CancellationToken cancellationToken = default);

    #endregion
}


public sealed class CatalogService(
    IHuggingFaceClient huggingFace,
    ICatalogCacheRepository cache,
    ISettingsAccessor settings,
    ILogger<CatalogService> logger) : ICatalogService
{
    #region Private Fields

    private static readonly TimeSpan CacheTtl = TimeSpan.FromHours(6);
    private const int MaxConcurrentManifestReads = 6;

    #endregion

    #region Public Methods

    public async Task<IReadOnlyList<CatalogEntry>> GetCatalog(
        bool refresh = false,
        IProgress<(int Done, int Total)>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var chipset = settings.Current.Chipset;

        if (!refresh)
        {
            var cached = await cache.Load(cancellationToken);
            if (cached is not null && cached.Chipset == chipset && DateTimeOffset.Now - cached.FetchedAt < CacheTtl)
            {
                logger.LogInformation("Serving catalog from cache ({Count} rows)", cached.Rows.Count);
                return cached.Rows;
            }
        }

        var rows = await FetchCatalog(chipset, progress, cancellationToken);
        await cache.Save(new CatalogCache { FetchedAt = DateTimeOffset.Now, Chipset = chipset, Rows = rows }, cancellationToken);
        return rows;
    }

    #endregion

    #region Private Methods

    private async Task<IReadOnlyList<CatalogEntry>> FetchCatalog(
        string chipset, IProgress<(int Done, int Total)>? progress, CancellationToken cancellationToken)
    {
        var models = await huggingFace.ListQualcommLlms(100, cancellationToken);
        logger.LogInformation("Scanning {Count} Qualcomm models for chipset {Chipset}", models.Count, chipset);

        var done = 0;
        using var throttle = new SemaphoreSlim(MaxConcurrentManifestReads);
        var entries = await Task.WhenAll(models.Select(model =>
            Classify(model, chipset, throttle, () => progress?.Report((Interlocked.Increment(ref done), models.Count)), cancellationToken)));

        return CatalogClassification.Rank(entries);
    }

    private async Task<CatalogEntry> Classify(
        HfModelSummary model, string chipset, SemaphoreSlim throttle, Action reportDone, CancellationToken cancellationToken)
    {
        await throttle.WaitAsync(cancellationToken);
        try
        {
            var assets = await huggingFace.GetReleaseAssets(model.Id, cancellationToken);
            var bundle = assets.ResolveBundle(chipset);
            var (tier, best, runtimes) = CatalogClassification.Classify(bundle.HasQairt, bundle.HasGenie, bundle.HasGguf);

            return new CatalogEntry
            {
                Model = model.Id,
                // ParamBillions returns +Infinity when the size is unknown; never persist a non-finite
                // double (System.Text.Json rejects it and the whole catalog cache save would fail).
                // A null sentinel means "unknown" — it sorts last and renders as "?".
                SizeB = Finite(ModelSizing.ParamBillions(model.Id)),
                Tier = tier,
                Best = best,
                Runtimes = runtimes,
                Qairt = bundle.Qairt,
                Likes = model.Likes,
                Downloads = model.Downloads
            };
        }
        finally
        {
            reportDone();
            throttle.Release();
        }
    }

    private static double? Finite(double value) => double.IsFinite(value) ? value : null;

    #endregion
}
