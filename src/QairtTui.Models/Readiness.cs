namespace QairtTui.Models;


/// <summary>
/// The verdict bucket for whether GenieX can run a given HuggingFace repo.
/// </summary>
public enum ReadinessStatus
{
    /// <summary>A Qualcomm QNN bundle exists for the target chipset (best NPU path).</summary>
    Bundle,

    /// <summary>A GGUF exists; runs via GenieX llama.cpp (NPU/GPU/CPU).</summary>
    Gguf,

    /// <summary>Not runnable as-is (raw or non-GGUF quantized safetensors).</summary>
    Blocked,

    /// <summary>Repo not found, gated, or private.</summary>
    Missing
}


/// <summary>
/// The readiness verdict for a HuggingFace repo id against a target chipset.
/// </summary>
public sealed record Readiness
{
    #region Properties

    public required string Id { get; init; }

    public required ReadinessStatus Status { get; init; }

    /// <summary>Repo leaf with trailing quant tokens stripped, used to search for a GGUF alternative.</summary>
    public string BaseName { get; init; } = string.Empty;

    /// <summary>Runtimes offered by a bundle (geniex_qairt/genie).</summary>
    public IReadOnlyList<string> Runtimes { get; init; } = [];

    public string? Qairt { get; init; }

    public bool HasSafetensors { get; init; }

    /// <summary>Quant formats detected from tags (compressed-tensors/awq/gptq/fp8/mlx/exl2).</summary>
    public IReadOnlyList<string> QuantFormats { get; init; } = [];

    #endregion
}
