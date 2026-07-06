namespace QairtTui.Services.Benchmarks;


/// <summary>
/// Runs the endpoint benchmark against the local GenieX server. Mirrors Invoke-GqtBenchmark
/// (the endpoint path): a load probe, an 8-token warm-up, then a measured 256-token run.
/// </summary>
public interface IBenchmarkService
{
    #region Public Methods

    Task<Result<BenchmarkRecord>> RunEndpointBenchmark(
        string model, Action<string>? onProgress = null, CancellationToken cancellationToken = default);

    #endregion
}


public sealed class BenchmarkService(
    IServerService serverService,
    IModelStoreService modelStore,
    ISettingsAccessor settings,
    IBenchmarkRepository benchmarkRepository,
    IHttpClientFactory httpClientFactory,
    ILogger<BenchmarkService> logger) : IBenchmarkService
{
    #region Private Fields

    private const string EssayPrompt = "Write a detailed, flowing 400-word essay about the history of lighthouses.";

    #endregion

    #region Public Methods

    public async Task<Result<BenchmarkRecord>> RunEndpointBenchmark(
        string model, Action<string>? onProgress = null, CancellationToken cancellationToken = default)
    {
        var endpoint = serverService.GetEndpoint();
        var client = httpClientFactory.CreateClient("openai");
        client.Timeout = TimeSpan.FromMinutes(10);

        onProgress?.Invoke("Load probe...");
        var loadResult = await MeasureLoad(client, endpoint.BaseUrl, model, cancellationToken);
        if (loadResult.Failed)
        {
            return Result.Fail<BenchmarkRecord>(loadResult.Error!);
        }

        onProgress?.Invoke("Warm-up (8 tokens)...");
        var warmup = await RunCompletion(client, endpoint.BaseUrl, model, EssayPrompt, maxTokens: 8, temperature: 0.7, cancellationToken);
        if (warmup.Failed)
        {
            return Result.Fail<BenchmarkRecord>($"Warm-up failed: {warmup.Error}");
        }

        onProgress?.Invoke("Measured run (256 tokens)...");
        var measured = await RunCompletion(client, endpoint.BaseUrl, model, EssayPrompt, maxTokens: 256, temperature: 0.7, cancellationToken);
        if (measured.Failed)
        {
            return Result.Fail<BenchmarkRecord>($"Measured run failed: {measured.Error}");
        }

        var (ttftMs, promptTokens, completionTokens, decodeMs) = measured.Value;
        var decodeTps = BenchmarkMath.DecodeTps(completionTokens, decodeMs);
        var prefillTps = BenchmarkMath.PrefillTps(promptTokens, ttftMs);

        var record = new BenchmarkRecord
        {
            At = DateTimeOffset.Now,
            Model = model,
            LoadS = loadResult.Value,
            TtftS = ttftMs / 1000.0,
            DecodeTps = decodeTps,
            PrefillTps = prefillTps,
            Tokens = completionTokens,
            Nctx = settings.Current.Nctx,
            Compute = "server",
            SizeGB = await ResolveSizeGb(model, cancellationToken)
        };

        await benchmarkRepository.Append(record, cancellationToken);
        return Result.Ok(record);
    }

    #endregion

    #region Private Methods

    private async Task<Result<double>> MeasureLoad(HttpClient client, string baseUrl, string model, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            var bareBody = JsonSerializer.Serialize(new { model });
            using var bareResponse = await client.PostAsync(
                $"{baseUrl}/chat/completions", new StringContent(bareBody, Encoding.UTF8, "application/json"), cancellationToken);
            if (bareResponse.IsSuccessStatusCode)
            {
                return Result.Ok(stopwatch.Elapsed.TotalSeconds);
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException && !cancellationToken.IsCancellationRequested)
        {
            logger.LogInformation(ex, "Bare load probe failed for {Model}, falling back to a 1-token stream", model);
        }

        stopwatch.Restart();
        var fallback = await RunCompletion(client, baseUrl, model, "Hello", maxTokens: 1, temperature: null, cancellationToken);
        return fallback.Succeeded
            ? Result.Ok(stopwatch.Elapsed.TotalSeconds)
            : Result.Fail<double>($"Server did not respond to the load probe: {fallback.Error}");
    }

    private static async Task<Result<(double TtftMs, int PromptTokens, int CompletionTokens, double DecodeMs)>> RunCompletion(
        HttpClient client, string baseUrl, string model, string prompt, int maxTokens, double? temperature, CancellationToken cancellationToken)
    {
        var body = new Dictionary<string, object?>
        {
            ["model"] = model,
            ["messages"] = new[] { new { role = "user", content = prompt } },
            ["max_completion_tokens"] = maxTokens,
            ["stream"] = true,
            ["stream_options"] = new { include_usage = true }
        };

        if (temperature is { } t)
        {
            body["temperature"] = t;
        }

        using var request = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/chat/completions")
        {
            Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json")
        };

        var stopwatch = Stopwatch.StartNew();
        double? ttftMs = null;
        var promptTokens = 0;
        var completionTokens = 0;

        try
        {
            using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                var text = await response.Content.ReadAsStringAsync(cancellationToken);
                return Result.Fail<(double, int, int, double)>($"HTTP {(int)response.StatusCode} {response.ReasonPhrase} {text}".Trim());
            }

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var reader = new StreamReader(stream);

            while (await reader.ReadLineAsync(cancellationToken) is { } line)
            {
                if (!line.StartsWith("data:", StringComparison.Ordinal))
                {
                    continue;
                }

                var data = line[5..].Trim();
                if (data is "[DONE]")
                {
                    break;
                }

                try
                {
                    using var document = JsonDocument.Parse(data);
                    var root = document.RootElement;

                    if (root.TryGetProperty("choices", out var choices) && choices.GetArrayLength() > 0)
                    {
                        var choice = choices[0];
                        if (choice.TryGetProperty("delta", out var delta)
                            && delta.TryGetProperty("content", out var contentElement)
                            && contentElement.ValueKind == JsonValueKind.String
                            && contentElement.GetString() is { Length: > 0 })
                        {
                            ttftMs ??= stopwatch.Elapsed.TotalMilliseconds;
                        }
                    }

                    if (root.TryGetProperty("usage", out var usageElement) && usageElement.ValueKind == JsonValueKind.Object)
                    {
                        var p = usageElement.TryGetProperty("prompt_tokens", out var pt) ? pt.GetInt32() : 0;
                        var c = usageElement.TryGetProperty("completion_tokens", out var ct) ? ct.GetInt32() : 0;
                        promptTokens = p > 0 ? p : promptTokens;
                        completionTokens = c > 0 ? c : completionTokens;
                    }
                }
                catch (JsonException)
                {
                    // Skip malformed SSE chunks rather than aborting the run.
                }
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or IOException or TaskCanceledException && !cancellationToken.IsCancellationRequested)
        {
            return Result.Fail<(double, int, int, double)>(ex.Message);
        }

        var totalMs = stopwatch.Elapsed.TotalMilliseconds;
        var decodeMs = ttftMs is { } first ? totalMs - first : 0;
        return Result.Ok((ttftMs ?? 0, promptTokens, completionTokens, decodeMs));
    }

    private async Task<double> ResolveSizeGb(string model, CancellationToken cancellationToken)
    {
        var models = await modelStore.GetModels(cancellationToken);
        var match = models?.FirstOrDefault(m => string.Equals(m.Name, model, StringComparison.OrdinalIgnoreCase));
        return match is null ? 0 : match.SizeBytes / (1024.0 * 1024 * 1024);
    }

    #endregion
}
