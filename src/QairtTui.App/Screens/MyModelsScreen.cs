using QairtTui.Services.Compute;
using QairtTui.Services.Storage;

namespace QairtTui.App.Screens;


/// <summary>
/// Manage the GenieX model store: sizes, RAM fit, chat, benchmark, shootout, delete, pull, and a
/// freeform geniex command. Mirrors Show-MyModelsScreen + Show-CachedModelMenu.
/// </summary>
public sealed class MyModelsScreen(
    IModelStoreService store,
    IServerService server,
    IBenchmarkService benchmark,
    IShootoutService shootout,
    IComputeAdvisorService advisor,
    IReadinessService readiness,
    IMemoryInfo memory,
    IGeniexRunner geniex,
    IModelStorageService storage,
    ScreenFactory screens) : IScreen
{
    #region Private Fields

    private Navigator? navigator;

    #endregion

    #region Properties

    public string Crumb => "My models";

    #endregion

    #region Public Methods

    public async Task Build(Navigator nav)
    {
        navigator = nav;

        var loading = Controls.Markup(Styles.Dim($"{Styles.Ic.Bolt} Reading the model store…")).Build();
        nav.Window.AddControl(loading);
        var info = await store.GetStoreInfo();
        nav.Window.RemoveContent(loading);

        if (info.Models is null)
        {
            nav.Window.AddControl(Ui.Markup(
                $"{Styles.Danger("Couldn't read the model store.")}\n\n{Styles.Muted("Is GenieX installed? Try Setup & doctor.")}"));
        }
        else if (info.Models.Count == 0)
        {
            nav.Window.AddControl(Ui.Markup(
                Styles.Empty($"No models yet. Store: {Ui.EscapeMarkup(info.StorePath)}",
                    $"Press {Styles.Key("p")} to pull one, {Styles.Key("x")} to run a geniex command.")));
        }
        else
        {
            RenderModels(nav, info);
        }

        await RenderOffloaded(nav);

        nav.Window.AddControl(Controls.Markup(Styles.Hints(
            ("Enter", "manage"), ("p", "pull"), ("o", "offload / storage"), ("l", "bundles"), ("x", "geniex command"))).Build());
    }

    public bool HandleKey(ConsoleKeyInfo key)
    {
        if (navigator is null)
        {
            return false;
        }

        switch (char.ToLowerInvariant(key.KeyChar))
        {
            case 'p':
                PullModel();
                return true;
            case 'x':
                Freeform();
                return true;
            case 'l':
                navigator.RunGuarded(() => navigator.Push(screens.Create<BundlesScreen>()), Crumb);
                return true;
            case 'o':
                navigator.RunGuarded(() => navigator.Push(screens.Create<StorageScreen>()), Crumb);
                return true;
            default:
                return false;
        }
    }

    #endregion

    #region Private Methods

    private void RenderModels(Navigator nav, ModelStoreInfo info)
    {
        var snapshot = memory.Get();
        nav.Window.AddControl(Ui.Markup(
            Styles.Dim($"{Ui.EscapeMarkup(info.StorePath)}   {SizeText.Humanize(info.TotalBytes)} used · {SizeText.Humanize(info.DiskFreeBytes)} free on disk")));

        var items = info.Models!.Select(m =>
        {
            var fit = RamFitCalculator.Evaluate(m.SizeBytes, 0, snapshot.FreeBytes, snapshot.TotalBytes);
            var precisions = string.Join(",", m.Precisions);
            return new ListItem($"{Styles.Accent(Styles.Ic.Model)} {m.Name,-30} {Styles.Dim($"{m.SizeText,10}")}  {Styles.Muted($"{precisions,-16}")} {Styles.RamFit(fit)}") { Tag = m };
        }).ToList();

        var list = new ListControl("Downloaded models", items) { ScrollbarVisibility = ScrollbarVisibility.Auto };
        list.ItemActivated += (_, item) =>
        {
            if (item.Tag is GeniexModel model)
            {
                CachedMenu(model);
            }
        };
        nav.Window.AddControl(list);
        nav.Window.FocusControl(list);
    }

    private async Task RenderOffloaded(Navigator nav)
    {
        // Offloaded models live on external shelves and are shown greyed here as a reminder of what
        // is parked off-disk; press 'o' to manage them in the Storage screen. This never blocks on a
        // shelf: the manifest is read straight from ~/.gqt without probing whether the shelf is online.
        var offloaded = await storage.ListOffloaded();
        if (offloaded.Count == 0)
        {
            return;
        }

        nav.Window.AddControl(Ui.Markup($"\n{Styles.Section("Shelved (offloaded to storage)")}"));
        foreach (var entry in offloaded)
        {
            nav.Window.AddControl(Ui.Markup(
                Styles.Muted($"{Styles.Ic.Doc} {Ui.EscapeMarkup(entry.ModelId),-30} {SizeText.Humanize(entry.Bytes),10}  shelved")));
        }
    }

    private void CachedMenu(GeniexModel model)
    {
        navigator!.RunGuarded(async () =>
        {
            var served = ServedId(model);
            var choice = await SelectDialog.Show(navigator.System, model.Name,
                ["Chat", "Compute advice", "Calibrate compute (shootout)", "Benchmark tok/s", "Serve / endpoint info", "Delete from disk", "Open on HuggingFace"]);

            switch (choice)
            {
                case 0:
                    await ChatLauncher.LaunchLocal(navigator, server, screens, served);
                    break;
                case 1:
                    await ShowAdvice(served);
                    break;
                case 2:
                    await Calibrate(served);
                    break;
                case 3:
                    await RunBenchmark(served);
                    break;
                case 4:
                    await ServeInfo();
                    break;
                case 5:
                    await DeleteModel(model.Name);
                    break;
                case 6:
                    Ui.OpenUrl($"https://huggingface.co/{model.Name}");
                    break;
            }
        }, Crumb);
    }

    private async Task ShowAdvice(string served)
    {
        var advice = await advisor.Advise(served);
        await Ui.Message(navigator!.System, "Auto compute", AdviceDetail(advice));
    }

    private async Task Calibrate(string served)
    {
        await OutputRunner.Run(navigator!.System, $"Calibrate compute — {served}",
            async (output, cancellationToken) =>
            {
                var result = await shootout.Run(served, output, cancellationToken);
                return result.Succeeded ? Result.Ok() : Result.Fail(result.Error ?? "Calibration produced no usable results.");
            });

        // Re-resolve so the header and the next advice reflect the fresh measurements.
        var advice = await advisor.Advise(served);
        await Ui.Message(navigator.System, "Auto compute", AdviceDetail(advice));
    }

    private static string AdviceDetail(ComputeAdvice advice)
    {
        var source = advice.Source switch
        {
            ComputeAdviceSource.Measured => "measured",
            ComputeAdviceSource.Heuristic => "heuristic",
            _ => "forced"
        };

        return $"{Styles.Section("Recommended compute")}\n" +
               $"{Styles.Accent(advice.Unit)}  {Styles.Dim($"({source})")}\n\n" +
               $"{Styles.Muted(advice.Reason)}";
    }

    private async Task RunBenchmark(string served)
    {
        var up = await Dialogs.RunWithProgressAsync(navigator!.System, "Server", "Making sure the server is up…",
            async (cancellationToken, _) => await server.ConfirmServerUp(cancellationToken));
        if (!up.Succeeded)
        {
            await Ui.Message(navigator.System, "Benchmark", up.Error ?? "Could not start the server.");
            return;
        }

        await OutputRunner.Run(navigator.System, $"Benchmark — {served}",
            async (output, cancellationToken) =>
            {
                var result = await benchmark.RunEndpointBenchmark(served, output, cancellationToken);
                if (result.Succeeded && result.Value is { } record)
                {
                    // OutputRunner escapes streamed lines (they may carry pip/git bracket noise), so this
                    // summary is plain text rather than markup — it renders verbatim after escaping.
                    output($"decode {record.DecodeTps:0.#} tok/s · ttft {record.TtftS:0.##}s · load {record.LoadS:0.#}s");
                    return Result.Ok();
                }

                return Result.Fail(result.Error ?? "Benchmark failed.");
            });
    }

    private async Task ServeInfo()
    {
        var up = await Dialogs.RunWithProgressAsync(navigator!.System, "Server", "Making sure the server is up…",
            async (cancellationToken, _) => await server.ConfirmServerUp(cancellationToken));
        var endpoint = server.GetEndpoint();
        await Ui.Message(navigator.System, "Serve",
            up.Succeeded ? $"Serving on {endpoint.BaseUrl}\n\nModels load on demand. Any API key works." : up.Error ?? "Server unavailable.");
    }

    private async Task DeleteModel(string name)
    {
        if (!await Ui.Confirm(navigator!.System, "Delete", $"Delete '{name}' from disk?"))
        {
            return;
        }

        var result = await Dialogs.RunWithProgressAsync(navigator.System, "Delete", $"Removing {name}…",
            async (cancellationToken, _) => await store.Remove(name, cancellationToken));

        if (result.Failed)
        {
            await Ui.Message(navigator.System, "Delete", result.Error ?? "Delete failed.");
        }

        await navigator.Refresh();
    }

    private void PullModel()
    {
        navigator!.RunGuarded(async () =>
        {
            var id = await Ui.Prompt(navigator.System, "Pull", "HuggingFace repo id:");
            if (string.IsNullOrWhiteSpace(id))
            {
                return;
            }

            var trimmed = HfUrlNormalizer.Normalize(id);
            var before = await store.GetStoreInfo();
            await PullFlow.Pull(navigator.System, trimmed, readiness, store, memory);

            var after = await store.GetStoreInfo();
            var pulled = after.Models?.Count > (before.Models?.Count ?? 0);
            if (pulled && await Ui.Confirm(navigator.System, "Pull complete", "Chat now?"))
            {
                await ChatLauncher.LaunchLocal(navigator, server, screens, trimmed);
                return;
            }

            await navigator.Refresh();
        }, Crumb);
    }

    private void Freeform()
    {
        navigator!.RunGuarded(async () =>
        {
            var input = await Ui.Prompt(navigator.System, "geniex", "arguments:", "list");
            if (string.IsNullOrWhiteSpace(input))
            {
                return;
            }

            var arguments = CommandLineSplitter.Split(input);
            if (arguments.Count == 0)
            {
                return;
            }

            await OutputRunner.Run(navigator.System, $"geniex {input}",
                async (output, cancellationToken) =>
                {
                    var result = await geniex.Run(arguments, output, cancellationToken: cancellationToken);
                    if (result.Succeeded)
                    {
                        return Result.Ok();
                    }

                    // A process that merely started but exited non-zero (or timed out / failed to launch)
                    // is a failure — surface the exit code and any captured stderr.
                    var detail = string.IsNullOrWhiteSpace(result.StandardError)
                        ? $"geniex exited with code {result.ExitCode}."
                        : result.StandardError.Trim();
                    return Result.Fail(result.TimedOut ? "geniex timed out." : detail);
                });
            await navigator.Refresh();
        }, Crumb);
    }

    private static string ServedId(GeniexModel model) =>
        QuantRanker.BestNpuPrecision(model.Precisions) is { } precision ? $"{model.Name}:{precision}" : model.Name;

    #endregion
}
