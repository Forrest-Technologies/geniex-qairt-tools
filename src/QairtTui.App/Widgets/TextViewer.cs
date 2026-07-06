namespace QairtTui.App.Widgets;


/// <summary>
/// A modal scrollable text viewer. The C# analogue of Show-Pager — used for logs, the error log,
/// help text, and served-model lists. Esc / q / Enter closes it.
/// </summary>
public static class TextViewer
{
    #region Public Methods

    public static async Task Show(ConsoleWindowSystem system, string title, string content, bool markup = false)
    {
        var lines = content.Replace("\r", string.Empty).Split('\n');
        var display = markup ? [.. lines] : lines.Select(Ui.EscapeMarkup).ToList();

        var view = new MarkupControl(display);
        var panel = Controls.ScrollablePanel()
            .WithVerticalScroll(ScrollMode.Scroll)
            .AddControl(view)
            .Build();

        var (width, height) = Ui.ClampSize(system, 120, 36);
        var window = new WindowBuilder(system)
            .WithTitle($" {title} ")
            .WithSize(width, height)
            .Centered()
            .AsModal()
            .AddControl(panel)
            .Build();

        var closed = new TaskCompletionSource();
        window.PreviewKeyPressed += (_, e) =>
        {
            if (e.KeyInfo.Key is ConsoleKey.Escape or ConsoleKey.Q or ConsoleKey.Enter)
            {
                e.Handled = true;
                system.CloseModalWindow(window);
            }
        };
        window.OnClosed += (_, _) => closed.TrySetResult();

        system.AddWindow(window);
        window.FocusControl(panel);

        await closed.Task;
    }

    #endregion
}
