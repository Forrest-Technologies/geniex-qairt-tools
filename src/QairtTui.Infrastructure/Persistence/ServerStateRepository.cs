namespace QairtTui.Infrastructure.Persistence;


public sealed class ServerStateRepository(IAppPaths paths, JsonFileStore store, ILogger<ServerStateRepository> logger)
    : IServerStateRepository
{
    #region Public Methods

    public Task<ServerState?> Load(CancellationToken cancellationToken = default) =>
        store.Read<ServerState>(paths.ServerStateFile, cancellationToken);

    public Task Save(ServerState state, CancellationToken cancellationToken = default) =>
        store.Write(paths.ServerStateFile, state, cancellationToken);

    public Task Delete(CancellationToken cancellationToken = default)
    {
        try
        {
            if (File.Exists(paths.ServerStateFile))
            {
                File.Delete(paths.ServerStateFile);
            }
        }
        catch (IOException ex)
        {
            logger.LogWarning(ex, "Could not delete server state file {Path}", paths.ServerStateFile);
        }

        return Task.CompletedTask;
    }

    #endregion
}
