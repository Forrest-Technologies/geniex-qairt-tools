namespace QairtTui.App.Widgets;


/// <summary>
/// Interactive editor for the server bind address, port, and keep-alive. Shared by the Server and
/// Settings screens. Offers to restart a running (owned) server after a change. Mirrors Show-ServerConfig.
/// </summary>
public static class ServerConfigFlow
{
    #region Public Methods

    public static async Task Edit(ConsoleWindowSystem system, ISettingsService settings, IServerService server)
    {
        var current = settings.Current;
        var choice = await SelectDialog.Show(
            system,
            "Server config",
            ["Bind address", "Port", "Keep-alive", "Back"],
            prompt: Styles.Muted($"current {Styles.Info($"{current.ServerBind}:{current.ServerPort}")}, keep-alive {Styles.Info($"{current.ServerKeepAlive}s")}"));

        var changed = choice switch
        {
            0 => await EditBind(system, settings),
            1 => await EditPort(system, settings),
            2 => await EditKeepAlive(system, settings),
            _ => false
        };

        if (changed)
        {
            system.ToastService.Show("Server config saved", NotificationSeverity.Success);
            await OfferRestart(system, server);
        }
    }

    #endregion

    #region Private Methods

    private static async Task<bool> EditBind(ConsoleWindowSystem system, ISettingsService settings)
    {
        var option = await SelectDialog.Show(system, "Bind address",
        [
            $"{Styles.Info("127.0.0.1")}  {Styles.Dim("(this machine only)")}",
            $"{Styles.Info("0.0.0.0")}  {Styles.Warn($"{Styles.Ic.Warn} LAN — no authentication!")}",
            $"{Styles.Info("custom IP…")}"
        ]);

        switch (option)
        {
            case 0:
                await settings.Update(s => s.ServerBind = "127.0.0.1");
                return true;
            case 1:
                await settings.Update(s => s.ServerBind = "0.0.0.0");
                return true;
            case 2:
                var ip = await Ui.Prompt(system, "Custom bind IP", "IPv4 address:", settings.Current.ServerBind);
                if (IsIpv4(ip))
                {
                    await settings.Update(s => s.ServerBind = ip!);
                    return true;
                }

                if (ip is not null)
                {
                    await Ui.Message(system, "Bind address", "That is not a valid IPv4 address.");
                }

                return false;
            default:
                return false;
        }
    }

    private static async Task<bool> EditPort(ConsoleWindowSystem system, ISettingsService settings)
    {
        var text = await Ui.Prompt(system, "Port", "1–65535:", settings.Current.ServerPort.ToString());
        if (int.TryParse(text, out var port) && port is >= 1 and <= 65535)
        {
            await settings.Update(s => s.ServerPort = port);
            return true;
        }

        return false;
    }

    private static async Task<bool> EditKeepAlive(ConsoleWindowSystem system, ISettingsService settings)
    {
        string[] presets = ["60", "300", "1800", "86400", "custom…"];
        var option = await SelectDialog.Show(system, "Keep-alive (idle unload seconds)", presets);
        if (option is null)
        {
            return false;
        }

        if (option < 4)
        {
            await settings.Update(s => s.ServerKeepAlive = int.Parse(presets[option.Value]));
            return true;
        }

        var text = await Ui.Prompt(system, "Keep-alive", "seconds:", settings.Current.ServerKeepAlive.ToString());
        if (int.TryParse(text, out var seconds) && seconds > 0)
        {
            await settings.Update(s => s.ServerKeepAlive = seconds);
            return true;
        }

        return false;
    }

    private static async Task OfferRestart(ConsoleWindowSystem system, IServerService server)
    {
        var status = await server.GetStatus();
        if (!status.PortOpen || !status.Mine
            || !await Ui.Confirm(system, "Restart", "Restart the running server with the new config?"))
        {
            return;
        }

        // Stop + start blocks (it waits for the port to close then reopen), so run it under the progress
        // dialog and only claim success if the server actually came back up on the new config.
        Result? result = await Dialogs.RunWithProgressAsync(system, "Restart", "Restarting the server…",
            async (cancellationToken, _) =>
            {
                await server.Stop(cancellationToken);
                return await server.Start(cancellationToken);
            });

        if (result is { Succeeded: true })
        {
            system.ToastService.Show("Server restarted", NotificationSeverity.Success);
        }
        else
        {
            await Ui.Message(system, "Restart", result?.Error ?? "The server did not restart cleanly.");
        }
    }

    private static bool IsIpv4(string? value)
    {
        if (value is null)
        {
            return false;
        }

        var parts = value.Split('.');
        return parts.Length == 4 && parts.All(p => byte.TryParse(p, out _));
    }

    #endregion
}
