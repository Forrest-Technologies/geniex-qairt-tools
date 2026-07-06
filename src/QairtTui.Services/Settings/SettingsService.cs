namespace QairtTui.Services.Settings;


/// <summary>
/// Read-only view of the current settings for services that only need to consult them.
/// </summary>
public interface ISettingsAccessor
{
    #region Properties

    AppSettings Current { get; }

    #endregion
}


/// <summary>
/// Owns the live settings instance (the C# analogue of the PowerShell $script:S), persists changes,
/// and keeps HF_TOKEN / HUGGING_FACE_HUB_TOKEN exported for every child process the console launches.
/// </summary>
public interface ISettingsService : ISettingsAccessor
{
    #region Public Methods

    Task Load(CancellationToken cancellationToken = default);

    Task Save(CancellationToken cancellationToken = default);

    /// <summary>Mutates the live settings, then persists and re-exports the token env.</summary>
    Task Update(Action<AppSettings> mutate, CancellationToken cancellationToken = default);

    void ApplyTokenEnvironment();

    #endregion

    #region Events

    event Action? Changed;

    #endregion
}


public sealed class SettingsService(ISettingsRepository repository, ILogger<SettingsService> logger) : ISettingsService
{
    #region Private Fields

    private AppSettings current = new();

    #endregion

    #region Properties

    public AppSettings Current => current;

    #endregion

    #region Events

    public event Action? Changed;

    #endregion

    #region Public Methods

    public async Task Load(CancellationToken cancellationToken = default)
    {
        current = await repository.Load(cancellationToken);
        ApplyTokenEnvironment();
        logger.LogInformation("Settings loaded for chipset {Chipset}", current.Chipset);
    }

    public async Task Save(CancellationToken cancellationToken = default)
    {
        await repository.Save(current, cancellationToken);
        ApplyTokenEnvironment();
        Changed?.Invoke();
    }

    public async Task Update(Action<AppSettings> mutate, CancellationToken cancellationToken = default)
    {
        mutate(current);
        await Save(cancellationToken);
    }

    public void ApplyTokenEnvironment()
    {
        var token = TokenCleaner.Clean(current.HfToken);
        var value = string.IsNullOrEmpty(token) ? null : token;
        Environment.SetEnvironmentVariable("HF_TOKEN", value);
        Environment.SetEnvironmentVariable("HUGGING_FACE_HUB_TOKEN", value);
    }

    #endregion
}
