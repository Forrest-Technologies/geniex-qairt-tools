namespace QairtTui.App.Screens;


/// <summary>
/// Local bundles under ~/.gqt/bundles (downloaded QNN bundles and converted GGUF dirs). Mirrors
/// Show-BundlesScreen: chat with a bundle (registers it with geniex), open the folder, or delete.
/// </summary>
public sealed class BundlesScreen(
    IAppPaths paths,
    IGeniexRunner geniex,
    IServerService server,
    ILogger<BundlesScreen> logger,
    ScreenFactory screens) : IScreen
{
    #region Private Fields

    private Navigator? navigator;

    #endregion

    #region Properties

    public string Crumb => "Bundles";

    #endregion

    #region Public Methods

    public Task Build(Navigator nav)
    {
        navigator = nav;
        var directory = paths.BundlesDirectory;

        var bundles = Directory.Exists(directory)
            ? Directory.GetDirectories(directory).Select(d => new DirectoryInfo(d)).OrderByDescending(d => d.LastWriteTime).ToList()
            : [];

        if (bundles.Count == 0)
        {
            nav.Window.AddControl(Ui.Markup(
                Styles.Empty($"No local bundles in {Ui.EscapeMarkup(directory)}.",
                    "Pull a QNN bundle or convert a GGUF to populate this list.")));
        }
        else
        {
            var items = bundles.Select(b =>
            {
                var isGguf = Directory.EnumerateFiles(b.FullName, "*.gguf", SearchOption.AllDirectories).Any();
                return new ListItem($"{Styles.Accent(Styles.Ic.Bundle)} {b.Name,-40} {Styles.Muted($"{(isGguf ? "gguf" : "bundle"),-6}")} {Styles.Dim($"{SizeText.Humanize(DirectorySize(b)),10}  {b.LastWriteTime:yyyy-MM-dd}")}")
                {
                    Tag = b.FullName
                };
            }).ToList();

            var list = new ListControl("Local bundles", items) { ScrollbarVisibility = ScrollbarVisibility.Auto };
            list.ItemActivated += (_, item) =>
            {
                if (item.Tag is string path)
                {
                    Manage(path);
                }
            };
            nav.Window.AddControl(list);
            nav.Window.FocusControl(list);
        }

        nav.Window.AddControl(Controls.Markup(Styles.Hints(("Enter", "manage"))).Build());
        return Task.CompletedTask;
    }

    #endregion

    #region Private Methods

    private void Manage(string path)
    {
        navigator!.RunGuarded(async () =>
        {
            var name = Path.GetFileName(path);
            var choice = await SelectDialog.Show(navigator.System, name, ["Chat with this bundle", "Open folder", "Delete"]);
            switch (choice)
            {
                case 0:
                    await ChatBundle(path, name);
                    break;
                case 1:
                    Ui.OpenUrl(path);
                    break;
                case 2:
                    if (await Ui.Confirm(navigator.System, "Delete", $"Delete '{name}'?"))
                    {
                        await DeleteBundle(path, name);
                    }

                    break;
            }
        }, Crumb);
    }

    private async Task ChatBundle(string path, string name)
    {
        var localId = $"local/{name}";
        var registration = await OutputRunner.Run(navigator!.System, $"Register {name}",
            async (output, cancellationToken) =>
            {
                var result = await geniex.Run(["pull", localId, "--local-path", path, "--skip-update"], output, cancellationToken: cancellationToken);
                return result.Succeeded ? Result.Ok() : Result.Fail($"Registration failed (exit {result.ExitCode}).");
            });

        if (registration.Succeeded)
        {
            await ChatLauncher.LaunchLocal(navigator, server, screens, localId);
        }
    }

    private async Task DeleteBundle(string path, string name)
    {
        // A bundle can be many GB of files; recursive delete blocks, so run it off the UI thread with
        // the same progress-dialog idiom the rest of the app uses for long filesystem work.
        // RunWithProgressAsync already runs the work on a background thread.
        var result = await Dialogs.RunWithProgressAsync(navigator!.System, "Delete", $"Removing {name}…",
            (_, _) =>
            {
                try
                {
                    Directory.Delete(path, recursive: true);
                    return Task.FromResult(Result.Ok());
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    logger.LogWarning(ex, "Could not delete bundle {Path}", path);
                    return Task.FromResult(Result.Fail($"Could not delete '{name}': {ex.Message}"));
                }
            });

        if (result is { Failed: true } failed)
        {
            await Ui.Message(navigator.System, "Delete", failed.Error ?? "Delete failed.");
        }

        await navigator.Refresh();
    }

    private long DirectorySize(DirectoryInfo directory)
    {
        try
        {
            return directory.EnumerateFiles("*", SearchOption.AllDirectories).Sum(f => f.Length);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            logger.LogWarning(ex, "Could not measure bundle directory {Path}", directory.FullName);
            return 0;
        }
    }

    #endregion
}
