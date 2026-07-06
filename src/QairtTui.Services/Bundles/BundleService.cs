namespace QairtTui.Services.Bundles;


/// <summary>
/// Downloads Qualcomm's pre-exported NPU bundles for a model. Mirrors Get-ModelBundle.ps1: no
/// account needed, works only for qualcomm/* releases (or any repo that publishes release_assets.json).
/// </summary>
public interface IBundleService
{
    #region Public Methods

    Task<IReadOnlyList<BundleAsset>> ListAssets(string modelId, CancellationToken cancellationToken = default);

    Task<Result<string>> Download(
        string modelId,
        string? runtime = null,
        string? precision = null,
        Action<string>? onProgress = null,
        CancellationToken cancellationToken = default);

    #endregion
}


public sealed class BundleService(
    IHuggingFaceClient huggingFace,
    ISettingsAccessor settings,
    IAppPaths paths,
    IHttpClientFactory httpClientFactory,
    ILogger<BundleService> logger) : IBundleService
{
    #region Private Fields

    private const string DefaultRuntime = "geniex_qairt";
    private const string DefaultPrecision = "w4a16";

    #endregion

    #region Public Methods

    public async Task<IReadOnlyList<BundleAsset>> ListAssets(string modelId, CancellationToken cancellationToken = default)
    {
        var normalized = NormalizeId(modelId);
        var manifest = await huggingFace.GetReleaseAssets(normalized, cancellationToken);
        return manifest.ResolveAssets(settings.Current.Chipset);
    }

    public async Task<Result<string>> Download(
        string modelId,
        string? runtime = null,
        string? precision = null,
        Action<string>? onProgress = null,
        CancellationToken cancellationToken = default)
    {
        var normalized = NormalizeId(modelId);
        var chipset = settings.Current.Chipset;

        onProgress?.Invoke($"Reading release manifest for {normalized}...");
        var available = await ListAssets(normalized, cancellationToken);
        if (available.Count == 0)
        {
            return Result.Fail<string>($"No bundle for chipset '{chipset}'. This model may only offer a GGUF.");
        }

        var requestedRuntime = string.IsNullOrWhiteSpace(runtime) ? DefaultRuntime : runtime;
        var requestedPrecision = string.IsNullOrWhiteSpace(precision) ? DefaultPrecision : precision;

        var pick = available.FirstOrDefault(a =>
            a.Runtime.Equals(requestedRuntime, StringComparison.OrdinalIgnoreCase)
            && (requestedPrecision.Equals("auto", StringComparison.OrdinalIgnoreCase)
                || a.Precision.Equals(requestedPrecision, StringComparison.OrdinalIgnoreCase)));

        if (pick is null)
        {
            pick = available.FirstOrDefault(a => a.Runtime.Equals(requestedRuntime, StringComparison.OrdinalIgnoreCase));
        }

        if (pick is null)
        {
            pick = available[0];
            onProgress?.Invoke($"Requested runtime '{requestedRuntime}' not found; using '{pick.Runtime}' instead.");
        }

        var leaf = normalized.Split('/')[^1];
        var chipsetLeaf = chipset.Replace("qualcomm-", string.Empty, StringComparison.OrdinalIgnoreCase);
        var outDir = Path.Combine(paths.BundlesDirectory, $"{leaf}-{pick.Runtime}-{chipsetLeaf}");
        Directory.CreateDirectory(outDir);

        var zipPath = Path.Combine(outDir, "bundle.zip");
        onProgress?.Invoke($"Downloading {pick.Runtime} / {pick.Precision} bundle (QAIRT {pick.Qairt ?? "unknown"})...");

        try
        {
            var client = httpClientFactory.CreateClient("openai");
            client.Timeout = TimeSpan.FromMinutes(30);

            using var response = await client.GetAsync(pick.Url, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return Result.Fail<string>($"Download failed: HTTP {(int)response.StatusCode} {response.ReasonPhrase}");
            }

            await using (var fileStream = File.Create(zipPath))
            await using (var httpStream = await response.Content.ReadAsStreamAsync(cancellationToken))
            {
                await httpStream.CopyToAsync(fileStream, cancellationToken);
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or IOException or TaskCanceledException && !cancellationToken.IsCancellationRequested)
        {
            logger.LogError(ex, "Bundle download failed for {ModelId}", normalized);
            return Result.Fail<string>($"Download failed: {ex.Message}");
        }

        onProgress?.Invoke("Extracting...");
        try
        {
            System.IO.Compression.ZipFile.ExtractToDirectory(zipPath, outDir, overwriteFiles: true);
        }
        catch (Exception ex) when (ex is InvalidDataException or IOException)
        {
            logger.LogError(ex, "Bundle extraction failed for {ModelId}", normalized);
            return Result.Fail<string>($"Extraction failed: {ex.Message}");
        }
        finally
        {
            File.Delete(zipPath);
        }

        onProgress?.Invoke($"Bundle ready: {outDir}");
        return Result.Ok(outDir);
    }

    #endregion

    #region Private Methods

    private static string NormalizeId(string modelId) =>
        modelId.Contains('/', StringComparison.Ordinal) ? modelId : $"qualcomm/{modelId}";

    #endregion
}
