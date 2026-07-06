namespace QairtTui.Services.Setup;


/// <summary>
/// Installs the toolchain needed to run and export models for the target chipset. Mirrors
/// Setup-Prerequisites.ps1 (base tools + llama.cpp quantizer) and Install-Toolchain.ps1
/// (GenieX + the cloud-export venv), made cross-platform where the originals were Windows-only.
/// </summary>
public interface ISetupService
{
    #region Public Methods

    Task<Result> InstallBasePrerequisites(Action<string> onOutput, CancellationToken cancellationToken = default);

    Task<Result> DownloadLlamaCppQuantizer(Action<string> onOutput, CancellationToken cancellationToken = default);

    Task<Result> InstallGeniex(Action<string> onOutput, CancellationToken cancellationToken = default);

    Task<Result> UpdateGeniex(Action<string> onOutput, CancellationToken cancellationToken = default);

    Task<Result> SetupCloudExportEnv(string? aiHubToken, Action<string> onOutput, CancellationToken cancellationToken = default);

    #endregion
}


public sealed class SetupService(
    IProcessRunner processRunner,
    IAppPaths paths,
    IHttpClientFactory httpClientFactory,
    ILogger<SetupService> logger) : ISetupService
{
    #region Public Methods

    public async Task<Result> InstallBasePrerequisites(Action<string> onOutput, CancellationToken cancellationToken = default)
    {
        if (!OperatingSystem.IsWindows())
        {
            onOutput(IsOnPath("python") ? "[skip] python present" : "python not found; install it with your platform's package manager.");
            onOutput(IsOnPath("git") ? "[skip] git present" : "git not found; install it with your platform's package manager.");
            return Result.Ok();
        }

        var packageManager = IsOnPath("winget") ? "winget" : IsOnPath("choco") ? "choco" : null;
        if (packageManager is null)
        {
            return Result.Fail("No package manager found (winget or choco). Install winget (App Installer) or Chocolatey, then re-run.");
        }

        onOutput($"Package manager: {packageManager}");

        var pythonResult = await InstallPackage(packageManager, "Python 3.12", "Python.Python.3.12", "python", "python", onOutput, cancellationToken);
        if (pythonResult.Failed)
        {
            onOutput(pythonResult.Error!);
        }

        var gitResult = await InstallPackage(packageManager, "Git", "Git.Git", "git", "git", onOutput, cancellationToken);
        if (gitResult.Failed)
        {
            onOutput(gitResult.Error!);
        }

        return Result.Ok();
    }

    public async Task<Result> DownloadLlamaCppQuantizer(Action<string> onOutput, CancellationToken cancellationToken = default)
    {
        var destination = Path.Combine(paths.GqtDirectory, "tools", "llama.cpp-bin");
        var quantizerName = OperatingSystem.IsWindows() ? "llama-quantize.exe" : "llama-quantize";

        if (Directory.Exists(destination)
            && Directory.EnumerateFiles(destination, quantizerName, SearchOption.AllDirectories).Any())
        {
            onOutput($"[skip] {quantizerName} already present under {destination}");
            return Result.Ok();
        }

        try
        {
            var client = httpClientFactory.CreateClient("openai");
            client.DefaultRequestHeaders.UserAgent.ParseAdd("gqt-console");

            var releaseJson = await client.GetStringAsync(
                "https://api.github.com/repos/ggml-org/llama.cpp/releases/latest", cancellationToken);
            using var document = JsonDocument.Parse(releaseJson);
            var assets = document.RootElement.GetProperty("assets");

            var asset = FindAsset(assets, @"bin-win-cpu-arm64\.zip$")
                ?? FindAsset(assets, @"win.*arm64\.zip$", exclude: "opencl|adreno|vulkan");

            if (asset is null)
            {
                return Result.Fail("No win-arm64 asset found in the latest llama.cpp release.");
            }

            var (name, url) = asset.Value;
            Directory.CreateDirectory(destination);
            var zipPath = Path.Combine(destination, name);

            onOutput($"Downloading {name}...");
            await using (var fileStream = File.Create(zipPath))
            await using (var httpStream = await client.GetStreamAsync(url, cancellationToken))
            {
                await httpStream.CopyToAsync(fileStream, cancellationToken);
            }

            onOutput("Extracting...");
            System.IO.Compression.ZipFile.ExtractToDirectory(zipPath, destination, overwriteFiles: true);
            File.Delete(zipPath);

            var found = Directory.EnumerateFiles(destination, quantizerName, SearchOption.AllDirectories).FirstOrDefault();
            onOutput(found is not null ? $"[ok] quantizer -> {found}" : $"Extracted, but {quantizerName} not found; check {destination}");
            return Result.Ok();
        }
        catch (Exception ex) when (ex is HttpRequestException or IOException or JsonException or InvalidDataException)
        {
            logger.LogError(ex, "Could not fetch the llama.cpp quantizer release");
            return Result.Fail($"Could not fetch llama.cpp release: {ex.Message}");
        }
    }

    public async Task<Result> InstallGeniex(Action<string> onOutput, CancellationToken cancellationToken = default)
    {
        var upgradePip = await processRunner.Run(
            new ProcessRequest
            {
                FileName = "python",
                Arguments = ["-m", "pip", "install", "--upgrade", "pip"],
                OnOutputLine = onOutput,
                OnErrorLine = onOutput
            },
            cancellationToken);

        if (!upgradePip.Succeeded)
        {
            return Result.Fail("Could not upgrade pip.");
        }

        var install = await processRunner.Run(
            new ProcessRequest
            {
                FileName = "python",
                Arguments =
                [
                    "-m", "pip", "install",
                    "-i", "https://test.pypi.org/simple/",
                    "--extra-index-url", "https://pypi.org/simple",
                    "geniex"
                ],
                OnOutputLine = onOutput,
                OnErrorLine = onOutput
            },
            cancellationToken);

        return install.Succeeded ? Result.Ok() : Result.Fail("Installing GenieX failed.");
    }

    public async Task<Result> UpdateGeniex(Action<string> onOutput, CancellationToken cancellationToken = default)
    {
        if (IsOnPath("geniex"))
        {
            var update = await processRunner.Run(
                new ProcessRequest { FileName = "geniex", Arguments = ["update"], OnOutputLine = onOutput, OnErrorLine = onOutput },
                cancellationToken);

            if (update.Succeeded)
            {
                return Result.Ok();
            }

            onOutput("`geniex update` did not succeed; falling back to pip.");
        }

        var pipUpdate = await processRunner.Run(
            new ProcessRequest
            {
                FileName = "python",
                Arguments = ["-m", "pip", "install", "--upgrade", "geniex"],
                OnOutputLine = onOutput,
                OnErrorLine = onOutput
            },
            cancellationToken);

        return pipUpdate.Succeeded ? Result.Ok() : Result.Fail("Updating GenieX failed.");
    }

    public async Task<Result> SetupCloudExportEnv(string? aiHubToken, Action<string> onOutput, CancellationToken cancellationToken = default)
    {
        var venvDir = Path.Combine(paths.GqtDirectory, ".venv-export");
        var venvPython = Path.Combine(venvDir, OperatingSystem.IsWindows() ? "Scripts" : "bin", OperatingSystem.IsWindows() ? "python.exe" : "python");

        if (!File.Exists(venvPython))
        {
            onOutput($"Creating venv: {venvDir}");
            var createVenv = await processRunner.Run(
                new ProcessRequest
                {
                    FileName = "python",
                    Arguments = ["-m", "venv", venvDir],
                    OnOutputLine = onOutput,
                    OnErrorLine = onOutput
                },
                cancellationToken);

            if (!createVenv.Succeeded)
            {
                return Result.Fail("Could not create the export venv.");
            }
        }

        var upgradePip = await processRunner.Run(
            new ProcessRequest
            {
                FileName = venvPython,
                Arguments = ["-m", "pip", "install", "--upgrade", "pip", "qai-hub-models", "qai-hub"],
                OnOutputLine = onOutput,
                OnErrorLine = onOutput
            },
            cancellationToken);

        if (!upgradePip.Succeeded)
        {
            return Result.Fail("Could not install qai-hub-models / qai-hub into the export venv.");
        }

        if (!string.IsNullOrWhiteSpace(aiHubToken))
        {
            var qaiHubExe = Path.Combine(venvDir, OperatingSystem.IsWindows() ? "Scripts" : "bin", OperatingSystem.IsWindows() ? "qai-hub.exe" : "qai-hub");
            var configure = await processRunner.Run(
                new ProcessRequest
                {
                    FileName = qaiHubExe,
                    Arguments = ["configure", "--api_token", aiHubToken],
                    OnOutputLine = onOutput,
                    OnErrorLine = onOutput
                },
                cancellationToken);

            if (!configure.Succeeded)
            {
                return Result.Fail("Could not configure the Qualcomm AI Hub token.");
            }

            onOutput("Configured Qualcomm AI Hub token.");
        }
        else
        {
            onOutput("No AI Hub token given. Before exporting, configure one via the doctor screen or the qai-hub CLI.");
        }

        return Result.Ok();
    }

    #endregion

    #region Private Methods

    private async Task<Result> InstallPackage(
        string packageManager, string name, string wingetId, string chocoId, string checkCommand, Action<string> onOutput, CancellationToken cancellationToken)
    {
        if (IsOnPath(checkCommand))
        {
            onOutput($"[skip] {name} present");
            return Result.Ok();
        }

        onOutput($"Installing {name} via {packageManager}...");
        var request = packageManager == "winget"
            ? new ProcessRequest
            {
                FileName = "winget",
                Arguments = ["install", "--id", wingetId, "-e", "--source", "winget", "--accept-source-agreements", "--accept-package-agreements"],
                OnOutputLine = onOutput,
                OnErrorLine = onOutput
            }
            : new ProcessRequest { FileName = "choco", Arguments = ["install", chocoId, "-y"], OnOutputLine = onOutput, OnErrorLine = onOutput };

        var result = await processRunner.Run(request, cancellationToken);
        if (!result.Succeeded)
        {
            return Result.Fail($"{name} install reported a failure (exit {result.ExitCode}).");
        }

        return IsOnPath(checkCommand) ? Result.Ok() : Result.Fail($"{name} still not on PATH -- may need a new shell.");
    }

    private static bool IsOnPath(string command) => ResolveOnPath(command) is not null;

    private static string? ResolveOnPath(string command)
    {
        var pathVariable = Environment.GetEnvironmentVariable("PATH");
        if (string.IsNullOrEmpty(pathVariable))
        {
            return null;
        }

        var extensions = OperatingSystem.IsWindows()
            ? (Environment.GetEnvironmentVariable("PATHEXT") ?? ".EXE;.CMD;.BAT").Split(';', StringSplitOptions.RemoveEmptyEntries)
            : [string.Empty];

        foreach (var directory in pathVariable.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            foreach (var extension in extensions)
            {
                var candidate = Path.Combine(directory, command + extension);
                if (File.Exists(candidate))
                {
                    return candidate;
                }
            }
        }

        return null;
    }

    private static (string Name, string Url)? FindAsset(JsonElement assets, string namePattern, string? exclude = null)
    {
        var regex = new Regex(namePattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        var excludeRegex = exclude is null ? null : new Regex(exclude, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        foreach (var asset in assets.EnumerateArray())
        {
            var name = asset.GetProperty("name").GetString() ?? string.Empty;
            if (!regex.IsMatch(name))
            {
                continue;
            }

            if (excludeRegex is not null && excludeRegex.IsMatch(name))
            {
                continue;
            }

            return (name, asset.GetProperty("browser_download_url").GetString() ?? string.Empty);
        }

        return null;
    }

    #endregion
}
