namespace QairtTui.Infrastructure.Persistence;


/// <summary>
/// Resolves every on-disk location under ~/.gqt (overridable for tests via the constructor).
/// User-writable and cwd-independent so the console works no matter where it is launched from.
/// </summary>
public sealed class AppPaths : IAppPaths
{
    #region Private Fields

    private readonly string root;

    #endregion

    #region Constructors

    public AppPaths(string? rootOverride = null)
    {
        root = rootOverride
            ?? Environment.GetEnvironmentVariable("GQT_HOME")
            ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".gqt");
    }

    #endregion

    #region Properties

    public string GqtDirectory => root;

    public string SettingsFile => Path.Combine(root, "settings.json");

    public string ServerStateFile => Path.Combine(root, "server.json");

    public string ChatHistoryFile => Path.Combine(root, "chat-history.json");

    public string LogsDirectory => Path.Combine(root, "logs");

    public string ErrorLogFile => Path.Combine(LogsDirectory, "error.log");

    public string TranscriptsDirectory => Path.Combine(root, "transcripts");

    public string DataDirectory => Path.Combine(root, "data");

    public string CatalogCacheFile => Path.Combine(DataDirectory, "catalog-cache.json");

    public string BenchmarksFile => Path.Combine(DataDirectory, "benchmarks.json");

    public string BundlesDirectory => Path.Combine(root, "bundles");

    public string OffloadManifestFile => Path.Combine(root, "offload.json");

    #endregion

    #region Public Methods

    public void EnsureDirectories()
    {
        Directory.CreateDirectory(root);
        Directory.CreateDirectory(LogsDirectory);
        Directory.CreateDirectory(TranscriptsDirectory);
        Directory.CreateDirectory(DataDirectory);
        Directory.CreateDirectory(BundlesDirectory);
    }

    #endregion
}
