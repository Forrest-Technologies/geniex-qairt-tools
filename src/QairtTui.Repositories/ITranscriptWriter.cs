namespace QairtTui.Repositories;


/// <summary>
/// Writes a chat transcript to ~/.gqt/transcripts and returns the file path.
/// </summary>
public interface ITranscriptWriter
{
    #region Public Methods

    Task<string> Save(string markdown, CancellationToken cancellationToken = default);

    #endregion
}
