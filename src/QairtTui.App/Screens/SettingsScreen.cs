namespace QairtTui.App.Screens;


/// <summary>
/// Settings hub. Mirrors Show-SettingsScreen: HF token (validated), chipset, compute, chat defaults,
/// server config, error log, and recents. Endpoints are managed from the Chat screen.
/// </summary>
public sealed class SettingsScreen(
    ISettingsService settings,
    IHuggingFaceClient huggingFace,
    IChipsetCatalogRepository chipsets,
    IServerService server,
    IAppPaths paths,
    ScreenFactory screens) : IScreen
{
    #region Private Fields

    private Navigator? navigator;

    // Cached whoami result for the token currently in settings, so rendering the row never makes a
    // fresh HTTP call — only EditToken (which already calls WhoAmI to validate) refreshes this.
    private string? whoAmICachedForToken;
    private string? whoAmICachedResult;

    #endregion

    #region Properties

    public string Crumb => "Settings";

    #endregion

    #region Public Methods

    public Task Build(Navigator nav)
    {
        navigator = nav;
        var current = settings.Current;

        List<(char Key, string Label, string Value)> rows =
        [
            ('h', "HuggingFace token", TokenRowValue(current.HfToken)),
            ('c', "Target chipset", current.Chipset.Replace("qualcomm-snapdragon-", string.Empty)),
            ('u', "Compute policy", current.Compute),
            ('m', "Max tokens", current.MaxTokens == 0 ? "default" : current.MaxTokens.ToString()),
            ('n', "Context size", current.Nctx == 0 ? "default" : current.Nctx.ToString()),
            ('t', "Temperature", string.IsNullOrEmpty(current.Temperature) ? "default" : current.Temperature),
            ('k', "Thinking mode", current.Think ? "on" : "off"),
            ('s', "Server config", $"{current.ServerBind}:{current.ServerPort}, keep-alive {current.ServerKeepAlive}s"),
            ('e', "Chat endpoints", $"{current.Endpoints.Count} configured"),
            ('l', "View error log", string.Empty),
            ('x', "Clear recent models", $"{current.RecentModels.Count} remembered")
        ];

        var items = rows
            .Select(r => new ListItem($"{Styles.Key(r.Key.ToString())}  {r.Label,-22} {Styles.Dim(r.Value)}") { Tag = r.Key })
            .ToList();

        var list = new ListControl("Settings", items) { ScrollbarVisibility = ScrollbarVisibility.Auto };
        list.ItemActivated += (_, item) =>
        {
            if (item.Tag is char key)
            {
                Trigger(key);
            }
        };

        nav.Window.AddControl(list);
        nav.Window.AddControl(Controls.Markup(
            Styles.Dim($"Saved to {Ui.EscapeMarkup(paths.SettingsFile)}. The HF token is also exported as HF_TOKEN / HUGGING_FACE_HUB_TOKEN.")).Build());
        nav.Window.FocusControl(list);
        return Task.CompletedTask;
    }

    public bool HandleKey(ConsoleKeyInfo key)
    {
        if (navigator is null)
        {
            return false;
        }

        return Trigger(char.ToLowerInvariant(key.KeyChar));
    }

    #endregion

    #region Private Methods

    private bool Trigger(char key)
    {
        switch (key)
        {
            case 'h':
                EditToken();
                return true;
            case 'c':
                EditChipset();
                return true;
            case 'u':
                EditCompute();
                return true;
            case 'm':
                EditInteger("Max tokens", "0 = geniex default:", () => settings.Current.MaxTokens, (s, v) => s.MaxTokens = v);
                return true;
            case 'n':
                EditInteger("Context size", "0 = geniex default:", () => settings.Current.Nctx, (s, v) => s.Nctx = v);
                return true;
            case 't':
                EditTemperature();
                return true;
            case 'k':
                navigator!.RunGuarded(async () => { await settings.Update(s => s.Think = !s.Think); await navigator.Refresh(); }, Crumb);
                return true;
            case 's':
                navigator!.RunGuarded(async () => { await ServerConfigFlow.Edit(navigator.System, settings, server); await navigator.Refresh(); }, Crumb);
                return true;
            case 'e':
                navigator!.RunGuarded(() => navigator.Push(screens.Create<EndpointsScreen>()), Crumb);
                return true;
            case 'l':
                ShowErrorLog();
                return true;
            case 'x':
                ClearRecents();
                return true;
            default:
                return false;
        }
    }

    private void EditToken()
    {
        navigator!.RunGuarded(async () =>
        {
            // Blank means "keep current" — never prefill the live token into the prompt, so it can't
            // linger visible or get accidentally re-submitted unchanged.
            var entered = await Ui.Prompt(navigator.System, "HuggingFace token", "Paste a new token (blank keeps the current one, 'clear' removes it):");
            if (string.IsNullOrEmpty(entered))
            {
                return;
            }

            if (string.Equals(entered.Trim(), "clear", StringComparison.OrdinalIgnoreCase))
            {
                await settings.Update(s => s.HfToken = string.Empty);
                whoAmICachedForToken = null;
                whoAmICachedResult = null;
                navigator.System.ToastService.Show("HF token removed", NotificationSeverity.Info);
                await navigator.Refresh();
                return;
            }

            await settings.Update(s => s.HfToken = TokenCleaner.Clean(entered));

            var who = await huggingFace.WhoAmI();
            whoAmICachedForToken = settings.Current.HfToken;
            whoAmICachedResult = who;
            navigator.System.ToastService.Show(
                who is not null ? $"Logged in as {who}" : "Token saved but rejected by HuggingFace",
                who is not null ? NotificationSeverity.Success : NotificationSeverity.Warning);

            await navigator.Refresh();
        }, Crumb);
    }

    private string TokenRowValue(string token)
    {
        var cleaned = TokenCleaner.Clean(token);
        if (string.IsNullOrEmpty(cleaned))
        {
            return "not set";
        }

        var masked = cleaned.Length > 4 ? $"{cleaned[..Math.Min(3, cleaned.Length)]}***{cleaned[^4..]}" : "***";
        if (whoAmICachedForToken == token)
        {
            return whoAmICachedResult is not null ? $"{masked} · validated as {whoAmICachedResult}" : $"{masked} · not validated";
        }

        return masked;
    }

    private void EditChipset()
    {
        navigator!.RunGuarded(async () =>
        {
            var catalog = await chipsets.GetCatalog();
            var options = catalog.Chipsets.Select(c => $"{c.Id}  ({string.Join("/", c.Aka)})").ToList();
            var current = catalog.Chipsets.ToList().FindIndex(c => c.Id == settings.Current.Chipset);
            var index = await SelectDialog.Show(navigator.System, "Target chipset", options, selectedIndex: Math.Max(0, current));
            if (index is int i)
            {
                await settings.Update(s => s.Chipset = catalog.Chipsets[i].Id);
                navigator.System.ToastService.Show("Chipset updated — catalog will refresh", NotificationSeverity.Success);
                await navigator.Refresh();
            }
        }, Crumb);
    }

    private void EditCompute()
    {
        navigator!.RunGuarded(async () =>
        {
            string[] values = ["auto", "npu", "hybrid", "gpu", "cpu"];
            List<string> options =
            [
                "auto (recommended — measured per model)",
                "npu   (force Hexagon — best for Q4_0 only)",
                "hybrid (spread across NPU + CPU)",
                "gpu   (force Adreno)",
                "cpu   (force Oryon)"
            ];

            var current = Array.IndexOf(values, settings.Current.Compute);
            var index = await SelectDialog.Show(navigator.System, "Compute policy", options, selectedIndex: Math.Max(0, current));
            if (index is int i)
            {
                await settings.Update(s => s.Compute = values[i]);
                await navigator.Refresh();
            }
        }, Crumb);
    }

    private void EditInteger(string title, string message, Func<int> read, Action<AppSettings, int> write)
    {
        navigator!.RunGuarded(async () =>
        {
            var text = await Ui.Prompt(navigator.System, title, message, read().ToString());
            if (text is null)
            {
                return;
            }

            var value = int.TryParse(text, out var parsed) && parsed > 0 ? parsed : 0;
            await settings.Update(s => write(s, value));
            await navigator.Refresh();
        }, Crumb);
    }

    private void EditTemperature()
    {
        navigator!.RunGuarded(async () =>
        {
            var text = await Ui.Prompt(navigator.System, "Temperature", "0–2 (blank for endpoint default):", settings.Current.Temperature);
            if (text is null)
            {
                return;
            }

            var value = double.TryParse(text, System.Globalization.CultureInfo.InvariantCulture, out var parsed) && parsed >= 0
                ? parsed.ToString(System.Globalization.CultureInfo.InvariantCulture)
                : string.Empty;

            await settings.Update(s => s.Temperature = value);
            await navigator.Refresh();
        }, Crumb);
    }

    private void ShowErrorLog()
    {
        navigator!.RunGuarded(async () =>
        {
            if (!File.Exists(paths.ErrorLogFile))
            {
                await Ui.Message(navigator.System, "Error log", "No errors have been logged. That's a good sign.");
                return;
            }

            var text = string.Join('\n', (await File.ReadAllLinesAsync(paths.ErrorLogFile)).TakeLast(400));
            await TextViewer.Show(navigator.System, "Error log", text);
        }, Crumb);
    }

    private void ClearRecents()
    {
        navigator!.RunGuarded(async () =>
        {
            if (await Ui.Confirm(navigator.System, "Clear recents", "Forget the recent model list?"))
            {
                await settings.Update(s => s.RecentModels = []);
                navigator.System.ToastService.Show("Recent models cleared", NotificationSeverity.Info);
                await navigator.Refresh();
            }
        }, Crumb);
    }

    #endregion
}
