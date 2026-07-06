namespace QairtTui.App.Screens;


/// <summary>
/// The server dashboard: live status, start/stop/restart, test chat, model list, and log viewer.
/// Mirrors Show-ServerScreen.
/// </summary>
public sealed class ServerScreen(IServerService server, ISettingsService settings, ScreenFactory screens) : IScreen
{
    #region Private Fields

    private Navigator? navigator;
    private ServerStatus? status;

    #endregion

    #region Properties

    public string Crumb => "Server";

    #endregion

    #region Public Methods

    public async Task Build(Navigator nav)
    {
        navigator = nav;

        var loading = Controls.Markup(Styles.Dim($"{Styles.Ic.Bolt} Checking server…")).Build();
        nav.Window.AddControl(loading);

        status = await server.GetStatus();
        nav.Window.RemoveContent(loading);

        var panel = Controls.ScrollablePanel().WithVerticalScroll(ScrollMode.Scroll).AddControl(Ui.Markup(RenderStatus(status))).Build();
        nav.Window.AddControl(panel);
        nav.Window.AddControl(Controls.Markup(ActionsHint(status)).Build());
        nav.Window.FocusControl(panel);
    }

    public bool HandleKey(ConsoleKeyInfo key)
    {
        if (navigator is null || status is null)
        {
            return false;
        }

        var pressed = char.ToLowerInvariant(key.KeyChar);

        if (status is { PortOpen: true, Mine: true })
        {
            switch (pressed)
            {
                case 't':
                    TestChat();
                    return true;
                case 'm':
                    ShowModels();
                    return true;
                case 'l':
                    ShowLog();
                    return true;
                case 'x':
                    StopServer();
                    return true;
                case 'b':
                    RestartServer();
                    return true;
            }
        }
        else if (!status.PortOpen && pressed == 's')
        {
            StartServer();
            return true;
        }

        if (status.PortOpen && pressed == 'o')
        {
            Ui.OpenUrl(status.Endpoint.BaseUrl);
            return true;
        }

        switch (pressed)
        {
            case 'c':
                Configure();
                return true;
            case 'r':
                navigator.RunGuarded(navigator.Refresh, Crumb);
                return true;
            default:
                return false;
        }
    }

    #endregion

    #region Private Methods

    private void StartServer()
    {
        navigator!.RunGuarded(async () =>
        {
            var result = await Dialogs.RunWithProgressAsync(navigator.System, "Starting server", "Launching geniex serve…",
                async (cancellationToken, _) => await server.Start(cancellationToken));
            ReportServerAction(result, "Server started");
            await navigator.Refresh();
        }, Crumb);
    }

    private void StopServer()
    {
        navigator!.RunGuarded(async () =>
        {
            if (!await Ui.Confirm(navigator.System, "Stop server", "Stop the running server?"))
            {
                return;
            }

            var result = await Dialogs.RunWithProgressAsync(navigator.System, "Stopping server", "Shutting down…",
                async (cancellationToken, _) => await server.Stop(cancellationToken));
            ReportServerAction(result, "Server stopped");
            await navigator.Refresh();
        }, Crumb);
    }

    private void RestartServer()
    {
        navigator!.RunGuarded(async () =>
        {
            var result = await Dialogs.RunWithProgressAsync(navigator.System, "Restarting server", "Restarting…",
                async (cancellationToken, _) =>
                {
                    await server.Stop(cancellationToken);
                    return await server.Start(cancellationToken);
                });
            ReportServerAction(result, "Server restarted");
            await navigator.Refresh();
        }, Crumb);
    }

    private void TestChat()
    {
        navigator!.RunGuarded(async () =>
        {
            var models = status?.Models ?? [];
            if (models.Count == 0)
            {
                if (await Ui.Confirm(navigator.System, "Test chat",
                        "No served models yet — send a chat to load one on demand. Jump to chat now?"))
                {
                    await navigator.Push(screens.Create<ChatEntryScreen>());
                }

                return;
            }

            var index = await SelectDialog.Show(navigator.System, "Test which model?", models);
            if (index is not int i)
            {
                return;
            }

            var result = await Dialogs.RunWithProgressAsync(navigator.System, "Testing", $"Asking {models[i]} to say OK…",
                async (cancellationToken, _) => await server.SendTestChat(models[i], cancellationToken));

            await Ui.Message(navigator.System, "Test chat",
                result.Succeeded ? $"Reply:\n\n{result.Value}" : $"Failed: {result.Error}");
        }, Crumb);
    }

    private void ShowModels()
    {
        navigator!.RunGuarded(async () =>
        {
            var models = status?.Models ?? [];
            var text = models.Count > 0 ? string.Join('\n', models) : "(none loaded yet)";
            await TextViewer.Show(navigator.System, "Served models", text);
        }, Crumb);
    }

    private void ShowLog()
    {
        navigator!.RunGuarded(async () =>
        {
            var logPath = status?.State?.LogPath;
            if (string.IsNullOrEmpty(logPath) || !File.Exists(logPath))
            {
                await Ui.Message(navigator.System, "Server log", "No server log is available.");
                return;
            }

            var text = string.Join('\n', (await File.ReadAllLinesAsync(logPath)).TakeLast(400));
            await TextViewer.Show(navigator.System, "Server log", text);
        }, Crumb);
    }

    private void Configure()
    {
        navigator!.RunGuarded(async () =>
        {
            await ServerConfigFlow.Edit(navigator.System, settings, server);
            await navigator.Refresh();
        }, Crumb);
    }

    private void ReportServerAction(Result result, string successMessage)
    {
        navigator!.System.ToastService.Show(
            result.Succeeded ? successMessage : result.Error ?? "Action failed",
            result.Succeeded ? NotificationSeverity.Success : NotificationSeverity.Danger);
    }

    private string RenderStatus(ServerStatus state)
    {
        var lines = new List<string>();

        if (state.PortOpen)
        {
            lines.Add($"{Styles.Ok($"{Styles.Ic.Server} RUNNING")}   {Styles.Accent(state.Endpoint.BaseUrl)}");
            var owner = state.Mine ? Styles.Dim("started by this console") : Styles.Warn("started outside this console");
            lines.Add($"   {Styles.Muted("pid")} {Styles.Info(state.State?.Pid.ToString() ?? "?")}   {owner}");

            if (state.Mine && state.State is { } serverState)
            {
                lines.Add($"   {Styles.Muted("bind")} {Styles.Info(serverState.Bind)}   {Styles.Muted("keep-alive")} {Styles.Info($"{serverState.KeepAlive}s")}");
                if (serverState.Bind == "0.0.0.0")
                {
                    lines.Add(string.Empty);
                    lines.Add(Styles.Heading("LAN URLs:"));
                    foreach (var url in server.GetLanUrls())
                    {
                        lines.Add($"   {Styles.Accent(url)}");
                    }
                }
            }

            lines.Add($"   {Styles.Muted("served models")} {Styles.Info((state.Models?.Count ?? 0).ToString())}");
        }
        else
        {
            lines.Add($"{Styles.Dim($"{Styles.Ic.DotOff} STOPPED")}   {Styles.Muted("configured")} {Styles.Info($"{state.Endpoint.Bind}:{state.Endpoint.Port}")}   {Styles.Muted("keep-alive")} {Styles.Info($"{settings.Current.ServerKeepAlive}s")}");
        }

        lines.Add(string.Empty);
        lines.Add(Styles.Dim("Any API key is accepted. Keep the bind on 127.0.0.1 unless your LAN is trusted."));
        return string.Join('\n', lines);
    }

    private static string ActionsHint(ServerStatus state)
    {
        if (state is { PortOpen: true, Mine: true })
        {
            return Styles.Hints(("t", "test"), ("m", "models"), ("l", "log"), ("o", "open"), ("x", "stop"), ("b", "restart"), ("c", "configure"), ("r", "refresh"));
        }

        if (!state.PortOpen)
        {
            return Styles.Hints(("s", "start"), ("c", "configure"), ("r", "refresh"));
        }

        return Styles.Hints(("o", "open"), ("c", "configure"), ("r", "refresh"));
    }

    #endregion
}
