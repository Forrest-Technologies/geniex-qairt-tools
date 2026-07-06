namespace QairtTui.App.Screens;


/// <summary>
/// The home screen: the whole pipeline in one keyed list. Mirrors Show-MainScreen, including the
/// re-keyed layout (7=Benchmarks, 8=Convert, 9=Doctor, 0=Settings) and the Esc-confirms-quit flow.
/// </summary>
public sealed class MainMenuScreen(ISettingsAccessor settings, ScreenFactory screens) : IScreen
{
    #region Private Fields

    private readonly List<MenuEntry> entries =
    [
        new('1', Styles.Ic.Chip, "Find NPU-ready models", "Qualcomm catalog ranked for your chipset", () => screens.Create<FindScreen>()),
        new('2', Styles.Ic.Search, "Search HuggingFace", "search + trending + newest GGUF, readiness-checked", () => screens.Create<SearchScreen>()),
        new('3', Styles.Ic.Doc, "Check a model id", "bundle / GGUF / not-runnable verdict + fixes", () => screens.Create<CheckScreen>()),
        new('4', Styles.Ic.Model, "My models", "downloaded models: sizes, RAM fit, delete", () => screens.Create<MyModelsScreen>()),
        new('s', Styles.Ic.Doc, "Storage", "offload big models to a drive/NAS, bring them back", () => screens.Create<StorageScreen>()),
        new('5', Styles.Ic.Chat, "Chat", "streaming chat in this console, local NPU or remote API", () => screens.Create<ChatEntryScreen>()),
        new('6', Styles.Ic.Server, "Server", "OpenAI endpoint — bind IP, keep-alive, logs", () => screens.Create<ServerScreen>()),
        new('7', Styles.Ic.Bolt, "Benchmarks", "measure tok/s per model, compare runs", () => screens.Create<BenchScreen>()),
        new('8', Styles.Ic.Arrow, "Convert a model", "local GGUF (no account) or cloud w4a16 (max perf)", () => screens.Create<ConvertScreen>()),
        new('9', Styles.Ic.Gear, "Setup & doctor", "toolchain checks + network diagnostics", () => screens.Create<DoctorScreen>()),
        new('0', Styles.Ic.Gear, "Settings", "HF token, endpoints, server, chat defaults", () => screens.Create<SettingsScreen>()),
        new('?', Styles.Ic.Doc, "Help", "keys, scrolling, chat commands", () => screens.Create<HelpScreen>())
    ];

    private Navigator? navigator;

    #endregion

    #region Properties

    public string Crumb => "Home";

    #endregion

    #region Public Methods

    public Task Build(Navigator nav)
    {
        navigator = nav;

        nav.Window.AddControl(Controls.Figlet("GQT").Small().WithColor(QairtTui.App.Shell.Palette.Mint).Build());
        nav.Window.AddControl(Ui.Markup($"{Styles.Dim("HuggingFace models → Snapdragon X2 Elite NPU")}\n"));

        var items = entries
            .Select(e => new ListItem($"{Styles.Key(e.Key.ToString())}  {Styles.Accent(e.Icon)}  {Styles.Body(e.Label)}   {Styles.Dim(e.Hint)}") { Tag = e })
            .ToList();

        var list = new ListControl(Styles.Title("What do you want to do?"), items) { ScrollbarVisibility = ScrollbarVisibility.Auto };
        list.ItemActivated += (_, item) => Open(item.Tag as MenuEntry);

        nav.Window.AddControl(list);
        var recents = settings.Current.RecentModels;
        nav.Window.AddControl(Controls.Markup(
            Styles.Muted("The whole pipeline in one place: search → check → download → chat → serve → measure.") +
            (recents.Count > 0 ? $"\n{Styles.Hints(("r", $"recent models ({recents.Count})"))}" : string.Empty)).Build());
        nav.Window.FocusControl(list);

        return Task.CompletedTask;
    }

    public bool HandleKey(ConsoleKeyInfo key)
    {
        if (navigator is null)
        {
            return false;
        }

        if (key.Key == ConsoleKey.Escape || char.ToLowerInvariant(key.KeyChar) == 'q')
        {
            navigator.RunGuarded(ConfirmQuit, "Quit");
            return true;
        }

        if (char.ToLowerInvariant(key.KeyChar) == 'r' && settings.Current.RecentModels.Count > 0)
        {
            navigator.RunGuarded(OpenRecent, "Recent models");
            return true;
        }

        var match = entries.FirstOrDefault(e => e.Key == char.ToLowerInvariant(key.KeyChar));
        if (match is not null)
        {
            Open(match);
            return true;
        }

        return false;
    }

    #endregion

    #region Private Methods

    private void Open(MenuEntry? entry)
    {
        if (entry is not null && navigator is not null)
        {
            navigator.RunGuarded(() => navigator.Push(entry.Factory()), entry.Label);
        }
    }

    private async Task OpenRecent()
    {
        if (navigator is null)
        {
            return;
        }

        var recents = settings.Current.RecentModels;
        var index = await SelectDialog.Show(navigator.System, "Recent models", recents);
        if (index is int i)
        {
            await navigator.Push(screens.Create(typeof(ModelActionScreen), recents[i]));
        }
    }

    private async Task ConfirmQuit()
    {
        if (navigator is null)
        {
            return;
        }

        if (await Dialogs.ConfirmAsync(navigator.System, "Quit", "Leave the gqt console?", ok: "Quit", cancel: "Stay"))
        {
            navigator.Quit();
        }
    }

    #endregion

    #region Nested Types

    private sealed record MenuEntry(char Key, string Icon, string Label, string Hint, Func<IScreen> Factory);

    #endregion
}
