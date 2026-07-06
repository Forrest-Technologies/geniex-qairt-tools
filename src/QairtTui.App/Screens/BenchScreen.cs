namespace QairtTui.App.Screens;


/// <summary>
/// Benchmark history: decode tok/s / TTFT / load per model, plus endpoint runs and compute
/// shootouts. Mirrors Show-BenchScreen.
/// </summary>
public sealed class BenchScreen(
    IBenchmarkRepository benchmarks,
    IModelStoreService store,
    IServerService server,
    IBenchmarkService benchmark,
    IShootoutService shootout,
    ITranscriptWriter transcripts) : IScreen
{
    #region Private Fields

    private Navigator? navigator;
    private ListControl? list;
    private IReadOnlyList<BenchmarkRecord> history = [];

    #endregion

    #region Properties

    public string Crumb => "Benchmarks";

    #endregion

    #region Public Methods

    public async Task Build(Navigator nav)
    {
        navigator = nav;
        history = await benchmarks.Load();

        if (history.Count == 0)
        {
            nav.Window.AddControl(Ui.Markup(
                Styles.Empty("No benchmarks yet.",
                    "Run one against the local server, or a compute shootout.")));
        }
        else
        {
            var items = history
                .Reverse()
                .Select(r => new ListItem(FormatRow(r)) { Tag = r })
                .ToList();

            list = new ListControl("Benchmark history", items) { ScrollbarVisibility = ScrollbarVisibility.Auto };
            list.ItemActivated += (_, item) =>
            {
                if (item.Tag is BenchmarkRecord record)
                {
                    navigator!.RunGuarded(() => ShowDetail(record), Crumb);
                }
            };
            nav.Window.AddControl(list);
            nav.Window.FocusControl(list);
        }

        nav.Window.AddControl(Controls.Markup(Styles.Hints(
            ("r", "endpoint run"), ("c", "compute shootout"), ("d", "delete"), ("e", "export md"), ("Enter", "details"))).Build());
    }

    public bool HandleKey(ConsoleKeyInfo key)
    {
        if (navigator is null)
        {
            return false;
        }

        switch (char.ToLowerInvariant(key.KeyChar))
        {
            case 'r':
                RunEndpoint();
                return true;
            case 'c':
                RunShootout();
                return true;
            case 'd':
                DeleteSelected();
                return true;
            case 'e':
                Export();
                return true;
            default:
                return false;
        }
    }

    #endregion

    #region Private Methods

    private void RunEndpoint()
    {
        navigator!.RunGuarded(async () =>
        {
            var served = await PickModel();
            if (served is null)
            {
                return;
            }

            var up = await Dialogs.RunWithProgressAsync(navigator.System, "Server", "Making sure the server is up…",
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
                    return result.Succeeded ? Result.Ok() : Result.Fail(result.Error ?? "Benchmark failed.");
                });
            await navigator.Refresh();
        }, Crumb);
    }

    private void RunShootout()
    {
        navigator!.RunGuarded(async () =>
        {
            var served = await PickModel();
            if (served is null)
            {
                return;
            }

            await OutputRunner.Run(navigator.System, $"Compute shootout — {served}",
                async (output, cancellationToken) =>
                {
                    var result = await shootout.Run(served, output, cancellationToken);
                    return result.Succeeded ? Result.Ok() : Result.Fail(result.Error ?? "Shootout failed.");
                });
            await navigator.Refresh();
        }, Crumb);
    }

    private void DeleteSelected()
    {
        navigator!.RunGuarded(async () =>
        {
            if (list?.SelectedItem?.Tag is not BenchmarkRecord record)
            {
                return;
            }

            var all = (await benchmarks.Load()).ToList();
            all.Remove(record);
            await benchmarks.Save(all);
            await navigator.Refresh();
        }, Crumb);
    }

    private void Export()
    {
        navigator!.RunGuarded(async () =>
        {
            if (history.Count == 0)
            {
                await Ui.Message(navigator.System, "Export", "No benchmarks to export.");
                return;
            }

            var path = await transcripts.Save(RenderMarkdown(history));
            navigator.System.ToastService.Show($"Saved to {path}", NotificationSeverity.Success);
        }, Crumb);
    }

    private static string RenderMarkdown(IReadOnlyList<BenchmarkRecord> records)
    {
        var lines = new List<string>
        {
            "# Benchmark history",
            string.Empty,
            "| when | model | compute | decode tok/s | prefill tok/s | ttft s | load s | tokens | nctx | size GB |",
            "|---|---|---|---|---|---|---|---|---|---|"
        };

        lines.AddRange(records.Select(r =>
            $"| {r.At:yyyy-MM-dd HH:mm} | {r.Model} | {r.Compute} | {r.DecodeTps:0.#} | {r.PrefillTps:0.#} | {r.TtftS:0.##} | {r.LoadS:0.#} | {r.Tokens} | {r.Nctx} | {r.SizeGB:0.#} |"));

        return string.Join('\n', lines);
    }

    private async Task<string?> PickModel()
    {
        var models = await store.GetModels();
        if (models is not { Count: > 0 })
        {
            await Ui.Message(navigator!.System, "Benchmark", "No downloaded models to benchmark. Pull one first.");
            return null;
        }

        var index = await SelectDialog.Show(navigator!.System, "Benchmark which model?", models.Select(m => m.Name).ToList());
        if (index is not int i)
        {
            return null;
        }

        var model = models[i];
        return QuantRanker.BestNpuPrecision(model.Precisions) is { } precision ? $"{model.Name}:{precision}" : model.Name;
    }

    private async Task ShowDetail(BenchmarkRecord record)
    {
        var detail =
            $"{Styles.Muted("model   ")} {Styles.Body(Ui.EscapeMarkup(record.Model))}\n" +
            $"{Styles.Muted("when    ")} {Styles.Dim($"{record.At:yyyy-MM-dd HH:mm}")}\n" +
            $"{Styles.Muted("compute ")} {Styles.Info(record.Compute)}\n" +
            $"{Styles.Muted("decode  ")} {Styles.Ok($"{record.DecodeTps:0.#} tok/s")}\n" +
            $"{Styles.Muted("prefill ")} {Styles.Info($"{record.PrefillTps:0.#} tok/s")}\n" +
            $"{Styles.Muted("ttft    ")} {Styles.Body($"{record.TtftS:0.##} s")}\n" +
            $"{Styles.Muted("load    ")} {Styles.Body($"{record.LoadS:0.#} s")}\n" +
            $"{Styles.Muted("tokens  ")} {Styles.Body(record.Tokens.ToString())}\n" +
            $"{Styles.Muted("nctx    ")} {Styles.Body(record.Nctx.ToString())}\n" +
            $"{Styles.Muted("size    ")} {Styles.Body($"{record.SizeGB:0.#} GB")}";
        await Ui.Message(navigator!.System, "Benchmark", detail);
    }

    private static string FormatRow(BenchmarkRecord record)
    {
        var compute = record.Compute == "server" ? Styles.Muted($"{"server",-8}") : Styles.Info($"{record.Compute,-8}");
        return $"{Styles.Dim($"{record.At:MM-dd HH:mm}")}  {Styles.Accent(Styles.Ic.Bar)} {record.Model,-24} {compute} {Styles.Ok($"{record.DecodeTps,6:0.#}")} tok/s  {Styles.Dim($"ttft {record.TtftS,4:0.#}s  {record.SizeGB:0.#}G")}";
    }

    #endregion
}
