namespace QairtTui.Infrastructure.Persistence;


/// <summary>
/// Writes chat transcripts to ~/.gqt/transcripts. Uses the same atomic temp-file + replace pattern as
/// JsonFileStore so a crash mid-write can never leave a half-written .md behind.
/// </summary>
public sealed class TranscriptWriter(IAppPaths paths) : ITranscriptWriter
{
    #region Public Methods

    public async Task<string> Save(string markdown, CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(paths.TranscriptsDirectory);
        var fileName = $"chat-{DateTime.Now:yyyyMMdd-HHmmss}.md";
        var fullPath = Path.Combine(paths.TranscriptsDirectory, fileName);

        var tempPath = $"{fullPath}.{Guid.NewGuid():N}.tmp";
        try
        {
            await File.WriteAllTextAsync(tempPath, markdown, cancellationToken);
            ReplaceFile(tempPath, fullPath);
        }
        catch
        {
            TryDelete(tempPath);
            throw;
        }

        return fullPath;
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
