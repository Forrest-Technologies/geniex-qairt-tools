namespace QairtTui.App.Screens;


/// <summary>
/// Search or browse HuggingFace, readiness-checked before download. Mirrors Show-SearchScreen:
/// search by name, trending GGUF, newest GGUF, with size + RAM-fit estimates.
/// </summary>
public sealed class SearchScreen(IHuggingFaceClient huggingFace, IMemoryInfo memory, ScreenFactory screens) : IScreen
{
    #region Private Fields

    private static readonly string[] SortCycle = [HfSort.Trending, HfSort.Newest, HfSort.Downloads];

    private Navigator? navigator;
    private List<SearchResult>? results;
    private string sort = HfSort.Downloads;
    private string? query;
    private bool ggufOnly;

    #endregion

    #region Properties

    public string Crumb => "Search";

    #endregion

    #region Public Methods

    public async Task Build(Navigator nav)
    {
        navigator = nav;

        if (results is null)
        {
            var mode = await SelectDialog.Show(nav.System, "Search HuggingFace",
                ["Search by name", "Trending GGUF", "Newest GGUF drops"]);

            switch (mode)
            {
                case 0:
                    var entered = await Ui.Prompt(nav.System, "Search", "query:");
                    if (string.IsNullOrWhiteSpace(entered))
                    {
                        await nav.Pop();
                        return;
                    }

                    query = entered.Trim();
                    sort = HfSort.Downloads;
                    break;
                case 1:
                    query = null;
                    sort = HfSort.Trending;
                    break;
                case 2:
                    query = null;
                    sort = HfSort.Newest;
                    break;
                default:
                    await nav.Pop();
                    return;
            }

            await Load(nav);
        }

        RenderResults(nav);
    }

    public bool HandleKey(ConsoleKeyInfo key)
    {
        if (navigator is null)
        {
            return false;
        }

        switch (char.ToLowerInvariant(key.KeyChar))
        {
            case 's':
                navigator.RunGuarded(async () =>
                {
                    sort = SortCycle[(Array.IndexOf(SortCycle, sort) + 1) % SortCycle.Length];
                    await Load(navigator);
                    await navigator.Refresh();
                }, Crumb);
                return true;
            case 'n':
                navigator.RunGuarded(async () =>
                {
                    var entered = await Ui.Prompt(navigator.System, "Search", "query:", query);
                    if (!string.IsNullOrWhiteSpace(entered))
                    {
                        query = entered.Trim();
                        sort = HfSort.Downloads;
                        await Load(navigator);
                        await navigator.Refresh();
                    }
                }, Crumb);
                return true;
            case 'g':
                if (query is null)
                {
                    return false;
                }

                navigator.RunGuarded(async () =>
                {
                    ggufOnly = !ggufOnly;
                    await Load(navigator);
                    await navigator.Refresh();
                }, Crumb);
                return true;
            default:
                return false;
        }
    }

    #endregion

    #region Private Methods

    private async Task Load(Navigator nav)
    {
        var hits = await Dialogs.RunWithProgressAsync(nav.System, "Search", "Querying HuggingFace…",
            async (cancellationToken, _) => await huggingFace.Search(new HfSearchQuery { Query = query, Sort = sort, GgufOnly = ggufOnly }, cancellationToken)) ?? [];

        var snapshot = memory.Get();
        results = hits.Select(h => ToResult(h, snapshot)).ToList();
    }

    private void RenderResults(Navigator nav)
    {
        var sortLabel = sort switch { HfSort.Trending => "trending", HfSort.Newest => "newest", _ => "downloads" };
        var ggufLabel = ggufOnly ? " · GGUF only" : string.Empty;

        if (results is not { Count: > 0 })
        {
            nav.Window.AddControl(Ui.Markup(Styles.Empty("No results.", "Press n to try a different search.")));
        }
        else
        {
            var items = results.Select(r => new ListItem(FormatRow(r)) { Tag = r.Model }).ToList();
            var list = new ListControl($"{(query is null ? sortLabel : $"“{Ui.EscapeMarkup(query)}”")} · sorted by {sortLabel}{ggufLabel}", items)
            {
                ScrollbarVisibility = ScrollbarVisibility.Auto
            };
            list.ItemActivated += (_, item) =>
            {
                if (item.Tag is string model)
                {
                    navigator!.RunGuarded(() => navigator.Push(screens.Create(typeof(ModelActionScreen), model)), model);
                }
            };
            nav.Window.AddControl(list);
            nav.Window.FocusControl(list);
        }

        var hints = query is null
            ? Styles.Hints(("s", "cycle sort"), ("n", "new search"), ("Enter", "open"))
            : Styles.Hints(("s", "cycle sort"), ("n", "new search"), ("g", ggufOnly ? "GGUF only: on" : "GGUF only: off"), ("Enter", "open"));
        nav.Window.AddControl(Controls.Markup(hints).Build());
    }

    private static SearchResult ToResult(HfModelSummary hit, MemorySnapshot memory)
    {
        var format = hit.Tags.Contains("gguf") || hit.Id.Contains("gguf", StringComparison.OrdinalIgnoreCase)
            ? "GGUF"
            : hit.Id.StartsWith("qualcomm/", StringComparison.OrdinalIgnoreCase) ? "QC" : string.Empty;

        var approx = ApproxSize.FromName(hit.Id);
        var fit = approx is double gb
            ? RamFitCalculator.Evaluate((long)(gb * 1024 * 1024 * 1024), 0, memory.FreeBytes, memory.TotalBytes)
            : null;

        return new SearchResult
        {
            Model = hit.Id,
            Format = format,
            CreatedAt = hit.CreatedAt,
            Downloads = hit.Downloads,
            Likes = hit.Likes,
            ApproxSizeGB = approx,
            Fit = fit
        };
    }

    private static string FormatRow(SearchResult result)
    {
        var format = result.Format switch
        {
            "GGUF" => Styles.Ok("GGUF"),
            "QC" => $"{Styles.Info("QC")}  ",
            _ => "    "
        };
        var age = result.CreatedAt is { } created ? AgeFormatter.Format(created, DateTimeOffset.Now) : "?";
        var size = result.ApproxSizeGB is double gb ? $"~{gb:0.#}G" : "?";
        var fit = result.Fit is { } ramFit ? Styles.RamFit(ramFit) : string.Empty;
        return $"{Styles.Accent(Styles.Ic.Model)} {Styles.Accent($"{Ui.EscapeMarkup(result.Model),-40}")} {format} {Styles.Dim($"{age,-4} dl {result.Downloads,-7} {Styles.Ic.Star}{result.Likes,-5} {size,-6}")} {fit}";
    }

    #endregion
}
