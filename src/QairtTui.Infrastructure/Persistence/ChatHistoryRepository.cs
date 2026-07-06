namespace QairtTui.Infrastructure.Persistence;


public sealed class ChatHistoryRepository(IAppPaths paths, JsonFileStore store) : IChatHistoryRepository
{
    #region Private Fields

    private const int MaxEntries = 200;

    // Serializes the load-modify-save so concurrent additions never race and lose entries.
    private readonly SemaphoreSlim gate = new(1, 1);

    #endregion

    #region Public Methods

    public async Task<IReadOnlyList<string>> Load(CancellationToken cancellationToken = default) =>
        await store.Read<List<string>>(paths.ChatHistoryFile, cancellationToken) ?? [];

    public async Task Add(string prompt, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(prompt))
        {
            return;
        }

        await gate.WaitAsync(cancellationToken);
        try
        {
            var history = (await Load(cancellationToken)).ToList();

            // Skip consecutive duplicates, then cap to the most recent MaxEntries.
            if (history.Count > 0 && string.Equals(history[^1], prompt, StringComparison.Ordinal))
            {
                return;
            }

            history.Add(prompt);
            if (history.Count > MaxEntries)
            {
                history.RemoveRange(0, history.Count - MaxEntries);
            }

            await store.Write(paths.ChatHistoryFile, history, cancellationToken);
        }
        finally
        {
            gate.Release();
        }
    }

    #endregion
}
