namespace QairtTui.Services;


/// <summary>
/// Resolves how to invoke the GenieX runtime on this machine and where its model store lives.
/// Mirrors the PowerShell Test-Cmd / Invoke-Geniex fallback: prefer the `geniex` executable,
/// otherwise fall back to `python -m geniex`.
/// </summary>
public interface IGeniexEnvironment
{
    #region Properties

    bool IsGeniexAvailable { get; }

    bool IsPythonAvailable { get; }

    /// <summary>Directory GenieX caches pulled models in (GENIEX_DATADIR override, else ~/.cache/geniex/models).</summary>
    string ModelStoreDirectory { get; }

    #endregion

    #region Public Methods

    /// <summary>
    /// Builds a full argv (executable first) for a GenieX sub-command, choosing the geniex
    /// executable when present or python -m geniex otherwise. Returns null when neither exists.
    /// </summary>
    IReadOnlyList<string>? BuildInvocation(IReadOnlyList<string> geniexArgs);

    #endregion
}


public sealed class GeniexEnvironment(ILogger<GeniexEnvironment> logger) : IGeniexEnvironment
{
    #region Private Fields

    private readonly Lazy<string?> geniexPath = new(() => ResolveOnPath("geniex"));
    private readonly Lazy<string?> pythonPath = new(() => ResolveOnPath("python"));

    #endregion

    #region Properties

    public bool IsGeniexAvailable => geniexPath.Value is not null;

    public bool IsPythonAvailable => pythonPath.Value is not null;

    public string ModelStoreDirectory
    {
        get
        {
            var overrideDir = Environment.GetEnvironmentVariable("GENIEX_DATADIR");
            if (!string.IsNullOrWhiteSpace(overrideDir))
            {
                return Path.Combine(overrideDir, "models");
            }

            var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            return Path.Combine(home, ".cache", "geniex", "models");
        }
    }

    #endregion

    #region Public Methods

    public IReadOnlyList<string>? BuildInvocation(IReadOnlyList<string> geniexArgs)
    {
        if (geniexPath.Value is { } geniex)
        {
            return [geniex, .. geniexArgs];
        }

        if (pythonPath.Value is { } python)
        {
            return [python, "-m", "geniex", .. geniexArgs];
        }

        logger.LogWarning("Neither the geniex executable nor python were found on PATH");
        return null;
    }

    #endregion

    #region Private Methods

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

    #endregion
}
