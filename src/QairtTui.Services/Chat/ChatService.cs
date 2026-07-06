namespace QairtTui.Services.Chat;


/// <summary>
/// A streaming chat request against an OpenAI-compatible endpoint.
/// </summary>
public sealed record ChatRequest
{
    #region Properties

    public required string BaseUrl { get; init; }

    public required string Model { get; init; }

    public required IReadOnlyList<ChatMessage> Messages { get; init; }

    public required ChatOptions Options { get; init; }

    /// <summary>True for the local geniex server (changes which token/limit fields are sent).</summary>
    public bool IsLocal { get; init; }

    public string? ApiKey { get; init; }

    #endregion
}


/// <summary>
/// Streams chat completions over SSE. Mirrors Invoke-ChatStream, including the parity-critical rule
/// that the local geniex server takes max_completion_tokens (it silently ignores max_tokens) plus
/// load-time nctx/ngl/enable_think, while external endpoints take max_tokens only.
/// </summary>
public interface IChatService
{
    #region Public Methods

    Task<ChatStreamResult> Stream(ChatRequest request, Action<string> onDelta, CancellationToken cancellationToken = default);

    #endregion
}


public sealed class ChatService(IHttpClientFactory httpClientFactory, ILogger<ChatService> logger) : IChatService
{
    #region Public Methods

    public async Task<ChatStreamResult> Stream(ChatRequest request, Action<string> onDelta, CancellationToken cancellationToken = default)
    {
        var client = httpClientFactory.CreateClient("openai");
        client.Timeout = TimeSpan.FromMinutes(60);

        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, $"{request.BaseUrl}/chat/completions")
        {
            Content = new StringContent(BuildBody(request), Encoding.UTF8, "application/json")
        };

        var apiKey = TokenCleaner.Clean(request.ApiKey);
        if (!string.IsNullOrEmpty(apiKey))
        {
            httpRequest.Headers.TryAddWithoutValidation("Authorization", $"Bearer {apiKey}");
        }

        var stopwatch = Stopwatch.StartNew();
        var content = new StringBuilder();
        ChatUsage? usage = null;
        string? finishReason = null;
        double? ttftMs = null;

        try
        {
            using var response = await client.SendAsync(httpRequest, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync(cancellationToken);
                var snippet = body.Length > 300 ? body[..300] : body;
                return new ChatStreamResult { Error = $"HTTP {(int)response.StatusCode} {response.ReasonPhrase} {snippet}".Trim() };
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

                ApplyChunk(data, content, onDelta, ref usage, ref finishReason, ref ttftMs, stopwatch);
            }
        }
        catch (OperationCanceledException)
        {
            return Finish(content, usage, ttftMs, stopwatch, finishReason, cancelled: true);
        }
        catch (Exception ex) when (ex is HttpRequestException or IOException)
        {
            logger.LogWarning(ex, "Chat stream failed");
            return new ChatStreamResult { Content = content.ToString(), Error = ex.Message };
        }

        return Finish(content, usage, ttftMs, stopwatch, finishReason, cancelled: false);
    }

    #endregion

    #region Private Methods

    private static ChatStreamResult Finish(
        StringBuilder content, ChatUsage? usage, double? ttftMs, Stopwatch stopwatch, string? finishReason, bool cancelled) =>
        new()
        {
            Content = content.ToString(),
            Usage = usage,
            TtftMs = ttftMs,
            TotalMs = stopwatch.Elapsed.TotalMilliseconds,
            FinishReason = finishReason,
            Cancelled = cancelled
        };

    private void ApplyChunk(
        string data,
        StringBuilder content,
        Action<string> onDelta,
        ref ChatUsage? usage,
        ref string? finishReason,
        ref double? ttftMs,
        Stopwatch stopwatch)
    {
        try
        {
            using var document = JsonDocument.Parse(data);
            var root = document.RootElement;

            if (root.TryGetProperty("choices", out var choices) && choices.GetArrayLength() > 0)
            {
                var choice = choices[0];
                if (choice.TryGetProperty("delta", out var delta)
                    && delta.TryGetProperty("content", out var contentElement)
                    && contentElement.ValueKind == JsonValueKind.String)
                {
                    var text = contentElement.GetString() ?? string.Empty;
                    if (text.Length > 0)
                    {
                        ttftMs ??= stopwatch.Elapsed.TotalMilliseconds;
                        content.Append(text);
                        onDelta(text);
                    }
                }

                if (choice.TryGetProperty("finish_reason", out var reason) && reason.ValueKind == JsonValueKind.String)
                {
                    finishReason = reason.GetString();
                }
            }

            if (root.TryGetProperty("usage", out var usageElement) && usageElement.ValueKind == JsonValueKind.Object)
            {
                var prompt = usageElement.TryGetProperty("prompt_tokens", out var p) ? p.GetInt32() : 0;
                var completion = usageElement.TryGetProperty("completion_tokens", out var c) ? c.GetInt32() : 0;

                // The final usage chunk can report prompt_tokens=0; keep the last non-zero value.
                var keptPrompt = prompt > 0 ? prompt : usage?.PromptTokens ?? 0;
                usage = new ChatUsage { PromptTokens = keptPrompt, CompletionTokens = completion };
            }
        }
        catch (JsonException)
        {
            // Skip malformed SSE chunks rather than aborting the stream.
        }
    }

    private static string BuildBody(ChatRequest request)
    {
        var options = request.Options;
        var body = new Dictionary<string, object?>
        {
            ["model"] = request.Model,
            ["messages"] = request.Messages.Select(m => new { role = m.Role.ToString().ToLowerInvariant(), content = m.Content }),
            ["stream"] = true,
            ["stream_options"] = new { include_usage = true }
        };

        if (options.MaxTokens > 0)
        {
            body[request.IsLocal ? "max_completion_tokens" : "max_tokens"] = options.MaxTokens;
        }

        if (!string.IsNullOrWhiteSpace(options.Temperature)
            && double.TryParse(options.Temperature, System.Globalization.CultureInfo.InvariantCulture, out var temperature))
        {
            body["temperature"] = temperature;
        }

        if (request.IsLocal)
        {
            if (options.Nctx > 0)
            {
                body["nctx"] = options.Nctx;
            }

            if (options.Ngl >= 0)
            {
                body["ngl"] = options.Ngl;
            }

            body["enable_think"] = options.Think;
        }

        return JsonSerializer.Serialize(body);
    }

    #endregion
}
