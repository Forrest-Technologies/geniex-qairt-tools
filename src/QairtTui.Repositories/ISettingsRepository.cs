namespace QairtTui.Repositories;


/// <summary>
/// Loads and saves the user's settings (~/.gqt/settings.json).
/// </summary>
public interface ISettingsRepository
{
    #region Public Methods

    Task<AppSettings> Load(CancellationToken cancellationToken = default);

    Task Save(AppSettings settings, CancellationToken cancellationToken = default);

    #endregion
}
