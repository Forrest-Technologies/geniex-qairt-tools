namespace QairtTui.Infrastructure.Persistence;


/// <summary>
/// Hardened JSON read/write: creates parent directories, deserializes tolerantly, and writes
/// atomically via a temp file + replace so a crash mid-write can never corrupt the target
/// (the failure mode the PowerShell version repeatedly hit).
/// </summary>
public sealed class JsonFileStore(ILogger<JsonFileStore> logger)
{
    #region Public Methods

    public async Task<T?> Read<T>(string path, CancellationToken cancellationToken = default)
        where T : class
    {
        if (!File.Exists(path))
        {
            return null;
        }

        try
        {
            await using var stream = File.OpenRead(path);
            return await JsonSerializer.DeserializeAsync<T>(stream, GqtJson.Options, cancellationToken);
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            logger.LogWarning(ex, "Could not read {Path}; treating as absent", path);
            return null;
        }
    }

    public async Task Write<T>(string path, T value, CancellationToken cancellationToken = default)
    {
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var tempPath = $"{path}.{Guid.NewGuid():N}.tmp";
        try
        {
            await using (var stream = File.Create(tempPath))
            {
                await JsonSerializer.SerializeAsync(stream, value, GqtJson.Options, cancellationToken);
            }

            ReplaceFile(tempPath, path);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to write {Path}", path);
            TryDelete(tempPath);
            throw;
        }
    }

    #endregion

    #region Private Methods

    private static void ReplaceFile(string tempPath, string path)
    {
        if (File.Exists(path))
        {
            File.Replace(tempPath, path, destinationBackupFileName: null, ignoreMetadataErrors: true);
        }
        else
        {
            File.Move(tempPath, path);
        }
    }

    private static void TryDelete(string path)
    {
        try
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
        catch (IOException)
        {
            // Best-effort cleanup of the temp file; nothing actionable if it fails.
        }
    }

    #endregion
}
