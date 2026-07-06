namespace QairtTui.Services.Checks;


/// <summary>
/// Answers "can GenieX run this repo?" and finds GGUF alternatives / quants. Mirrors Get-Readiness,
/// Get-HfGgufQuants, and Get-GgufAlternatives.
/// </summary>
public interface IReadinessService
{
    #region Public Methods

    Task<Readiness> GetReadiness(string id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<GgufQuant>> GetGgufQuants(string id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HfModelSummary>> GetGgufAlternatives(string baseName, CancellationToken cancellationToken = default);

    #endregion
}


public sealed class ReadinessService(
    IHuggingFaceClient huggingFace,
    ISettingsAccessor settings,
    ILogger<ReadinessService> logger) : IReadinessService
{
    #region Public Methods

    public async Task<Readiness> GetReadiness(string id, CancellationToken cancellationToken = default)
    {
        var info = await huggingFace.GetModelInfo(id, withBlobs: false, cancellationToken);
        if (info is null)
        {
            logger.LogInformation("Repo {Id} not found or gated", id);
            return ReadinessEvaluator.Evaluate(id, repoFound: false, [], [], BundleAvailability.None);
        }

        var filenames = info.Siblings.Select(s => s.RFilename).ToList();
        var assets = await huggingFace.GetReleaseAssets(id, cancellationToken);
        var bundle = assets.ResolveBundle(settings.Current.Chipset);

        return ReadinessEvaluator.Evaluate(id, repoFound: true, filenames, info.Tags, bundle);
    }

    public async Task<IReadOnlyList<GgufQuant>> GetGgufQuants(string id, CancellationToken cancellationToken = default)
    {
        var info = await huggingFace.GetModelInfo(id, withBlobs: true, cancellationToken);
        if (info is null)
        {
            return [];
        }

        return GgufQuantExtractor.Extract(info.Siblings.Select(s => (s.RFilename, s.Size ?? 0)));
    }

    public Task<IReadOnlyList<HfModelSummary>> GetGgufAlternatives(string baseName, CancellationToken cancellationToken = default) =>
        huggingFace.FindGgufAlternatives(baseName, cancellationToken);

    #endregion
}
