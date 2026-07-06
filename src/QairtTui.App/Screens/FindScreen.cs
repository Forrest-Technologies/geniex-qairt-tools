namespace QairtTui.App.Screens;


/// <summary>
/// The Qualcomm catalog ranked for the target chipset. Mirrors Show-FindScreen: filter, show-all,
/// refresh, and Enter to open the model action hub.
/// </summary>
public sealed class FindScreen(ICatalogService catalog, ScreenFactory screens) : IScreen
{
    #region Private Fields

    private Navigator? navigator;
    private IReadOnlyList<CatalogEntry>? rows;
    private ListControl? list;
    private string filter = "*";
    private bool showAll;

    #endregion

    #region Properties

    public string Crumb => "Find";

    #endregion

    #region Public Methods

    public async Task Build(Navigator nav)
    {
        navigator = nav;

        if (rows is null)
        {
            var fetched = await Dialogs.RunWithProgressAsync(nav.System, "Find", "Scanning catalog…",
                async (cancellationToken, reporter) =>
                {
                    var progress = new Progress<(int Done, int Total)>(p => reporter.Report($"Scanning catalog… {p.Done}/{p.Total}"));
                    return await catalog.GetCatalog(progress: progress, cancellationToken: cancellationToken);
                });

            if (fetched is null)
            {
                // Esc cancelled the scan — quiet, back to the previous screen.
                await nav.Pop();
                return;
            }

            rows = fetched;
        }

        RenderList(nav);
    }

    public bool HandleKey(ConsoleKeyInfo key)
    {
        if (navigator is null)
        {
            return false;
        }

        switch (char.ToLowerInvariant(key.KeyChar))
        {
            case 'f':
                navigator.RunGuarded(async () =>
                {
                    var entered = await Ui.Prompt(navigator.System, "Filter", "wildcard (e.g. Qwen* or *VL*), blank = all:", filter == "*" ? string.Empty : filter);
                    filter = string.IsNullOrWhiteSpace(entered) ? "*" : entered.Trim();
                    await navigator.Refresh();
                }, Crumb);
                return true;
            case 'a':
                navigator.RunGuarded(async () => { showAll = !showAll; await navigator.Refresh(); }, Crumb);
                return true;
            case 'r':
                navigator.RunGuarded(async () => { rows = await catalog.GetCatalog(refresh: true); await navigator.Refresh(); }, Crumb);
                return true;
            case 'o':
                if (list?.SelectedItem?.Tag is CatalogEntry selected)
                {
                    Ui.OpenUrl($"https://huggingface.co/{selected.Model}");
                    return true;
                }

                return false;
            default:
                return false;
        }
    }

    #endregion

    #region Private Methods

    private void RenderList(Navigator nav)
    {
        var view = rows!
            .Where(r => (showAll || r.Tier != ReadinessTier.None) && Matches(r.Model, filter))
            .ToList();

        var safeFilter = Ui.EscapeMarkup(filter);
        if (view.Count == 0)
        {
            nav.Window.AddControl(Ui.Markup(Styles.Empty($"No models match filter '{safeFilter}'.", "Press f to change the filter or a to show unsupported models.")));
        }
        else
        {
            var items = view.Select(r => new ListItem(FormatRow(r)) { Tag = r }).ToList();
            list = new ListControl($"NPU-ready models · filter {safeFilter} · unsupported {(showAll ? "shown" : "hidden")}", items)
            {
                ScrollbarVisibility = ScrollbarVisibility.Auto
            };
            list.ItemActivated += (_, item) =>
            {
                if (item.Tag is CatalogEntry entry)
                {
                    navigator!.RunGuarded(() => navigator.Push(screens.Create(typeof(ModelActionScreen), entry.Model)), entry.Model);
                }
            };
            nav.Window.AddControl(list);
            nav.Window.FocusControl(list);
        }

        nav.Window.AddControl(Controls.Markup(
            Styles.Hints(("f", "filter"), ("a", showAll ? "hide unsupported" : "show unsupported"), ("o", "open on HF"), ("r", "refresh"), ("Enter", "open"))).Build());
    }

    private static string FormatRow(CatalogEntry entry)
    {
        // Guard against a legacy cache that stored +Infinity (now written as null): render it as "?".
        var size = entry.SizeB is { } billions && double.IsFinite(billions) ? $"{billions:0.#}B" : "?";
        var downloads = entry.Downloads > 0 ? $"{SizeText.HumanizeCount(entry.Downloads)} dl" : string.Empty;
        return $"{Styles.TierGlyph(entry.Tier)} {Styles.Tier(entry.Tier, $"{Ui.EscapeMarkup(entry.Model),-40}")} {Styles.Dim($"{size,-6} {entry.Best,-11} {entry.Runtimes,-26} {Ui.EscapeMarkup(entry.Qairt ?? string.Empty),-8} {downloads,8}")}";
    }

    private static bool Matches(string modelId, string filter)
    {
        if (filter == "*" || string.IsNullOrEmpty(filter))
        {
            return true;
        }

        var pattern = $"^{Regex.Escape(filter).Replace("\\*", ".*").Replace("\\?", ".")}$";
        var leaf = ModelIdentity.Leaf(modelId);
        return Regex.IsMatch(modelId, pattern, RegexOptions.IgnoreCase) || Regex.IsMatch(leaf, pattern, RegexOptions.IgnoreCase);
    }

    #endregion
}
