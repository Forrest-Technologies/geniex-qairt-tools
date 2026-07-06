namespace QairtTui.Models;


/// <summary>
/// Persisted user settings (~/.gqt/settings.json). Property names and defaults mirror the
/// PowerShell Get-Settings shape so the two front ends can share the same file.
/// </summary>
public sealed class AppSettings
{
    #region Properties

    /// <summary>HuggingFace token, cleaned to printable ASCII. Exported as HF_TOKEN / HUGGING_FACE_HUB_TOKEN.</summary>
    public string HfToken { get; set; } = string.Empty;

    /// <summary>Target chipset. Changing it clears the catalog cache.</summary>
    public string Chipset { get; set; } = "qualcomm-snapdragon-x2-elite";

    /// <summary>
    /// Compute policy for infer/shootout paths. "auto" resolves the best unit per model from
    /// measurements (falling back to a quant/size heuristic); any of npu/hybrid/gpu/cpu pins that unit.
    /// </summary>
    public string Compute { get; set; } = "auto";

    /// <summary>Max tokens; 0 = geniex default.</summary>
    public int MaxTokens { get; set; }

    /// <summary>Context window; 0 = geniex default (4096).</summary>
    public int Nctx { get; set; }

    /// <summary>Last 10 model names used.</summary>
    public List<string> RecentModels { get; set; } = [];

    /// <summary>Server bind address (127.0.0.1 / 0.0.0.0 / a specific interface IP).</summary>
    public string ServerBind { get; set; } = "127.0.0.1";

    public int ServerPort { get; set; } = 18181;

    /// <summary>Idle unload seconds for a served model.</summary>
    public int ServerKeepAlive { get; set; } = 300;

    /// <summary>Sampling temperature; empty string = endpoint default.</summary>
    public string Temperature { get; set; } = string.Empty;

    /// <summary>Whether to request enable_think from the model.</summary>
    public bool Think { get; set; } = true;

    public string SystemPrompt { get; set; } = string.Empty;

    /// <summary>Configured external OpenAI-compatible endpoints.</summary>
    public List<ExternalEndpoint> Endpoints { get; set; } = [];

    #endregion
}


/// <summary>
/// An external OpenAI-compatible endpoint the chat screen can target.
/// </summary>
public sealed class ExternalEndpoint
{
    #region Properties

    public string Name { get; set; } = string.Empty;

    /// <summary>Base URL ending in /v1.</summary>
    public string BaseUrl { get; set; } = string.Empty;

    /// <summary>Optional API key; empty means none.</summary>
    public string ApiKey { get; set; } = string.Empty;

    #endregion
}
