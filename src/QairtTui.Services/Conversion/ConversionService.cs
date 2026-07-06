namespace QairtTui.Services.Conversion;


/// <summary>
/// Converts HuggingFace models into something GenieX can run on the NPU. Mirrors Convert-Model.ps1's
/// two friction ladders: -Mode Local (HF -&gt; GGUF -&gt; Q4_0 via llama.cpp, no account) and
/// -Mode Cloud (qai-hub-models export on Qualcomm AI Hub, max NPU perf, needs an API key).
/// </summary>
public interface IConversionService
{
    #region Public Methods

    Task<Result> ConvertLocal(
        string hfModel, string quant, bool setupTools, Action<string> onOutput, CancellationToken cancellationToken = default);

    Task<Result> ConvertCloud(
        string modelPackage, int? contextLength, Action<string> onOutput, CancellationToken cancellationToken = default);

    #endregion
}


public sealed class ConversionService(
    IProcessRunner processRunner,
    IAppPaths paths,
    ISettingsAccessor settings,
    ILogger<ConversionService> logger) : IConversionService
{
    #region Public Methods

    public async Task<Result> ConvertLocal(
        string hfModel, string quant, bool setupTools, Action<string> onOutput, CancellationToken cancellationToken = default)
    {
        if (hfModel.Contains("gguf", StringComparison.OrdinalIgnoreCase))
        {
            onOutput($"'{hfModel}' looks like a GGUF already -- no conversion needed.");
            return Result.Ok();
        }

        onOutput("TIP: check for an existing community GGUF first (unsloth/*, bartowski/*, ggml-org/*).");

        var llamaCppDir = LlamaCppDirectory();
        var convertPy = Path.Combine(llamaCppDir, "convert_hf_to_gguf.py");

        if (setupTools && !File.Exists(convertPy))
        {
            var cloneResult = await CloneLlamaCpp(llamaCppDir, onOutput, cancellationToken);
            if (cloneResult.Failed)
            {
                return cloneResult;
            }

            var installResult = await InstallConvertDependencies(onOutput, cancellationToken);
            if (installResult.Failed)
            {
                return installResult;
            }
        }

        if (!File.Exists(convertPy))
        {
            return Result.Fail(
                $"convert_hf_to_gguf.py not found under {llamaCppDir}. Re-run with setup tools enabled, or point at an existing llama.cpp checkout.");
        }

        var leaf = hfModel.Split('/')[^1];
        var outDir = Path.Combine(paths.BundlesDirectory, $"{leaf}-gguf");
        Directory.CreateDirectory(outDir);

        var f16Path = Path.Combine(outDir, $"{leaf}-f16.gguf");
        var quantPath = Path.Combine(outDir, $"{leaf}-{quant}.gguf");

        onOutput($"[LOCAL] Converting {hfModel} -> GGUF (f16)...");
        var convertResult = await processRunner.Run(
            new ProcessRequest
            {
                FileName = "python",
                Arguments = [convertPy, hfModel, "--outfile", f16Path, "--outtype", "f16"],
                OnOutputLine = onOutput,
                OnErrorLine = onOutput
            },
            cancellationToken);

        if (!convertResult.Succeeded)
        {
            return Result.Fail(
                $"HF->GGUF conversion failed. If '{hfModel}' is a repo id, try downloading it locally first and pass the path.");
        }

        var quantExe = FindQuantizer(llamaCppDir);
        if (quantExe is null)
        {
            onOutput("llama-quantize not found -- f16 GGUF is ready but not quantized.");
            onOutput("Run setup & doctor's 'Download llama.cpp quantizer' action, then re-run this conversion.");
            return Result.Ok();
        }

        onOutput($"[LOCAL] Quantizing -> {quant} (best for Hexagon NPU when Q4_0)...");
        var quantResult = await processRunner.Run(
            new ProcessRequest
            {
                FileName = quantExe,
                Arguments = [f16Path, quantPath, quant],
                OnOutputLine = onOutput,
                OnErrorLine = onOutput
            },
            cancellationToken);

        if (!quantResult.Succeeded)
        {
            return Result.Fail("Quantization failed.");
        }

        try
        {
            File.Delete(f16Path);
        }
        catch (IOException ex)
        {
            logger.LogWarning(ex, "Could not delete intermediate f16 file {Path}", f16Path);
        }

        onOutput($"[LOCAL] Done. GGUF: {quantPath}");
        return Result.Ok();
    }

    public async Task<Result> ConvertCloud(
        string modelPackage, int? contextLength, Action<string> onOutput, CancellationToken cancellationToken = default)
    {
        var venvPython = ExportVenvPython();
        if (!File.Exists(venvPython))
        {
            return Result.Fail("Export env missing. Run setup & doctor's 'Set up cloud-export env' action first.");
        }

        var qaiHubExe = ExportVenvQaiHub();
        var tokenCheck = await processRunner.Run(
            new ProcessRequest { FileName = qaiHubExe, Arguments = ["list-devices"], Timeout = TimeSpan.FromSeconds(30) },
            cancellationToken);

        if (!tokenCheck.Succeeded)
        {
            onOutput("Qualcomm AI Hub API token not configured / not reachable.");
            onOutput("  1) Get a token: https://aihub.qualcomm.com -> sign in -> Account -> Settings");
            onOutput($"  2) {qaiHubExe} configure --api_token <YOUR_TOKEN>");
            return Result.Fail("Configure the AI Hub token, then re-run.");
        }

        var pipExtra = modelPackage.Replace('_', '-');
        onOutput($"Installing qai-hub-models[{pipExtra}]...");
        var installResult = await processRunner.Run(
            new ProcessRequest
            {
                FileName = venvPython,
                Arguments = ["-m", "pip", "install", "--upgrade", $"qai-hub-models[{pipExtra}]"],
                OnOutputLine = onOutput,
                OnErrorLine = onOutput
            },
            cancellationToken);

        if (!installResult.Succeeded)
        {
            return Result.Fail("Could not install qai-hub-models for this package.");
        }

        var chipset = settings.Current.Chipset;
        var outDir = Path.Combine(paths.BundlesDirectory, $"{modelPackage}-genie-{chipset.Replace("qualcomm-snapdragon-", string.Empty, StringComparison.OrdinalIgnoreCase)}");
        Directory.CreateDirectory(outDir);

        List<string> exportArgs = ["-m", $"qai_hub_models.models.{modelPackage}.export", "--chipset", chipset, "--skip-profiling", "--output-dir", outDir];
        if (contextLength is { } length)
        {
            exportArgs.Add("--context-length");
            exportArgs.Add(length.ToString(System.Globalization.CultureInfo.InvariantCulture));
        }

        onOutput($"[CLOUD] Exporting {modelPackage} -> {chipset} via AI Hub...");
        onOutput("AI Hub compiles on real cloud devices; local packaging is RAM-heavy and can take 1-3 h.");
        onOutput("Gated weights (Llama, ...)? Run `huggingface-cli login` and accept the license first.");

        var exportResult = await processRunner.Run(
            new ProcessRequest
            {
                FileName = venvPython,
                Arguments = exportArgs,
                OnOutputLine = onOutput,
                OnErrorLine = onOutput,
                Timeout = TimeSpan.FromHours(3)
            },
            cancellationToken);

        if (!exportResult.Succeeded)
        {
            return Result.Fail($"Export failed (exit {exportResult.ExitCode}).");
        }

        onOutput($"[CLOUD] Done. Bundle: {outDir}");
        return Result.Ok();
    }

    #endregion

    #region Private Methods

    private string LlamaCppDirectory() => Path.Combine(paths.GqtDirectory, "tools", "llama.cpp");

    private string LlamaCppBinDirectory() => Path.Combine(paths.GqtDirectory, "tools", "llama.cpp-bin");

    private string ExportVenvDirectory() => Path.Combine(paths.GqtDirectory, ".venv-export");

    private string ExportVenvPython() => Path.Combine(
        ExportVenvDirectory(), OperatingSystem.IsWindows() ? "Scripts" : "bin", OperatingSystem.IsWindows() ? "python.exe" : "python");

    private string ExportVenvQaiHub() => Path.Combine(
        ExportVenvDirectory(), OperatingSystem.IsWindows() ? "Scripts" : "bin", OperatingSystem.IsWindows() ? "qai-hub.exe" : "qai-hub");

    private async Task<Result> CloneLlamaCpp(string llamaCppDir, Action<string> onOutput, CancellationToken cancellationToken)
    {
        onOutput($"Cloning llama.cpp -> {llamaCppDir} ...");
        Directory.CreateDirectory(Path.GetDirectoryName(llamaCppDir)!);

        var cloneResult = await processRunner.Run(
            new ProcessRequest
            {
                FileName = "git",
                Arguments = ["clone", "--depth", "1", "https://github.com/ggml-org/llama.cpp", llamaCppDir],
                OnOutputLine = onOutput,
                OnErrorLine = onOutput
            },
            cancellationToken);

        return cloneResult.Succeeded ? Result.Ok() : Result.Fail("git clone of llama.cpp failed.");
    }

    private async Task<Result> InstallConvertDependencies(Action<string> onOutput, CancellationToken cancellationToken)
    {
        onOutput("Installing convert dependencies (gguf, transformers, torch, ...)...");
        var depsResult = await processRunner.Run(
            new ProcessRequest
            {
                FileName = "python",
                Arguments = ["-m", "pip", "install", "--upgrade", "gguf", "transformers", "numpy", "sentencepiece", "protobuf", "torch"],
                OnOutputLine = onOutput,
                OnErrorLine = onOutput
            },
            cancellationToken);

        return depsResult.Succeeded ? Result.Ok() : Result.Fail("Installing convert dependencies failed.");
    }

    private string? FindQuantizer(string llamaCppDir)
    {
        var exeName = OperatingSystem.IsWindows() ? "llama-quantize.exe" : "llama-quantize";
        List<string> candidates =
        [
            Path.Combine(llamaCppDir, exeName),
            Path.Combine(llamaCppDir, "build", "bin", exeName),
            Path.Combine(LlamaCppBinDirectory(), exeName)
        ];

        var binDir = LlamaCppBinDirectory();
        if (Directory.Exists(binDir))
        {
            var found = Directory.EnumerateFiles(binDir, exeName, SearchOption.AllDirectories).FirstOrDefault();
            if (found is not null)
            {
                candidates.Add(found);
            }
        }

        return candidates.FirstOrDefault(File.Exists);
    }

    #endregion
}
