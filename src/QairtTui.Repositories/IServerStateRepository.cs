namespace QairtTui.Repositories;


/// <summary>
/// Persists the hidden server's state (~/.gqt/server.json), or null when no server is tracked.
/// </summary>
public interface IServerStateRepository
{
    #region Public Methods

    Task<ServerState?> Load(CancellationToken cancellationToken = default);

    Task Save(ServerState state, CancellationToken cancellationToken = default);

    Task Delete(CancellationToken cancellationToken = default);

    #endregion
}
