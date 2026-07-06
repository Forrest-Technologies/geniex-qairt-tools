namespace QairtTui.Tests.App;


/// <summary>
/// Boots the real window system on the headless driver and builds the main menu, proving the shell
/// composes and renders without throwing — the closest we can get to launching the TUI in CI.
/// </summary>
public sealed class HeadlessSmokeTests : IDisposable
{
    #region Private Fields

    private readonly string home = Path.Combine(Path.GetTempPath(), $"gqt-smoke-{Guid.NewGuid():N}");
    private readonly string? previousHome = Environment.GetEnvironmentVariable("GQT_HOME");

    #endregion

    #region Constructors

    public HeadlessSmokeTests()
    {
        Environment.SetEnvironmentVariable("GQT_HOME", home);
    }

    #endregion

    #region Public Methods

    [Fact]
    public async Task Main_menu_boots_and_renders()
    {
        using var provider = ServiceConfiguration.Build();

        using var driver = new HeadlessConsoleDriver(120, 40);
        var system = new ConsoleWindowSystem(driver, GqtTheme.Create(),
            new ConsoleWindowSystemOptions(InstallSynchronizationContext: false, ShowTopPanel: true, ShowBottomPanel: true));

        var window = new WindowBuilder(system).WithTitle(" Home ").Maximized().Build();
        system.AddWindow(window);

        var navigator = new Navigator(system, window, provider.GetRequiredService<ICrashLog>(), NullLogger<Navigator>.Instance);
        await navigator.Root(provider.GetRequiredService<ScreenFactory>().Create<MainMenuScreen>());

        // Ticking the real compositor over the built screen must not throw.
        for (var tick = 0; tick < 3; tick++)
        {
            system.ProcessOnce();
        }

        Assert.True(window.GetControlsCount() > 0);
        Assert.Contains(window, system.Windows.Values);
    }

    public void Dispose()
    {
        Environment.SetEnvironmentVariable("GQT_HOME", previousHome);
        if (Directory.Exists(home))
        {
            Directory.Delete(home, recursive: true);
        }
    }

    #endregion
}
