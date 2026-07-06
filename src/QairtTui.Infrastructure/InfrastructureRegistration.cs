namespace QairtTui.Infrastructure;


/// <summary>
/// Composition helpers that register the persistence + logging implementations behind their
/// repository contracts. Fluent extension in place of a factory, per house style.
/// </summary>
public static class InfrastructureRegistration
{
    #region Public Methods

    public static IServiceCollection AddQairtInfrastructure(this IServiceCollection services, string? rootOverride = null)
    {
        services.TryAddSingleton<IAppPaths>(new AppPaths(rootOverride));
        services.AddSingleton<JsonFileStore>();

        services.AddSingleton<ISettingsRepository, SettingsRepository>();
        services.AddSingleton<IServerStateRepository, ServerStateRepository>();
        services.AddSingleton<ICatalogCacheRepository, CatalogCacheRepository>();
        services.AddSingleton<IBenchmarkRepository, BenchmarkRepository>();
        services.AddSingleton<IChatHistoryRepository, ChatHistoryRepository>();
        services.AddSingleton<ITranscriptWriter, TranscriptWriter>();
        services.AddSingleton<IChipsetCatalogRepository, ChipsetCatalogRepository>();
        services.AddSingleton<IOffloadManifestRepository, OffloadManifestRepository>();
        services.AddSingleton<ICrashLog, CrashLog>();

        return services;
    }

    #endregion
}
