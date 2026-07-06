namespace QairtTui.Repositories;


/// <summary>
/// Shared prompt-input history across all chat sessions (~/.gqt/chat-history.json, max 200).
/// </summary>
public interface IChatHistoryRepository
{
    #region Public Methods

    Task<IReadOnlyList<string>> Load(CancellationToken cancellationToken = default);

    Task Add(string prompt, CancellationToken cancellationToken = default);

    #endregion
}
