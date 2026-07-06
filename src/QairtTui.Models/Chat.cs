namespace QairtTui.Models;


/// <summary>
/// The role of a chat message in an OpenAI-style conversation.
/// </summary>
public enum ChatRole
{
    System,
    User,
    Assistant
}


/// <summary>
/// A single chat message. Only role + content are sent over the wire.
/// </summary>
public sealed record ChatMessage
{
    #region Properties

    public required ChatRole Role { get; init; }

    public required string Content { get; init; }

    #endregion
}


/// <summary>
/// Per-conversation inference options seeded from settings and adjustable via slash commands.
/// </summary>
public sealed class ChatOptions
{
    #region Properties

    /// <summary>0 = endpoint default.</summary>
    public int MaxTokens { get; set; }

    /// <summary>Empty = endpoint default.</summary>
    public string Temperature { get; set; } = string.Empty;

    /// <summary>Load-time context window (local only); 0 = default.</summary>
    public int Nctx { get; set; }

    /// <summary>GPU layers (local only); -1 = unset.</summary>
    public int Ngl { get; set; } = -1;

    public bool Think { get; set; } = true;

    #endregion
}


/// <summary>
/// Token usage reported by the server in the final SSE chunk.
/// </summary>
public sealed record ChatUsage
{
    #region Properties

    public int PromptTokens { get; init; }

    public int CompletionTokens { get; init; }

    #endregion
}


/// <summary>
/// The outcome of a streamed chat completion.
/// </summary>
public sealed record ChatStreamResult
{
    #region Properties

    public string Content { get; init; } = string.Empty;

    public ChatUsage? Usage { get; init; }

    public double? TtftMs { get; init; }

    public double TotalMs { get; init; }

    public bool Cancelled { get; init; }

    public string? Error { get; init; }

    public string? FinishReason { get; init; }

    #endregion
}
