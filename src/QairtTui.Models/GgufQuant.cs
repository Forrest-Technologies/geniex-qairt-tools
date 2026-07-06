namespace QairtTui.Models;


/// <summary>
/// A quantization variant discovered in a GGUF repo, with total size across multi-part files.
/// </summary>
public sealed record GgufQuant
{
    #region Properties

    public required string Quant { get; init; }

    public long SizeBytes { get; init; }

    /// <summary>Number of GGUF part files that make up this quant.</summary>
    public int Files { get; init; }

    #endregion
}
