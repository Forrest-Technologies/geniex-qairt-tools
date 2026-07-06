namespace QairtTui.Repositories;


/// <summary>
/// Resolves every on-disk location the console uses. Centralized so the whole app agrees on
/// where settings, caches, logs, transcripts, and bundles live (all under ~/.gqt).
/// </summary>
public interface IAppPaths
{
    #region Properties

    string GqtDirectory { get; }

    string SettingsFile { get; }

    string ServerStateFile { get; }

    string ChatHistoryFile { get; }

    string LogsDirectory { get; }

    string ErrorLogFile { get; }

    string TranscriptsDirectory { get; }

    string DataDirectory { get; }

    string CatalogCacheFile { get; }

    string BenchmarksFile { get; }

    string BundlesDirectory { get; }

    /// <summary>Manifest of registered shelves and offloaded models (offload.json).</summary>
    string OffloadManifestFile { get; }

    #endregion

    #region Public Methods

    /// <summary>Creates the base directory tree if it does not yet exist.</summary>
    void EnsureDirectories();

    #endregion
}
