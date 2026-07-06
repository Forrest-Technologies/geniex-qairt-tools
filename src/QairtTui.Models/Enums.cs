namespace QairtTui.Models;


/// <summary>
/// The runtime GenieX can use to execute a model on the target device.
/// </summary>
public enum ModelRuntime
{
    /// <summary>Current NPU runtime (Qualcomm AI Engine Direct via GenieX). Pre-compiled QNN bundle, NPU only.</summary>
    GeniexQairt,

    /// <summary>Legacy NPU runtime (classic genie-t2t-run). Works, but being deprecated.</summary>
    Genie,

    /// <summary>Universal GGUF via llama.cpp under GenieX. Runs on NPU/GPU/CPU (Q4_0 best for Hexagon NPU).</summary>
    LlamaCpp
}


/// <summary>
/// How ready a HuggingFace model is to run on the target chipset. Lower value ranks first.
/// </summary>
public enum ReadinessTier
{
    /// <summary>Has a geniex_qairt bundle (current NPU runtime) — start here.</summary>
    BestNpu = 1,

    /// <summary>Only a genie bundle (works, but Genie is being deprecated).</summary>
    NpuLegacy = 2,

    /// <summary>No dedicated bundle; run the community GGUF via llama.cpp (NPU/GPU/CPU).</summary>
    GgufOnly = 3,

    /// <summary>Nothing available for this chipset.</summary>
    None = 9
}


/// <summary>
/// Compute unit forced onto GenieX inference. GGUF default is hybrid; a QNN bundle default is npu.
/// </summary>
public enum ComputeUnit
{
    Npu,
    Gpu,
    Cpu,
    Hybrid
}
