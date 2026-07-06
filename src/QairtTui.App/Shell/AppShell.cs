namespace QairtTui.App.Shell;


/// <summary>
/// Owns the SharpConsoleUI system and the single full-screen window, wires the navigator and the
/// live header, and runs the blocking loop. Framework panels are off — the console draws its own
/// header so every row is under our control. Synchronization context is installed so screen code can
/// simply await service calls and update controls on the UI thread.
/// </summary>
public sealed class AppShell(
    ScreenFactory screens,
    HeaderStatus header,
    ICrashLog crashLog,
    ILoggerFactory loggerFactory)
{
    #region Public Methods

    public async Task<int> Start()
    {
        var system = new ConsoleWindowSystem(new NetConsoleDriver(RenderMode.Buffer), GqtTheme.Create(), BuildOptions());

        var window = new WindowBuilder(system)
            .WithTitle("gqt")
            .Maximized()
            .Movable(false)
            .Resizable(false)
            .Closable(false)
            .HideTitle()
            .WithPadding(1, 0)
            .Build();

        system.AddWindow(window);
        system.RegisterGlobalShortcut(ConsoleModifiers.Control, ConsoleKey.Q, () => system.RequestExit(0));

        var navigator = new Navigator(system, window, crashLog, loggerFactory.CreateLogger<Navigator>());
        await navigator.Root(screens.Create<MainMenuScreen>());

        using var cancellation = new CancellationTokenSource();
        _ = RunHeaderLoop(navigator, cancellation.Token);

        var exitCode = system.Run();
        cancellation.Cancel();
        return exitCode;
    }

    #endregion

    #region Private Methods

    private static ConsoleWindowSystemOptions BuildOptions() => new(
        InstallSynchronizationContext: true,
        ShowTopPanel: false,
        ShowBottomPanel: false);

    private async Task RunHeaderLoop(Navigator navigator, CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                navigator.SetStatus(await header.Build(cancellationToken));
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                navigator.SetStatus(Styles.Dim("gqt console"));
            }

            try
            {
                await Task.Delay(TimeSpan.FromSeconds(4), cancellationToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    #endregion
}
