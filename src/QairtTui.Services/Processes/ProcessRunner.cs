namespace QairtTui.Services.Processes;


/// <summary>
/// A request to run an external process to completion.
/// </summary>
public sealed record ProcessRequest
{
    #region Properties

    public required string FileName { get; init; }

    public IReadOnlyList<string> Arguments { get; init; } = [];

    public string? WorkingDirectory { get; init; }

    public IReadOnlyDictionary<string, string?> Environment { get; init; } = new Dictionary<string, string?>();

    /// <summary>Text fed to the process on stdin (then stdin is closed). Used for one-shot geniex prompts.</summary>
    public string? StandardInput { get; init; }

    public Action<string>? OnOutputLine { get; init; }

    public Action<string>? OnErrorLine { get; init; }

    public TimeSpan? Timeout { get; init; }

    #endregion
}


/// <summary>
/// The captured outcome of a process run.
/// </summary>
public sealed record ProcessResult
{
    #region Properties

    public int ExitCode { get; init; }

    public string StandardOutput { get; init; } = string.Empty;

    public string StandardError { get; init; } = string.Empty;

    public bool TimedOut { get; init; }

    public bool Started { get; init; } = true;

    public bool Succeeded => Started && !TimedOut && ExitCode == 0;

    public string CombinedOutput =>
        string.IsNullOrEmpty(StandardError) ? StandardOutput : $"{StandardOutput}{System.Environment.NewLine}{StandardError}";

    #endregion
}


public interface IProcessRunner
{
    #region Public Methods

    Task<ProcessResult> Run(ProcessRequest request, CancellationToken cancellationToken = default);

    #endregion
}


/// <summary>
/// Runs external processes with captured output, optional stdin, per-line callbacks, environment
/// overrides, timeout, and cooperative cancellation that kills the whole process tree.
/// </summary>
public sealed class ProcessRunner(ILogger<ProcessRunner> logger) : IProcessRunner
{
    #region Public Methods

    public async Task<ProcessResult> Run(ProcessRequest request, CancellationToken cancellationToken = default)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = request.FileName,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            RedirectStandardInput = request.StandardInput is not null,
            UseShellExecute = false,
            CreateNoWindow = true,
            WorkingDirectory = request.WorkingDirectory ?? string.Empty,
            // GenieX prints U+2502 box tables (e.g. `geniex list`). Force UTF-8 decoding so the parser
            // sees the real glyphs regardless of the console's active code page — otherwise the table
            // mis-decodes and the list parser silently returns zero models.
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8
        };

        foreach (var argument in request.Arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }

        foreach (var (key, value) in request.Environment)
        {
            startInfo.Environment[key] = value;
        }

        using var process = new Process { StartInfo = startInfo };
        var output = new StringBuilder();
        var error = new StringBuilder();

        process.OutputDataReceived += (_, e) => Capture(e.Data, output, request.OnOutputLine);
        process.ErrorDataReceived += (_, e) => Capture(e.Data, error, request.OnErrorLine);

        try
        {
            process.Start();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to start process {FileName}", request.FileName);
            return new ProcessResult { Started = false, StandardError = ex.Message, ExitCode = -1 };
        }

        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        if (request.StandardInput is not null)
        {
            // A child that dies before it drains stdin makes the write throw; that is a run outcome,
            // not a crash, so swallow it and let WaitForExit surface the real exit code.
            try
            {
                await process.StandardInput.WriteAsync(request.StandardInput);
                process.StandardInput.Close();
            }
            catch (IOException ex)
            {
                logger.LogWarning(ex, "Could not write stdin to {FileName}; the process may have exited early", request.FileName);
            }
        }

        using var timeoutSource = new CancellationTokenSource();
        if (request.Timeout is { } timeout)
        {
            timeoutSource.CancelAfter(timeout);
        }

        using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeoutSource.Token);

        try
        {
            await process.WaitForExitAsync(linked.Token);
            return new ProcessResult
            {
                ExitCode = process.ExitCode,
                StandardOutput = output.ToString(),
                StandardError = error.ToString()
            };
        }
        catch (OperationCanceledException)
        {
            KillTree(process);
            var timedOut = timeoutSource.IsCancellationRequested;
            return new ProcessResult
            {
                ExitCode = -1,
                StandardOutput = output.ToString(),
                StandardError = error.ToString(),
                TimedOut = timedOut
            };
        }
    }

    #endregion

    #region Private Methods

    private static void Capture(string? line, StringBuilder buffer, Action<string>? callback)
    {
        if (line is null)
        {
            return;
        }

        buffer.AppendLine(line);
        callback?.Invoke(line);
    }

    private void KillTree(Process process)
    {
        try
        {
            if (!process.HasExited)
            {
                process.Kill(entireProcessTree: true);
            }
        }
        catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            logger.LogWarning(ex, "Could not kill process tree for {FileName}", process.StartInfo.FileName);
        }
    }

    #endregion
}
