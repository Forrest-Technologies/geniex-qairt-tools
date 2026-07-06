namespace QairtTui.Repositories;


/// <summary>
/// Appends human-readable crash entries to ~/.gqt/logs/error.log (surfaced by the Doctor screen).
/// </summary>
public interface ICrashLog
{
    #region Public Methods

    void Record(string where, Exception exception);

    #endregion
}
