namespace QairtTui.App.Widgets;


/// <summary>
/// A modal single-choice list dialog. Returns the chosen index, or null on cancel. Used for
/// chipset / compute / keep-alive menus, endpoint and served-model pickers, and quant selection.
/// </summary>
public static class SelectDialog
{
    #region Public Methods

    public static async Task<int?> Show(
        ConsoleWindowSystem system,
        string title,
        IReadOnlyList<string> options,
        string? prompt = null,
        int selectedIndex = 0)
    {
        if (options.Count == 0)
        {
            await Ui.Message(system, title, Styles.Muted("Nothing to choose from."));
            return null;
        }

        var items = options.Select((text, index) => new ListItem(text) { Tag = index }).ToList();
        var list = new ListControl(prompt, items) { ScrollbarVisibility = ScrollbarVisibility.Auto };

        int? chosen = null;
        var closed = new TaskCompletionSource();

        var longest = options.Max(Ui.VisibleWidth);
        var (width, height) = Ui.ClampSize(system, longest + 10, options.Count + 6);
        var window = new WindowBuilder(system)
            .WithTitle($" {title} ")
            .WithSize(width, height)
            .Centered()
            .AsModal()
            .AddControl(list)
            .Build();

        list.ItemActivated += (_, item) =>
        {
            if (item.Tag is int index)
            {
                chosen = index;
                system.CloseModalWindow(window);
            }
        };
        window.PreviewKeyPressed += (_, e) =>
        {
            if (e.KeyInfo.Key == ConsoleKey.Escape)
            {
                e.Handled = true;
                system.CloseModalWindow(window);
            }
        };
        window.OnClosed += (_, _) => closed.TrySetResult();

        system.AddWindow(window);
        list.SelectedIndex = Math.Clamp(selectedIndex, 0, options.Count - 1);
        window.FocusControl(list);

        await closed.Task;
        return chosen;
    }

    #endregion
}
