namespace QairtTui.App;


/// <summary>
/// Entry point. Verifies an interactive terminal, builds the composition root, loads settings, and
/// hands control to the shell.
/// </summary>
public static class Program
{
    #region Public Methods

    public static async Task<int> Main()
    {
        if (Console.IsInputRedirected || Console.IsOutputRedirected)
        {
            await Console.Error.WriteLineAsync("The gqt console needs an interactive terminal. Run it directly.");
            return 1;
        }

        Console.OutputEncoding = System.Text.Encoding.UTF8;

        using var provider = ServiceConfiguration.Build();
        await provider.GetRequiredService<ISettingsService>().Load();

        var shell = provider.GetRequiredService<AppShell>();
        return await shell.Start();
    }

    #endregion
}
