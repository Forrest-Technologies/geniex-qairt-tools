using QairtTui.Services.Storage;

namespace QairtTui.App.Screens;


/// <summary>
/// Storage shelf: move large GenieX models between the local store and external drives or NAS shares
/// to reclaim disk, and bring them back on demand. Offline shelves are a first-class state — every
/// probe is time-bounded so a disconnected share never stalls the screen. Mirrors the MyModels
/// list+actions pattern and reuses the progress-modal idiom for the long copies.
/// </summary>
public sealed class StorageScreen(
    IModelStorageService storage,
    IServerService server) : IScreen
{
    #region Private Fields

    private const long LowDiskThresholdBytes = 25L * 1024 * 1024 * 1024;

    private Navigator? navigator;
    private IReadOnlyList<ShelfLocation> shelves = [];
    private ListControl? modelsList;
    private IReadOnlySet<string> servedIds = new HashSet<string>();

    #endregion

    #region Properties

    public string Crumb => "Storage";

    #endregion

    #region Public Methods

    public async Task Build(Navigator nav)
    {
        navigator = nav;

        var loading = Controls.Markup(Styles.Dim($"{Styles.Ic.Bolt} Reading the store and probing shelves…")).Build();
        nav.Window.AddControl(loading);

        var usage = await storage.GetStoreUsage();
        var locals = await storage.ListLocalModels();
        var offloaded = await storage.ListOffloaded();
        shelves = await storage.ListShelves();
        var statuses = await ProbeShelves(shelves);
        var served = await ServedModelIds();

        nav.Window.RemoveContent(loading);

        RenderHeader(nav, usage);
        RenderShelves(nav, statuses);
        RenderModels(nav, locals, offloaded, served);

        nav.Window.AddControl(Controls.Markup(Styles.Hints(
            ("o", "offload"), ("l", "onload"), ("a", "add shelf"), ("x", "remove shelf"), ("i", "import"), ("r", "refresh"))).Build());
    }

    public bool HandleKey(ConsoleKeyInfo key)
    {
        if (navigator is null)
        {
            return false;
        }

        switch (char.ToLowerInvariant(key.KeyChar))
        {
            case 'o':
                ActOnSelected(RowKind.Local);
                return true;
            case 'l':
                ActOnSelected(RowKind.Offloaded);
                return true;
            case 'a':
                AddShelf();
                return true;
            case 'x':
                RemoveShelf();
                return true;
            case 'i':
                ImportShelf();
                return true;
            case 'r':
                navigator.RunGuarded(() => navigator.Refresh(), Crumb);
                return true;
            default:
                return false;
        }
    }

    #endregion

    #region Private Methods

    private void RenderHeader(Navigator nav, (long UsedBytes, long FreeBytes) usage)
    {
        var driveLabel = DriveLabel(storage.StoreDirectory);
        nav.Window.AddControl(Ui.Markup(
            $"{Styles.Section("Local store")}  {Styles.Muted(Ui.EscapeMarkup(storage.StoreDirectory))}\n"
            + $"{Styles.Body($"{SizeText.Humanize(usage.UsedBytes)} used")}   {Styles.Dim($"{SizeText.Humanize(usage.FreeBytes)} free on {driveLabel}")}"));

        if (usage.FreeBytes > 0 && usage.FreeBytes < LowDiskThresholdBytes)
        {
            nav.Window.AddControl(Ui.Markup(Styles.Warn($"{Styles.Ic.Warn} Low disk — offload a big model below to reclaim space.")));
        }
    }

    private void RenderShelves(Navigator nav, IReadOnlyList<ShelfStatus> statuses)
    {
        nav.Window.AddControl(Ui.Markup($"\n{Styles.Section("Shelves")}"));

        if (statuses.Count == 0)
        {
            nav.Window.AddControl(Ui.Markup(
                Styles.Empty("No shelves yet.",
                    $"Press {Styles.Key("a")} to add one, e.g. E:\\ai-models or \\\\nasbox\\shared\\models.")));
            return;
        }

        foreach (var status in statuses)
        {
            var badge = status.Online
                ? Styles.Ok($"{Styles.Ic.DotOn} ONLINE")
                : Styles.Danger($"{Styles.Ic.DotOff} offline");
            var free = status.FreeBytes is { } bytes ? Styles.Dim($"{SizeText.Humanize(bytes)} free") : Styles.Dim("—");
            nav.Window.AddControl(Ui.Markup(
                $"  {badge}  {Styles.Body($"{Ui.EscapeMarkup(status.Shelf.Name),-16}")} {Styles.Muted(Ui.EscapeMarkup(status.Shelf.Path))}   {free}"));
        }
    }

    private void RenderModels(
        Navigator nav,
        IReadOnlyList<LocalModel> locals,
        IReadOnlyList<OffloadedModel> offloaded,
        IReadOnlySet<string> served)
    {
        servedIds = served;
        nav.Window.AddControl(Ui.Markup($"\n{Styles.Section("Models")}"));

        if (locals.Count == 0 && offloaded.Count == 0)
        {
            modelsList = null;
            nav.Window.AddControl(Ui.Markup(
                Styles.Empty("No models on disk or shelved.",
                    "Pull a model from My models, then offload it here when you need the space.")));
            return;
        }

        List<ListItem> items = [];

        foreach (var model in locals)
        {
            var inUse = served.Contains(model.ModelId);
            var flag = inUse ? Styles.Warn(" in use") : string.Empty;
            items.Add(new ListItem(
                $"{Styles.Accent(Styles.Ic.Model)} {Ui.EscapeMarkup(model.ModelId),-42} {Styles.Dim($"{SizeText.Humanize(model.Bytes),10}")}  {Styles.Muted($"{model.FileCount} files")}{flag}")
            {
                Tag = new Row(RowKind.Local, Local: model)
            });
        }

        foreach (var entry in offloaded)
        {
            var shelfName = shelves.FirstOrDefault(s => s.Id == entry.ShelfId)?.Name ?? "?";
            items.Add(new ListItem(
                $"{Styles.Muted($"{Styles.Ic.Doc} {Ui.EscapeMarkup(entry.ModelId),-42} {SizeText.Humanize(entry.Bytes),10}  shelved on {Ui.EscapeMarkup(shelfName)}")}")
            {
                Tag = new Row(RowKind.Offloaded, Offloaded: entry)
            });
        }

        var list = new ListControl(Styles.Title("Local models (largest first), then shelved"), items)
        {
            ScrollbarVisibility = ScrollbarVisibility.Auto
        };
        list.ItemActivated += (_, item) =>
        {
            if (item.Tag is Row { Kind: RowKind.Local, Local: { } local })
            {
                OffloadModel(local, served.Contains(local.ModelId));
            }
            else if (item.Tag is Row { Kind: RowKind.Offloaded, Offloaded: { } entry })
            {
                OnloadModel(entry);
            }
        };

        modelsList = list;
        nav.Window.AddControl(list);
        nav.Window.FocusControl(list);
    }

    private void ActOnSelected(RowKind kind)
    {
        if (modelsList?.SelectedItem?.Tag is not Row row || row.Kind != kind)
        {
            return;
        }

        if (row is { Kind: RowKind.Local, Local: { } local })
        {
            OffloadModel(local, servedIds.Contains(local.ModelId));
        }
        else if (row is { Kind: RowKind.Offloaded, Offloaded: { } entry })
        {
            OnloadModel(entry);
        }
    }

    private void OffloadModel(LocalModel model, bool inUse)
    {
        navigator!.RunGuarded(async () =>
        {
            if (shelves.Count == 0)
            {
                await Ui.Message(navigator.System, "Offload", "Add a shelf first (press a).");
                return;
            }

            var shelf = await PickShelf("Offload to");
            if (shelf is null)
            {
                return;
            }

            if (!await Ui.Confirm(navigator.System, "Offload",
                $"Move '{model.ModelId}' ({SizeText.Humanize(model.Bytes)}) to '{shelf.Name}'?\nThe local copy is deleted only after the shelf copy is verified."))
            {
                return;
            }

            var result = await RunCopy($"Offloading {model.ModelId}", model.Bytes,
                async (progress, cancellationToken) =>
                {
                    var offload = await storage.Offload(model, shelf, inUse, progress, cancellationToken);
                    return offload.Succeeded ? Result.Ok() : Result.Fail(offload.Error ?? "Offload failed.");
                });

            if (result.Failed)
            {
                await Ui.Message(navigator.System, "Offload", result.Error ?? "Offload failed.");
            }

            await navigator.Refresh();
        }, Crumb);
    }

    private void OnloadModel(OffloadedModel entry)
    {
        navigator!.RunGuarded(async () =>
        {
            if (!await Ui.Confirm(navigator.System, "Onload",
                $"Bring '{entry.ModelId}' ({SizeText.Humanize(entry.Bytes)}) back to local disk?\nThe shelf copy is deleted only after the local copy is verified."))
            {
                return;
            }

            var result = await RunCopy($"Onloading {entry.ModelId}", entry.Bytes,
                (progress, cancellationToken) => storage.Onload(entry, progress, cancellationToken));

            if (result.Failed)
            {
                await Ui.Message(navigator.System, "Onload", result.Error ?? "Onload failed.");
            }

            await navigator.Refresh();
        }, Crumb);
    }

    private void AddShelf()
    {
        navigator!.RunGuarded(async () =>
        {
            var path = await Ui.Prompt(navigator.System, "Add shelf", "Shelf path (E:\\ai-models or \\\\nasbox\\shared\\models):");
            if (string.IsNullOrWhiteSpace(path))
            {
                return;
            }

            var name = await Ui.Prompt(navigator.System, "Add shelf", "Friendly name (optional):");

            Result<ShelfLocation>? result = await Dialogs.RunWithProgressAsync(navigator.System, "Add shelf", "Validating and probing…",
                async (cancellationToken, _) => await storage.AddShelf(path.Trim(), name, cancellationToken));

            if (result is { Failed: true } failed)
            {
                await Ui.Message(navigator.System, "Add shelf", failed.Error ?? "Could not add the shelf.");
            }

            await navigator.Refresh();
        }, Crumb);
    }

    private void RemoveShelf()
    {
        navigator!.RunGuarded(async () =>
        {
            if (shelves.Count == 0)
            {
                await Ui.Message(navigator.System, "Remove shelf", "There are no shelves to remove.");
                return;
            }

            var shelf = await PickShelf("Remove shelf");
            if (shelf is null)
            {
                return;
            }

            var result = await storage.RemoveShelf(shelf.Id);
            if (result.Failed)
            {
                await Ui.Message(navigator.System, "Remove shelf", result.Error ?? "Could not remove the shelf.");
            }

            await navigator.Refresh();
        }, Crumb);
    }

    private void ImportShelf()
    {
        navigator!.RunGuarded(async () =>
        {
            var path = await Ui.Prompt(navigator.System, "Import shelf", "Shelf path to scan for offloaded models:");
            if (string.IsNullOrWhiteSpace(path))
            {
                return;
            }

            Result<int>? outcome = await Dialogs.RunWithProgressAsync(navigator.System, "Import shelf", "Scanning for shelved models…",
                async (cancellationToken, _) => await storage.ImportShelf(path.Trim(), cancellationToken));

            if (outcome is { } result)
            {
                var message = result.Failed
                    ? result.Error ?? "Import failed."
                    : result.Value == 0
                        ? "No new shelved models were found."
                        : $"Recovered {result.Value} shelved model(s).";
                await Ui.Message(navigator.System, "Import shelf", message);
            }

            await navigator.Refresh();
        }, Crumb);
    }

    private async Task<ShelfLocation?> PickShelf(string title)
    {
        if (shelves.Count == 1)
        {
            return shelves[0];
        }

        var labels = shelves.Select(s => $"{s.Name}  ({s.Path})").ToList();
        var choice = await SelectDialog.Show(navigator!.System, title, labels);
        return choice is { } index ? shelves[index] : null;
    }

    private async Task<Result> RunCopy(
        string title,
        long totalBytes,
        Func<IProgress<(long Done, long Total, string File)>, CancellationToken, Task<Result>> work)
    {
        var started = DateTimeOffset.UtcNow;

        Result? outcome = await Dialogs.RunWithProgressAsync(navigator!.System, "Storage", title,
            async (cancellationToken, reporter) =>
            {
                var progress = new Progress<(long Done, long Total, string File)>(update =>
                    reporter.Report(FormatProgress(update, totalBytes, started)));
                return await work(progress, cancellationToken);
            });

        // RunWithProgressAsync returns null on cancel; surface that as a clear message.
        return outcome ?? Result.Fail("Cancelled.");
    }

    private static string FormatProgress((long Done, long Total, string File) update, long totalBytes, DateTimeOffset started)
    {
        var total = update.Total > 0 ? update.Total : totalBytes;
        var fraction = total > 0 ? Math.Clamp((double)update.Done / total, 0, 1) : 0;
        var elapsed = DateTimeOffset.UtcNow - started;
        var rate = elapsed.TotalSeconds > 0.5 ? update.Done / elapsed.TotalSeconds : 0;
        var eta = rate > 0 && update.Done < total ? TimeSpan.FromSeconds((total - update.Done) / rate) : TimeSpan.Zero;

        var etaText = eta > TimeSpan.Zero ? $"  ETA {FormatEta(eta)}" : string.Empty;
        var file = string.IsNullOrEmpty(update.File) ? string.Empty : $"  {update.File}";
        return $"{SizeText.Humanize(update.Done)} / {SizeText.Humanize(total)}  ({fraction:P0}){etaText}{file}";
    }

    private static string FormatEta(TimeSpan eta) =>
        eta.TotalHours >= 1 ? $"{(int)eta.TotalHours}h{eta.Minutes:00}m" : $"{eta.Minutes}m{eta.Seconds:00}s";

    private async Task<IReadOnlyList<ShelfStatus>> ProbeShelves(IReadOnlyList<ShelfLocation> toProbe)
    {
        var probes = toProbe.Select(s => storage.ProbeShelf(s)).ToList();
        return await Task.WhenAll(probes);
    }

    private async Task<IReadOnlySet<string>> ServedModelIds()
    {
        try
        {
            var status = await server.GetStatus();
            return status.Models?.ToHashSet(StringComparer.OrdinalIgnoreCase) ?? [];
        }
        catch (Exception)
        {
            // The server may be unreachable; treat nothing as in-use rather than blocking offload.
            return new HashSet<string>();
        }
    }

    private static string DriveLabel(string path)
    {
        var root = Path.GetPathRoot(Path.GetFullPath(path));
        return string.IsNullOrEmpty(root) ? "disk" : root.TrimEnd(Path.DirectorySeparatorChar);
    }

    #endregion

    #region Nested Types

    private enum RowKind
    {
        Local,
        Offloaded
    }

    private sealed record Row(RowKind Kind, LocalModel? Local = null, OffloadedModel? Offloaded = null);

    #endregion
}
