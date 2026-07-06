namespace QairtTui.Infrastructure.Persistence;


public sealed class SettingsRepository(IAppPaths paths, JsonFileStore store) : ISettingsRepository
{
    #region Public Methods

    public async Task<AppSettings> Load(CancellationToken cancellationToken = default) =>
        await store.Read<AppSettings>(paths.SettingsFile, cancellationToken) ?? new AppSettings();

    public Task Save(AppSettings settings, CancellationToken cancellationToken = default) =>
        store.Write(paths.SettingsFile, settings, cancellationToken);

    #endregion
}
