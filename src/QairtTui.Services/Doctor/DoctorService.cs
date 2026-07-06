namespace QairtTui.Services.Doctor;


/// <summary>Severity of a single diagnostic check.</summary>
public enum CheckStatus
{
    Ok,
    Warn,
    Fail
}


/// <summary>One row of the doctor / network-diagnostics report.</summary>
public sealed record DiagnosticCheck
{
    #region Properties

    public required string Name { get; init; }

    public required CheckStatus Status { get; init; }

    public string Detail { get; init; } = string.Empty;

    #endregion
}


/// <summary>
/// Runs the "Setup & doctor" diagnostics: toolchain presence, HuggingFace reachability/token,
/// memory, and model store disk space. Mirrors Show-DoctorScreen and Show-NetworkDiagnostics.
/// </summary>
public interface IDoctorService
{
    #region Public Methods

    Task<IReadOnlyList<DiagnosticCheck>> RunChecks(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DiagnosticCheck>> RunNetworkDiagnostics(CancellationToken cancellationToken = default);

    #endregion
}


public sealed class DoctorService(
    IProcessRunner processRunner,
    IAppPaths paths,
    IHuggingFaceClient huggingFace,
    IModelStoreService modelStore,
    IMemoryInfo memoryInfo,
    IHttpClientFactory httpClientFactory,
    ILogger<DoctorService> logger) : IDoctorService
{
    #region Public Methods

    public async Task<IReadOnlyList<DiagnosticCheck>> RunChecks(CancellationToken cancellationToken = default)
    {
        // Each check is independent (its own process or HTTP call) — running them concurrently instead
        // of sequentially turns a ~40s worst case into roughly the slowest single check.
        var results = await Task.WhenAll(
            CheckPython(cancellationToken),
            CheckGit(cancellationToken),
            CheckGeniex(cancellationToken),
            Task.FromResult(CheckLlamaQuantize()),
            Task.FromResult(CheckExportEnv()),
            CheckHuggingFace(cancellationToken),
            CheckHfToken(cancellationToken),
            Task.FromResult(CheckMemory()),
            Task.FromResult(CheckModelStore()));

        return results;
    }

    public async Task<IReadOnlyList<DiagnosticCheck>> RunNetworkDiagnostics(CancellationToken cancellationToken = default)
    {
        var results = await Task.WhenAll(
            ProbeUrl("huggingface.co", "https://huggingface.co", cancellationToken),
            ProbeUrl("HF API", "https://huggingface.co/api/models?limit=1", cancellationToken),
            ProbeUrl("HF CDN", "https://cdn-lfs.huggingface.co", cancellationToken),
            ProbeUrl("aihub.qualcomm.com", "https://aihub.qualcomm.com", cancellationToken),
            Task.FromResult(CheckProxyEnvironment()));

        return results;
    }

    #endregion

    #region Private Methods

    private async Task<DiagnosticCheck> CheckPython(CancellationToken cancellationToken)
    {
        var result = await processRunner.Run(
            new ProcessRequest { FileName = "python", Arguments = ["--version"], Timeout = TimeSpan.FromSeconds(10) }, cancellationToken);

        return result.Succeeded
            ? new DiagnosticCheck { Name = "python", Status = CheckStatus.Ok, Detail = result.CombinedOutput.Trim() }
            : new DiagnosticCheck { Name = "python", Status = CheckStatus.Fail, Detail = "not found on PATH" };
    }

    private async Task<DiagnosticCheck> CheckGit(CancellationToken cancellationToken)
    {
        var result = await processRunner.Run(
            new ProcessRequest { FileName = "git", Arguments = ["--version"], Timeout = TimeSpan.FromSeconds(10) }, cancellationToken);

        return result.Succeeded
            ? new DiagnosticCheck { Name = "git", Status = CheckStatus.Ok, Detail = result.CombinedOutput.Trim() }
            : new DiagnosticCheck { Name = "git", Status = CheckStatus.Fail, Detail = "not found on PATH" };
    }

    private async Task<DiagnosticCheck> CheckGeniex(CancellationToken cancellationToken)
    {
        var direct = await processRunner.Run(
            new ProcessRequest { FileName = "geniex", Arguments = ["--version"], Timeout = TimeSpan.FromSeconds(10) }, cancellationToken);

        if (direct.Succeeded)
        {
            return new DiagnosticCheck { Name = "geniex", Status = CheckStatus.Ok, Detail = direct.CombinedOutput.Trim() };
        }

        var viaPython = await processRunner.Run(
            new ProcessRequest { FileName = "python", Arguments = ["-m", "geniex", "--version"], Timeout = TimeSpan.FromSeconds(10) },
            cancellationToken);

        return viaPython.Succeeded
            ? new DiagnosticCheck { Name = "geniex", Status = CheckStatus.Warn, Detail = $"only reachable via python -m geniex ({viaPython.CombinedOutput.Trim()})" }
            : new DiagnosticCheck { Name = "geniex", Status = CheckStatus.Fail, Detail = "not installed" };
    }

    private DiagnosticCheck CheckLlamaQuantize()
    {
        var quantizerName = OperatingSystem.IsWindows() ? "llama-quantize.exe" : "llama-quantize";
        var binDir = Path.Combine(paths.GqtDirectory, "tools", "llama.cpp-bin");
        var llamaCppDir = Path.Combine(paths.GqtDirectory, "tools", "llama.cpp");

        List<string> candidates =
        [
            Path.Combine(llamaCppDir, quantizerName),
            Path.Combine(llamaCppDir, "build", "bin", quantizerName)
        ];

        if (Directory.Exists(binDir))
        {
            candidates.AddRange(Directory.EnumerateFiles(binDir, quantizerName, SearchOption.AllDirectories));
        }

        var found = candidates.FirstOrDefault(File.Exists);
        return found is not null
            ? new DiagnosticCheck { Name = "llama-quantize", Status = CheckStatus.Ok, Detail = found }
            : new DiagnosticCheck { Name = "llama-quantize", Status = CheckStatus.Warn, Detail = "needed only for local GGUF conversion" };
    }

    private DiagnosticCheck CheckExportEnv()
    {
        var venvPython = Path.Combine(
            paths.GqtDirectory, ".venv-export", OperatingSystem.IsWindows() ? "Scripts" : "bin", OperatingSystem.IsWindows() ? "python.exe" : "python");

        return File.Exists(venvPython)
            ? new DiagnosticCheck { Name = "export env", Status = CheckStatus.Ok, Detail = venvPython }
            : new DiagnosticCheck { Name = "export env", Status = CheckStatus.Warn, Detail = "not set up (needed only for the Cloud convert path)" };
    }

    private async Task<DiagnosticCheck> CheckHuggingFace(CancellationToken cancellationToken)
    {
        var reachable = await huggingFace.Ping(cancellationToken);
        return reachable
            ? new DiagnosticCheck { Name = "huggingface", Status = CheckStatus.Ok, Detail = "reachable" }
            : new DiagnosticCheck { Name = "huggingface", Status = CheckStatus.Fail, Detail = "unreachable" };
    }

    private async Task<DiagnosticCheck> CheckHfToken(CancellationToken cancellationToken)
    {
        var who = await huggingFace.WhoAmI(cancellationToken);
        if (who is not null)
        {
            return new DiagnosticCheck { Name = "hf token", Status = CheckStatus.Ok, Detail = $"logged in as {who}" };
        }

        return new DiagnosticCheck { Name = "hf token", Status = CheckStatus.Warn, Detail = "not set (or rejected)" };
    }

    private DiagnosticCheck CheckMemory()
    {
        var snapshot = memoryInfo.Get();
        return snapshot.Known
            ? new DiagnosticCheck
            {
                Name = "memory",
                Status = CheckStatus.Ok,
                Detail = $"{snapshot.FreeGb:0.#} GB free / {snapshot.TotalGb:0.#} GB total"
            }
            : new DiagnosticCheck { Name = "memory", Status = CheckStatus.Warn, Detail = "could not be read" };
    }

    private DiagnosticCheck CheckModelStore()
    {
        var storeDirectory = modelStore.StoreDirectory;
        try
        {
            var root = Path.GetPathRoot(Path.GetFullPath(storeDirectory));
            var freeBytes = string.IsNullOrEmpty(root) ? 0 : new DriveInfo(root).AvailableFreeSpace;
            return new DiagnosticCheck
            {
                Name = "model store",
                Status = CheckStatus.Ok,
                Detail = $"{storeDirectory} ({SizeText.Humanize(freeBytes)} free)"
            };
        }
        catch (Exception ex) when (ex is ArgumentException or IOException or UnauthorizedAccessException)
        {
            logger.LogWarning(ex, "Could not read disk free space for {Path}", storeDirectory);
            return new DiagnosticCheck { Name = "model store", Status = CheckStatus.Warn, Detail = storeDirectory };
        }
    }

    private async Task<DiagnosticCheck> ProbeUrl(string name, string url, CancellationToken cancellationToken)
    {
        try
        {
            var client = httpClientFactory.CreateClient("openai");
            client.Timeout = TimeSpan.FromSeconds(10);

            using var request = new HttpRequestMessage(HttpMethod.Head, url);
            using var response = await client.SendAsync(request, cancellationToken);
            return new DiagnosticCheck
            {
                Name = name,
                Status = response.IsSuccessStatusCode ? CheckStatus.Ok : CheckStatus.Warn,
                Detail = $"HTTP {(int)response.StatusCode} {response.ReasonPhrase}"
            };
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException && !cancellationToken.IsCancellationRequested)
        {
            return new DiagnosticCheck { Name = name, Status = CheckStatus.Fail, Detail = ex.Message };
        }
    }

    private static DiagnosticCheck CheckProxyEnvironment()
    {
        string[] variables = ["HTTPS_PROXY", "HTTP_PROXY", "ALL_PROXY", "NO_PROXY"];
        var configured = variables
            .Select(name => (Name: name, Value: Environment.GetEnvironmentVariable(name)))
            .Where(v => !string.IsNullOrEmpty(v.Value))
            .ToList();

        return configured.Count == 0
            ? new DiagnosticCheck { Name = "proxy", Status = CheckStatus.Ok, Detail = "none configured" }
            : new DiagnosticCheck
            {
                Name = "proxy",
                Status = CheckStatus.Warn,
                Detail = string.Join(", ", configured.Select(v => $"{v.Name}={v.Value}"))
            };
    }

    #endregion
}
