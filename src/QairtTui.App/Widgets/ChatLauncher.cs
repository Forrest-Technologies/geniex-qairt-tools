using QairtTui.Services.Compute;

namespace QairtTui.App.Widgets;


/// <summary>
/// Ensures the local server is up and opens a chat against it, resolving the served model id that
/// best matches the requested model. Shared by the model-action and my-models screens.
/// </summary>
public static class ChatLauncher
{
    #region Public Methods

    public static async Task LaunchLocal(Navigator navigator, IServerService server, ScreenFactory screens, string preferredModel)
    {
        var up = await Dialogs.RunWithProgressAsync(navigator.System, "Local server", "Making sure the server is up…",
            async (cancellationToken, _) => await server.ConfirmServerUp(cancellationToken));

        if (!up.Succeeded)
        {
            await Ui.Message(navigator.System, "Chat", up.Error ?? "Could not start the local server.");
            return;
        }

        var status = await server.GetStatus();
        var models = status.Models ?? [];
        var leaf = ModelIdentity.Leaf(preferredModel);

        var model = models.FirstOrDefault(m => m.Contains(leaf, StringComparison.OrdinalIgnoreCase));
        if (model is null)
        {
            if (models.Count == 0)
            {
                model = preferredModel;
            }
            else
            {
                var index = await SelectDialog.Show(navigator.System, "Chat with which model?", models);
                if (index is not int i)
                {
                    return;
                }

                model = models[i];
            }
        }

        // Surface the auto-compute recommendation (and offer one-key calibration when unmeasured).
        // Served chat can't force compute, so this is advisory — phrased honestly by the flow.
        await ComputeAdviceFlow.ResolveAndOffer(
            navigator,
            screens.Get<IComputeAdvisorService>(),
            screens.Get<IShootoutService>(),
            screens.Get<IModelStoreService>(),
            screens.Get<IMemoryInfo>(),
            models,
            preferredModel,
            servedChat: true);

        var target = new ChatTarget { BaseUrl = status.Endpoint.BaseUrl, Model = model, IsLocal = true };
        await navigator.Push(screens.Create(typeof(ChatScreen), target));
    }

    #endregion
}
