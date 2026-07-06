namespace QairtTui.App.Screens;


/// <summary>
/// The hub: any HF id → readiness verdict → the right next actions. Mirrors Show-ModelActionScreen.
/// </summary>
public sealed class ModelActionScreen(
    string modelId,
    IReadinessService readiness,
    IServerService server,
    IBundleService bundles,
    IModelStoreService store,
    IMemoryInfo memory,
    IConversionService conversion,
    ISettingsAccessor settings,
    ScreenFactory screens) : IScreen
{
    #region Private Fields

    private Navigator? navigator;
    private Readiness? verdict;

    #endregion

    #region Properties

    public string Crumb => ModelIdentity.Leaf(modelId);

    #endregion

    #region Public Methods

    public async Task Build(Navigator nav)
    {
        navigator = nav;

        var loading = Controls.Markup(Styles.Dim($"{Styles.Ic.Bolt} Checking {Ui.EscapeMarkup(modelId)}…")).Build();
        nav.Window.AddControl(loading);

        verdict = await readiness.GetReadiness(modelId);
        nav.Window.RemoveContent(loading);

        var panel = Controls.ScrollablePanel().WithVerticalScroll(ScrollMode.Scroll).AddControl(Ui.Markup(RenderVerdict(verdict))).Build();
        nav.Window.AddControl(panel);
        nav.Window.AddControl(Controls.Markup(ActionsHint(verdict)).Build());
        nav.Window.FocusControl(panel);
    }

    public bool HandleKey(ConsoleKeyInfo key)
    {
        if (navigator is null || verdict is null)
        {
            return false;
        }

        var pressed = char.ToLowerInvariant(key.KeyChar);

        switch (verdict.Status)
        {
            case ReadinessStatus.Bundle when pressed == 'd':
                DownloadBundle();
                return true;
            case ReadinessStatus.Gguf when pressed == 'z':
                ShowQuants();
                return true;
            case ReadinessStatus.Blocked when pressed == 'g':
                FindGguf();
                return true;
            case ReadinessStatus.Blocked when pressed == 'l':
                navigator.RunGuarded(() => ConvertFlow.Local(navigator.System, conversion, modelId), Crumb);
                return true;
        }

        if (verdict.Status is ReadinessStatus.Bundle or ReadinessStatus.Gguf)
        {
            switch (pressed)
            {
                case 'c':
                    navigator.RunGuarded(Chat, Crumb);
                    return true;
                case 's':
                    Serve();
                    return true;
            }
        }

        switch (pressed)
        {
            case 'o':
                Ui.OpenUrl($"https://huggingface.co/{modelId}");
                return true;
            case 'r':
                navigator.RunGuarded(navigator.Refresh, Crumb);
                return true;
            case 'n':
                navigator.RunGuarded(() => navigator.Push(screens.Create<CheckScreen>()), "Check");
                return true;
            default:
                return false;
        }
    }

    #endregion

    #region Private Methods

    private async Task Chat()
    {
        await PullFlow.Pull(navigator!.System, modelId, readiness, store, memory);
        await ChatLauncher.LaunchLocal(navigator, server, screens, modelId);
    }

    private void Serve()
    {
        navigator!.RunGuarded(async () =>
        {
            await PullFlow.Pull(navigator.System, modelId, readiness, store, memory);
            var up = await Dialogs.RunWithProgressAsync(navigator.System, "Server", "Making sure the server is up…",
                async (cancellationToken, _) => await server.ConfirmServerUp(cancellationToken));
            var endpoint = server.GetEndpoint();
            await Ui.Message(navigator.System, "Serve",
                up.Succeeded
                    ? $"Serving on {endpoint.BaseUrl}\n\nThe model loads on the first request. Any API key works."
                    : up.Error ?? "Could not start the server.");
        }, Crumb);
    }

    private void DownloadBundle()
    {
        navigator!.RunGuarded(() => OutputRunner.Run(navigator.System, $"Download {Crumb} bundle",
            async (output, cancellationToken) =>
            {
                var result = await bundles.Download(modelId, onProgress: output, cancellationToken: cancellationToken);
                return result.Succeeded ? Result.Ok() : Result.Fail(result.Error ?? "Download failed.");
            }), Crumb);
    }

    private void ShowQuants()
    {
        navigator!.RunGuarded(async () =>
        {
            var quants = await Dialogs.RunWithProgressAsync(navigator.System, "Quants", $"Inspecting {modelId}…",
                async (cancellationToken, _) => await readiness.GetGgufQuants(modelId)) ?? [];

            if (quants.Count == 0)
            {
                await Ui.Message(navigator.System, "Quants", "No GGUF quants were found for this repo.");
                return;
            }

            var snapshot = memory.Get();
            var options = quants.Select(q =>
            {
                var fit = RamFitCalculator.Evaluate(q.SizeBytes, 0, snapshot.FreeBytes, snapshot.TotalBytes);
                return $"{Styles.Accent($"{q.Quant,-12}")} {Styles.Dim($"{SizeText.Humanize(q.SizeBytes),10}")}   {Styles.RamFit(fit)}";
            }).ToList();

            var index = await SelectDialog.Show(navigator.System, $"{Crumb} — quants", options,
                Styles.Muted($"free RAM {snapshot.FreeGb:0.#} / {snapshot.TotalGb:0.#} GB · Enter pulls that quant"));
            if (index is int i)
            {
                await PullFlow.Pull(navigator.System, modelId, readiness, store, memory, quants[i].Quant);
            }
        }, Crumb);
    }

    private void FindGguf()
    {
        navigator!.RunGuarded(async () =>
        {
            var alternatives = await Dialogs.RunWithProgressAsync(navigator.System, "GGUF", $"Searching for a GGUF of {verdict!.BaseName}…",
                async (cancellationToken, _) => await readiness.GetGgufAlternatives(verdict.BaseName)) ?? [];

            if (alternatives.Count == 0)
            {
                await Ui.Message(navigator.System, "GGUF", $"No community GGUF found for '{verdict.BaseName}'. Try converting it locally.");
                return;
            }

            var options = alternatives.Select(a => $"{Styles.Accent(Styles.Ic.Model)} {a.Id}   {Styles.Dim($"dl {a.Downloads}")}").ToList();
            var index = await SelectDialog.Show(navigator.System, "Run a GGUF instead", options);
            if (index is int i)
            {
                await navigator.Push(screens.Create(typeof(ModelActionScreen), alternatives[i].Id));
            }
        }, Crumb);
    }

    private string RenderVerdict(Readiness readinessResult)
    {
        var chipset = settings.Current.Chipset.Replace("qualcomm-snapdragon-", string.Empty);
        return readinessResult.Status switch
        {
            ReadinessStatus.Bundle =>
                $"{Styles.Ok(Styles.Ic.DotOn)} {Styles.Heading($"READY — Qualcomm NPU bundle for {chipset}")}\n\n" +
                $"   {Styles.Muted("runtimes:")} {Styles.Info(string.Join(", ", readinessResult.Runtimes))}   {Styles.Muted("QAIRT")} {Styles.Info(readinessResult.Qairt ?? "?")}\n\n" +
                Styles.Dim("Chat, serve, or download the raw bundle."),
            ReadinessStatus.Gguf =>
                $"{Styles.Ok(Styles.Ic.DotOn)} {Styles.Heading("READY — GGUF (GenieX llama.cpp; NPU/GPU/CPU)")}\n\n" +
                Styles.Dim("Tip: pull the Q4_0 quant for real Hexagon NPU offload."),
            ReadinessStatus.Blocked =>
                $"{Styles.Danger(Styles.Ic.DotOn)} {Styles.Danger("NOT RUNNABLE by GenieX as-is")}\n\n" +
                $"{Styles.Warn(BlockedReason(readinessResult))}\n\n" +
                Styles.Dim("Find a GGUF of this model, or convert it locally."),
            _ =>
                $"{Styles.Danger(Styles.Ic.DotOn)} {Styles.Danger("Repo not found — or gated / private")}\n\n" +
                (string.IsNullOrEmpty(TokenCleaner.Clean(settings.Current.HfToken))
                    ? Styles.Warn("No HF token set. Add one in Settings for gated models.")
                    : Styles.Dim("Double-check the id."))
        };
    }

    private static string BlockedReason(Readiness readinessResult)
    {
        if (readinessResult.QuantFormats.Count > 0)
        {
            return $"This is a {string.Join("/", readinessResult.QuantFormats)} quantized checkpoint — a GPU/vLLM/MLX artifact, not an NPU package.";
        }

        return readinessResult.HasSafetensors
            ? "This is raw safetensors weights — GenieX needs a GGUF or a QNN bundle."
            : "No .gguf files and no release_assets.json for this chipset.";
    }

    private static string ActionsHint(Readiness readinessResult) => readinessResult.Status switch
    {
        ReadinessStatus.Bundle => Styles.Hints(("c", "chat"), ("s", "serve"), ("d", "download bundle"), ("o", "open on HF"), ("r", "re-check"), ("n", "check another")),
        ReadinessStatus.Gguf => Styles.Hints(("c", "chat"), ("s", "serve"), ("z", "pull a quant"), ("o", "open on HF"), ("r", "re-check"), ("n", "check another")),
        ReadinessStatus.Blocked => Styles.Hints(("g", "find a GGUF"), ("l", "convert locally"), ("o", "open on HF"), ("r", "re-check"), ("n", "check another")),
        _ => Styles.Hints(("o", "open on HF"), ("r", "re-check"), ("n", "check another"))
    };

    #endregion
}
