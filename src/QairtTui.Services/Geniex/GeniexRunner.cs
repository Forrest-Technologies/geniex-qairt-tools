namespace QairtTui.Services.Geniex;


/// <summary>
/// Runs GenieX sub-commands, transparently choosing the `geniex` executable or `python -m geniex`.
/// Mirrors Invoke-Geniex / Invoke-GeniexCapture.
/// </summary>
public interface IGeniexRunner
{
    #region Properties

    bool IsAvailable { get; }

    #endregion

    #region Public Methods

    /// <summary>Runs a geniex command, streaming each output line to <paramref name="onOutput"/> if given.</summary>
    Task<ProcessResult> Run(
        IReadOnlyList<string> geniexArgs,
        Action<string>? onOutput = null,
        string? standardInput = null,
        TimeSpan? timeout = null,
        CancellationToken cancellationToken = default);

    /// <summary>Runs a geniex command and returns its captured output (no streaming).</summary>
    Task<ProcessResult> Capture(IReadOnlyList<string> geniexArgs, CancellationToken cancellationToken = default);

    #endregion
}


public sealed class GeniexRunner(IGeniexEnvironment environment, IProcessRunner runner) : IGeniexRunner
{
    #region Properties

    public bool IsAvailable => environment.IsGeniexAvailable || environment.IsPythonAvailable;

    #endregion

    #region Public Methods

    public Task<ProcessResult> Run(
        IReadOnlyList<string> geniexArgs,
        Action<string>? onOutput = null,
        string? standardInput = null,
        TimeSpan? timeout = null,
        CancellationToken cancellationToken = default)
    {
        var invocation = environment.BuildInvocation(geniexArgs);
        if (invocation is null)
        {
            return Task.FromResult(new ProcessResult
            {
                Started = false,
                ExitCode = -1,
                StandardError = "GenieX not found. Neither the geniex executable nor python is on PATH."
            });
        }

        var request = new ProcessRequest
        {
            FileName = invocation[0],
            Arguments = [.. invocation.Skip(1)],
            OnOutputLine = onOutput,
            OnErrorLine = onOutput,
            StandardInput = standardInput,
            Timeout = timeout
        };

        return runner.Run(request, cancellationToken);
    }

    public Task<ProcessResult> Capture(IReadOnlyList<string> geniexArgs, CancellationToken cancellationToken = default) =>
        Run(geniexArgs, cancellationToken: cancellationToken);

    #endregion
}
