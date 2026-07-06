namespace QairtTui.Models;


/// <summary>
/// State of the hidden GenieX server the console manages (~/.gqt/server.json).
/// Deleted when the server is stopped.
/// </summary>
public sealed record ServerState
{
    #region Properties

    public required int Pid { get; init; }

    public required string Bind { get; init; }

    public required int Port { get; init; }

    public required int KeepAlive { get; init; }

    public DateTimeOffset StartedAt { get; init; }

    public string LogPath { get; init; } = string.Empty;

    #endregion
}
