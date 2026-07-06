namespace QairtTui.App.Composition;


/// <summary>
/// The composition root. Wires infrastructure, services, file logging, and the shell together.
/// Logging is directed to ~/.gqt/logs only — the console screen is owned by the TUI.
/// </summary>
public static class ServiceConfiguration
{
    #region Public Methods

    public static ServiceProvider Build()
    {
        var paths = new AppPaths();
        paths.EnsureDirectories();

        var services = new ServiceCollection();

        services.AddSingleton<IAppPaths>(paths);
        services.AddLogging(builder =>
        {
            builder.ClearProviders();
            builder.AddProvider(new FileLoggerProvider(paths, LogLevel.Information));
            builder.SetMinimumLevel(LogLevel.Information);
        });

        services.AddQairtInfrastructure();
        services.AddQairtServices();

        services.AddSingleton<ScreenFactory>();
        services.AddSingleton<HeaderStatus>();
        services.AddSingleton<AppShell>();

        return services.BuildServiceProvider();
    }

    #endregion
}
