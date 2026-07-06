using QairtTui.Services.Compute;

namespace QairtTui.App.Screens;


/// <summary>
/// Chooses where to chat (local NPU or a configured endpoint) and which model, then opens the chat.
/// Mirrors Show-ChatScreen + Select-ServedModel.
/// </summary>
public sealed class ChatEntryScreen(
    ISettingsService settings,
    IServerService server,
    IComputeAdvisorService advisor,
    IShootoutService shootout,
    IModelStoreService store,
    IMemoryInfo memory,
    ScreenFactory screens) : IScreen
{
    #region Properties

    public string Crumb => "Chat";

    #endregion

    #region Public Methods

    public async Task Build(Navigator nav)
    {
        nav.Window.AddControl(Controls.Markup(Styles.Dim($"{Styles.Ic.Bolt} Connecting…")).Build());

        var endpoints = settings.Current.Endpoints;
        var endpointChoice = 0;

        if (endpoints.Count > 0)
        {
            List<string> options = ["Local NPU  (this laptop — models load on demand)"];
            options.AddRange(endpoints.Select(e => $"{e.Name}  ({e.BaseUrl}){(string.IsNullOrEmpty(e.ApiKey) ? "" : "  [key]")}"));

            var index = await SelectDialog.Show(nav.System, "Where do you want to chat?", options);
            if (index is null)
            {
                await nav.Pop();
                return;
            }

            endpointChoice = index.Value;
        }

        if (endpointChoice == 0)
        {
            await StartLocal(nav);
        }
        else
        {
            await StartExternal(nav, endpoints[endpointChoice - 1]);
        }
    }

    #endregion

    #region Private Methods

    private async Task StartLocal(Navigator nav)
    {
        var up = await Dialogs.RunWithProgressAsync(nav.System, "Local server", "Making sure the server is up…",
            async (cancellationToken, _) => await server.ConfirmServerUp(cancellationToken));

        if (!up.Succeeded)
        {
            await Ui.Message(nav.System, "Chat", up.Error ?? "Could not start the local server.");
            await nav.Pop();
            return;
        }

        var status = await server.GetStatus();
        var models = status.Models ?? [];

        string model;
        if (models.Count == 0)
        {
            var entered = await Ui.Prompt(nav.System, "Model", "No models served yet. Model id to load on demand:");
            if (string.IsNullOrWhiteSpace(entered))
            {
                await nav.Pop();
                return;
            }

            model = entered.Trim();
        }
        else
        {
            var index = await SelectDialog.Show(nav.System, "Chat with which model?", models);
            if (index is not int i)
            {
                await nav.Pop();
                return;
            }

            model = models[i];
        }

        await settings.Update(s => AddRecent(s, model));

        // Surface the auto-compute recommendation (and offer calibration when unmeasured). Served chat
        // runs through the server which can't be forced, so this is advisory — the flow says so.
        await ComputeAdviceFlow.ResolveAndOffer(
            nav, advisor, shootout, store, memory, models, model, servedChat: true);

        var target = new ChatTarget { BaseUrl = status.Endpoint.BaseUrl, Model = model, IsLocal = true };
        await nav.Replace(screens.Create(typeof(ChatScreen), target));
    }

    private async Task StartExternal(Navigator nav, ExternalEndpoint endpoint)
    {
        var model = await Ui.Prompt(nav.System, "Model", $"Model id on {endpoint.Name}:");
        if (string.IsNullOrWhiteSpace(model))
        {
            await nav.Pop();
            return;
        }

        var target = new ChatTarget
        {
            BaseUrl = endpoint.BaseUrl,
            Model = model.Trim(),
            IsLocal = false,
            ApiKey = string.IsNullOrEmpty(endpoint.ApiKey) ? null : endpoint.ApiKey,
            EndpointName = endpoint.Name
        };

        await nav.Replace(screens.Create(typeof(ChatScreen), target));
    }

    private static void AddRecent(AppSettings settings, string model)
    {
        settings.RecentModels.Remove(model);
        settings.RecentModels.Insert(0, model);
        while (settings.RecentModels.Count > 10)
        {
            settings.RecentModels.RemoveAt(settings.RecentModels.Count - 1);
        }
    }

    #endregion
}
