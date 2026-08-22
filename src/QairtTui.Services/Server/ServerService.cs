namespace QairtTui.Services.Server;


/// <summary>
/// Where the local server is reachable. ConnectIp is loopback unless the server is bound to a
/// specific interface IP (mirrors Sync-ServerVars).
/// </summary>
public sealed record ServerEndpoint
{
    #region Properties

    public required string ConnectIp { get; init; }

    public required int Port { get; init; }

    public required string Bind { get; init; }

    public string BaseUrl => $"http://{ConnectIp}:{Port}/v1";

    #endregion
}


/// <summary>The observed state of the local server.</summary>
public sealed record ServerStatus
{
    #region Properties

    public required ServerEndpoint Endpoint { get; init; }

    public bool PortOpen { get; init; }

    /// <summary>True when the open port belongs to a server this console started (server.json pid alive).</summary>
    public bool Mine { get; init; }

    public ServerState? State { get; init; }

    public IReadOnlyList<string>? Models { get; init; }

    #endregion
}


/// <summary>
/// Manages the hidden GenieX OpenAI server. Mirrors Start-GqtServer, Stop-GqtServer,
/// Get-ServerDetail, Confirm-ServerUp, Test-Port, and Get-LanUrls.
/// </summary>
public interface IServerService
{
    #region Public Methods

    ServerEndpoint GetEndpoint();

    Task<ServerStatus> GetStatus(CancellationToken cancellationToken = default);

    Task<Result> Start(CancellationToken cancellationToken = default);

    Task<Result> Stop(CancellationToken cancellationToken = default);

    /// <summary>Ensures a server is answering, auto-starting one if needed. Ok means it is up.</summary>
    Task<Result> ConfirmServerUp(CancellationToken cancellationToken = default);

    Task<Result<string>> SendTestChat(string model, CancellationToken cancellationToken = default);

    IReadOnlyList<string> GetLanUrls();

    #endregion
}


public sealed class ServerService(
    IGeniexEnvironment environment,
    IServerStateRepository serverStateRepository,
    IAppPaths paths,
    ISettingsAccessor settings,
    IHttpClientFactory httpClientFactory,
    ILogger<ServerService> logger) : IServerService
{
    #region Public Methods

    public ServerEndpoint GetEndpoint()
    {
        var bind = settings.Current.ServerBind;
        var connectIp = bind is "0.0.0.0" or "127.0.0.1" or "localhost" or "" ? "127.0.0.1" : bind;
        return new ServerEndpoint { ConnectIp = connectIp, Port = settings.Current.ServerPort, Bind = bind };
    }

    public async Task<ServerStatus> GetStatus(CancellationToken cancellationToken = default)
    {
        var endpoint = GetEndpoint();
        var state = await serverStateRepository.Load(cancellationToken);
        var portOpen = await IsPortOpen(endpoint.ConnectIp, endpoint.Port);
        var mine = state is not null && IsPidAlive(state.Pid) && portOpen;
        var models = portOpen ? await FetchModels(endpoint.BaseUrl, cancellationToken) : null;

        return new ServerStatus { Endpoint = endpoint, PortOpen = portOpen, Mine = mine, State = state, Models = models };
    }

    public async Task<Result> Start(CancellationToken cancellationToken = default)
    {
        var current = settings.Current;
        var host = $"{current.ServerBind}:{current.ServerPort}";
        var invocation = environment.BuildInvocation(
            ["serve", "--skip-update", "--host", host, "--keepalive", current.ServerKeepAlive.ToString()]);

        if (invocation is null)
        {
            return Result.Fail("GenieX not found. Run Setup & doctor to install it.");
        }

        Directory.CreateDirectory(paths.LogsDirectory);
        var stamp = DateTime.Now.ToString("yyyyMMdd-HHmmss");
        var logPath = Path.Combine(paths.LogsDirectory, $"server-{stamp}.log");
        var errPath = Path.Combine(paths.LogsDirectory, $"server-{stamp}.err.log");

        // The server must outlive this console (it "keeps serving after you leave"). If we piped its
        // stdout/stderr into this process, those pipes break when the console exits and the child
        // crashes on its next write. Instead we launch it through a shell that redirects the child's
        // output straight to the log files at the OS level — no pipe is owned by this process, so the
        // child is fully independent yet still fully logged. Process.Start cannot redirect a child's
        // handles to files directly, hence the shell wrapper.
        var startInfo = BuildDetachedServeStartInfo(invocation, logPath, errPath);

        var process = new Process { StartInfo = startInfo };
        try
        {
            process.Start();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to launch geniex serve");
            return Result.Fail($"Could not start the server: {ex.Message}");
        }

        await serverStateRepository.Save(new ServerState
        {
            Pid = process.Id,
            Bind = current.ServerBind,
            Port = current.ServerPort,
            KeepAlive = current.ServerKeepAlive,
            StartedAt = DateTimeOffset.Now,
            LogPath = logPath
        }, cancellationToken);

        var endpoint = GetEndpoint();
        var waited = TimeSpan.Zero;
        try
        {
            for (var attempt = 0; attempt < 40; attempt++)
            {
                if (process.HasExited)
                {
                    var tail = SafeReadTail(errPath, logPath);
                    return Result.Fail($"The server exited while starting.\n{tail}");
                }

                if (await IsPortOpen(endpoint.ConnectIp, endpoint.Port))
                {
                    logger.LogInformation("Server is listening on {BaseUrl}", endpoint.BaseUrl);
                    return Result.Ok();
                }

                await Task.Delay(500, cancellationToken);
                waited += TimeSpan.FromMilliseconds(500);
            }
        }
        finally
        {
            // Only the wrapper Process object is disposed; the detached child keeps running.
            process.Dispose();
        }

        return Result.Fail(
            $"The server did not open its port within {waited.TotalSeconds:0}s; it may still be loading. "
            + $"See {logPath}.");
    }

    public async Task<Result> Stop(CancellationToken cancellationToken = default)
    {
        var state = await serverStateRepository.Load(cancellationToken);
        if (state is not null)
        {
            try
            {
                using var process = Process.GetProcessById(state.Pid);

                // Never kill a recycled PID blindly: the OS may have handed our recorded id to an
                // unrelated process. Only kill it if it still looks like the server we started —
                // a geniex/python (or our launch shell) whose start time matches what we recorded.
                if (IsOurServer(process, state))
                {
                    process.Kill(entireProcessTree: true);
                }
                else
                {
                    logger.LogWarning("PID {Pid} is no longer our server ({Name}); refusing to kill it",
                        state.Pid, SafeProcessName(process));
                }
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or System.ComponentModel.Win32Exception)
            {
                logger.LogInformation(ex, "Server process {Pid} was not running", state.Pid);
            }
        }

        await serverStateRepository.Delete(cancellationToken);

        var endpoint = GetEndpoint();
        for (var attempt = 0; attempt < 20; attempt++)
        {
            if (!await IsPortOpen(endpoint.ConnectIp, endpoint.Port))
            {
                return Result.Ok();
            }

            await Task.Delay(250, cancellationToken);
        }

        return Result.Fail("The port is still open; another process may be holding it.");
    }

    public async Task<Result> ConfirmServerUp(CancellationToken cancellationToken = default)
    {
        var status = await GetStatus(cancellationToken);
        if (status.PortOpen)
        {
            for (var probe = 0; probe < 3; probe++)
            {
                if (await FetchModels(status.Endpoint.BaseUrl, cancellationToken) is not null)
                {
                    return Result.Ok();
                }

                await Task.Delay(700, cancellationToken);
            }

            return status.Mine
                ? Result.Ok()
                : Result.Fail($"Something is already listening on {status.Endpoint.ConnectIp}:{status.Endpoint.Port} but it isn't answering.");
        }

        return await Start(cancellationToken);
    }

    public async Task<Result<string>> SendTestChat(string model, CancellationToken cancellationToken = default)
    {
        var endpoint = GetEndpoint();
        var client = httpClientFactory.CreateClient("openai");
        var body = new
        {
            model,
            messages = new[] { new { role = "user", content = "Say OK." } },
            max_completion_tokens = 16
        };

        try
        {
            using var response = await client.PostAsJsonAsync($"{endpoint.BaseUrl}/chat/completions", body, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return Result.Fail<string>($"HTTP {(int)response.StatusCode} {response.ReasonPhrase}");
            }

            var payload = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken);
            if (!payload.TryGetProperty("choices", out var choices)
                || choices.ValueKind != JsonValueKind.Array
                || choices.GetArrayLength() == 0)
            {
                return Result.Fail<string>("The server returned no choices.");
            }

            var content = choices[0].GetProperty("message").GetProperty("content").GetString();
            return Result.Ok(content ?? string.Empty);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException or KeyNotFoundException or ArgumentOutOfRangeException && !cancellationToken.IsCancellationRequested)
        {
            return Result.Fail<string>(ex.Message);
        }
    }

    public IReadOnlyList<string> GetLanUrls()
    {
        var port = settings.Current.ServerPort;
        List<string> urls = [];

        try
        {
            foreach (var nic in NetworkInterface.GetAllNetworkInterfaces().Where(n => n.OperationalStatus == OperationalStatus.Up))
            {
                foreach (var address in nic.GetIPProperties().UnicastAddresses)
                {
                    if (address.Address.AddressFamily != AddressFamily.InterNetwork)
                    {
                        continue;
                    }

                    var ip = address.Address.ToString();
                    if (ip.StartsWith("127.", StringComparison.Ordinal) || ip.StartsWith("169.254.", StringComparison.Ordinal))
                    {
                        continue;
                    }

                    urls.Add($"http://{ip}:{port}/v1");
                }
            }
        }
        catch (NetworkInformationException ex)
        {
            logger.LogWarning(ex, "Could not enumerate LAN interfaces");
        }

        return urls;
    }

    #endregion

    #region Private Methods

    private async Task<IReadOnlyList<string>?> FetchModels(string baseUrl, CancellationToken cancellationToken)
    {
        var client = httpClientFactory.CreateClient("openai");
        client.Timeout = TimeSpan.FromSeconds(5);

        try
        {
            using var response = await client.GetAsync($"{baseUrl}/models", cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var payload = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken);
            if (!payload.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Array)
            {
                return [];
            }

            return [.. data.EnumerateArray()
                .Select(e => e.TryGetProperty("id", out var id) ? id.GetString() : null)
                .Where(id => id is not null)
                .Cast<string>()];
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException && !cancellationToken.IsCancellationRequested)
        {
            // A per-request timeout (client.Timeout) surfaces as TaskCanceledException and means "not
            // answering yet" → null. User cancellation is excluded so it propagates instead.
            return null;
        }
    }

    private static async Task<bool> IsPortOpen(string ip, int port, int timeoutMs = 250)
    {
        try
        {
            using var client = new TcpClient();
            var connect = client.ConnectAsync(ip, port);
            var completed = await Task.WhenAny(connect, Task.Delay(timeoutMs));
            return completed == connect && client.Connected;
        }
        catch (SocketException)
        {
            return false;
        }
    }

    private static bool IsPidAlive(int pid)
    {
        try
        {
            using var process = Process.GetProcessById(pid);
            return !process.HasExited;
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return false;
        }
    }

    /// <summary>
    /// Builds a start-info that runs the geniex serve invocation through the platform shell with its
    /// stdout/stderr appended to the log files by the OS. This process owns no pipes to the child, so
    /// the child survives this console exiting. Redirecting a child's handles straight to files is not
    /// something ProcessStartInfo supports natively, which is why a shell wrapper is used.
    /// </summary>
    private static ProcessStartInfo BuildDetachedServeStartInfo(IReadOnlyList<string> invocation, string logPath, string errPath)
    {
        var startInfo = new ProcessStartInfo
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = false,
            RedirectStandardError = false
        };

        if (OperatingSystem.IsWindows())
        {
            startInfo.FileName = "cmd.exe";
            startInfo.Arguments = BuildWindowsServeArguments(invocation, logPath, errPath);
        }
        else
        {
            // exec replaces the shell so the recorded PID is the server itself, not a shell wrapper.
            var command = string.Join(' ', invocation.Select(QuoteForShell));
            startInfo.FileName = "/bin/sh";
            startInfo.ArgumentList.Add("-c");
            startInfo.ArgumentList.Add($"exec {command} >> {QuoteForShell(logPath)} 2>> {QuoteForShell(errPath)}");
        }

        return startInfo;
    }

    /// <summary>
    /// Builds the <c>cmd.exe</c> argument string for the detached serve launch. The whole command —
    /// every quoted token plus the two append redirections — is wrapped in ONE outer quote pair.
    /// This matters: <c>cmd /c</c> otherwise strips the first and last quote on the line, which
    /// corrupts an executable path containing spaces (the real geniex lives in "…\GenieX CLI\…").
    /// With the outer wrap, cmd removes exactly that outer pair and the inner quoting survives, so
    /// both the spaced path and the redirections are parsed correctly.
    /// </summary>
    public static string BuildWindowsServeArguments(IReadOnlyList<string> invocation, string logPath, string errPath)
    {
        var command = string.Join(' ', invocation.Select(QuoteForCmd));
        return $"/c \"{command} >> {QuoteForCmd(logPath)} 2>> {QuoteForCmd(errPath)}\"";
    }

    private static string QuoteForCmd(string value) =>
        value.Contains('"') ? $"\"{value.Replace("\"", "\"\"")}\"" : $"\"{value}\"";

    private static string QuoteForShell(string value) => $"'{value.Replace("'", "'\\''")}'";

    /// <summary>
    /// True when the running process still looks like the server this console started: its name is a
    /// geniex/python binary (or the cmd/sh wrapper we launch it through) and its start time is not
    /// meaningfully newer than what we recorded — the signature of a recycled PID.
    /// </summary>
    private bool IsOurServer(Process process, ServerState state)
    {
        var name = SafeProcessName(process);
        var nameMatches = name is not null
            && (name.Contains("geniex", StringComparison.OrdinalIgnoreCase)
                || name.Contains("python", StringComparison.OrdinalIgnoreCase)
                || name.Contains("cmd", StringComparison.OrdinalIgnoreCase)
                || name.Contains("sh", StringComparison.OrdinalIgnoreCase));

        if (!nameMatches)
        {
            return false;
        }

        try
        {
            // A PID recycled to a new process would start after we recorded the server; allow a small
            // skew for clock/rounding. Unknown start time falls back to the name match alone.
            return process.StartTime <= state.StartedAt.LocalDateTime.AddSeconds(5);
        }
        catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception or NotSupportedException)
        {
            logger.LogDebug(ex, "Could not read start time for PID {Pid}; relying on the name match", state.Pid);
            return true;
        }
    }

    private static string? SafeProcessName(Process process)
    {
        try
        {
            return process.ProcessName;
        }
        catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception or NotSupportedException)
        {
            return null;
        }
    }

    private static string SafeReadTail(params string[] candidatePaths)
    {
        foreach (var path in candidatePaths)
        {
            try
            {
                if (File.Exists(path))
                {
                    var lines = File.ReadAllLines(path);
                    if (lines.Length > 0)
                    {
                        return string.Join('\n', lines.TakeLast(12));
                    }
                }
            }
            catch (IOException)
            {
                // Try the next candidate.
            }
        }

        return "(no server output captured)";
    }

    #endregion
}
