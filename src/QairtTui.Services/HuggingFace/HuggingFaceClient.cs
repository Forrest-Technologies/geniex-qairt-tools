namespace QairtTui.Services.HuggingFace;


/// <summary>
/// Talks to the HuggingFace Hub API. Mirrors Invoke-Hf: adds a gqt-console User-Agent and a
/// Bearer token (when configured) to every request, and tolerates network/parse failures.
/// </summary>
public interface IHuggingFaceClient
{
    #region Public Methods

    Task<HfModelInfo?> GetModelInfo(string id, bool withBlobs = false, CancellationToken cancellationToken = default);

    Task<ReleaseAssets?> GetReleaseAssets(string id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HfModelSummary>> Search(HfSearchQuery query, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HfModelSummary>> ListQualcommLlms(int limit = 100, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HfModelSummary>> FindGgufAlternatives(string baseName, CancellationToken cancellationToken = default);

    /// <summary>The logged-in username, or null when there is no token or it is rejected.</summary>
    Task<string?> WhoAmI(CancellationToken cancellationToken = default);

    /// <summary>True when the Hub API is reachable (models?limit=1).</summary>
    Task<bool> Ping(CancellationToken cancellationToken = default);

    #endregion
}


public sealed class HuggingFaceClient(
    HttpClient httpClient,
    ISettingsAccessor settings,
    ILogger<HuggingFaceClient> logger) : IHuggingFaceClient
{
    #region Private Fields

    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    #endregion

    #region Public Methods

    public async Task<HfModelInfo?> GetModelInfo(string id, bool withBlobs = false, CancellationToken cancellationToken = default)
    {
        var escaped = EscapeModelId(id);
        var url = withBlobs ? $"/api/models/{escaped}?blobs=true" : $"/api/models/{escaped}";
        return await GetJson<HfModelInfo>(url, cancellationToken);
    }

    public async Task<ReleaseAssets?> GetReleaseAssets(string id, CancellationToken cancellationToken = default) =>
        await GetJson<ReleaseAssets>($"/{EscapeModelId(id)}/resolve/main/release_assets.json", cancellationToken);

    public async Task<IReadOnlyList<HfModelSummary>> Search(HfSearchQuery query, CancellationToken cancellationToken = default)
    {
        var url = $"/api/models?limit={query.Limit}&direction=-1&sort={query.Sort}";
        url += string.IsNullOrWhiteSpace(query.Query)
            ? "&filter=gguf&pipeline_tag=text-generation"
            : $"&search={Uri.EscapeDataString(query.Query)}{(query.GgufOnly ? "&filter=gguf" : string.Empty)}";

        return await GetJson<List<HfModelSummary>>(url, cancellationToken) ?? [];
    }

    public async Task<IReadOnlyList<HfModelSummary>> ListQualcommLlms(int limit = 100, CancellationToken cancellationToken = default) =>
        await GetJson<List<HfModelSummary>>($"/api/models?author=qualcomm&filter=llm&limit={limit}", cancellationToken) ?? [];

    public async Task<IReadOnlyList<HfModelSummary>> FindGgufAlternatives(string baseName, CancellationToken cancellationToken = default)
    {
        var hits = await GetJson<List<HfModelSummary>>(
            $"/api/models?search={Uri.EscapeDataString(baseName)}&limit=50", cancellationToken) ?? [];

        return [.. hits
            .Where(m => m.Tags.Contains("gguf") || m.Id.Contains("gguf", StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(m => m.Downloads)
            .Take(10)];
    }

    public async Task<string?> WhoAmI(CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(TokenCleaner.Clean(settings.Current.HfToken)))
        {
            return null;
        }

        try
        {
            using var response = await Send(HttpMethod.Get, "/api/whoami-v2", cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var payload = await response.Content.ReadFromJsonAsync<JsonElement>(JsonOptions, cancellationToken);
            return payload.TryGetProperty("name", out var name) ? name.GetString() : null;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException && !cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning(ex, "whoami-v2 failed");
            return null;
        }
    }

    public async Task<bool> Ping(CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await Send(HttpMethod.Get, "/api/models?limit=1", cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException && !cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning(ex, "HuggingFace ping failed");
            return false;
        }
    }

    #endregion

    #region Private Methods

    private async Task<T?> GetJson<T>(string url, CancellationToken cancellationToken)
        where T : class
    {
        try
        {
            using var response = await Send(HttpMethod.Get, url, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content.ReadFromJsonAsync<T>(JsonOptions, cancellationToken);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException && !cancellationToken.IsCancellationRequested)
        {
            // A genuine failure (unreachable / not found / bad payload). User cancellation is excluded
            // by the filter above so a cancelled request surfaces as OperationCanceled rather than
            // masquerading as "not found".
            logger.LogWarning(ex, "GET {Url} failed", url);
            return null;
        }
    }

    private async Task<HttpResponseMessage> Send(HttpMethod method, string url, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(method, url);

        var token = TokenCleaner.Clean(settings.Current.HfToken);
        if (!string.IsNullOrEmpty(token))
        {
            request.Headers.TryAddWithoutValidation("Authorization", $"Bearer {token}");
        }

        // These are all GET requests with no body, so the request message can be disposed as soon as
        // the response headers are read; the caller still owns and disposes the response.
        return await httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
    }

    /// <summary>
    /// Escapes a user-supplied "org/name" model id for safe use in a URL path: each segment is
    /// percent-escaped, but the '/' separators between segments are preserved so the path stays valid.
    /// </summary>
    private static string EscapeModelId(string id) =>
        string.Join('/', id.Split('/').Select(Uri.EscapeDataString));

    #endregion
}
