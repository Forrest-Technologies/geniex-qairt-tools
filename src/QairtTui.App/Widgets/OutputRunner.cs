namespace QairtTui.App.Widgets;


/// <summary>
/// Runs a long command in a modal window that streams its output live, then waits for the user to
/// close it. This is the C# analogue of Invoke-Inline: instead of dropping out of the TUI to a bare
/// console, the command's output scrolls inside a proper window that can be cancelled with Esc.
/// </summary>
public static class OutputRunner
{
    #region Public Methods

    public static async Task<Result> Run(
        ConsoleWindowSystem system,
        string title,
        Func<Action<string>, CancellationToken, Task<Result>> work,
        bool cancellable = true)
    {
        var lines = new List<string> { Styles.Section(title), string.Empty };
        var markup = new MarkupControl(new List<string>(lines));
        var panel = Controls.ScrollablePanel()
            .WithVerticalScroll(ScrollMode.Scroll)
            .WithAutoScroll()
            .AddControl(markup)
            .Build();

        var (width, height) = Ui.ClampSize(system, 110, 34);
        var window = new WindowBuilder(system)
            .WithTitle($" {title} ")
            .WithSize(width, height)
            .Centered()
            .AsModal()
            .AddControl(panel)
            .Build();

        var cancellation = new CancellationTokenSource();
        var linesLock = new object();
        var running = true;
        var closed = new TaskCompletionSource();
        var started = DateTimeOffset.UtcNow;

        // The output list is mutated from process threads (per-line callbacks) while the UI thread
        // snapshots it to render, so every touch is guarded and the UI is handed its own copy.
        void PublishSnapshot()
        {
            List<string> snapshot;
            lock (linesLock)
            {
                snapshot = [.. lines];
            }

            system.EnqueueOnUIThread(() => markup.SetContent(snapshot));
        }

        // Trusted markup we build ourselves (title, status, cancel notice) — added verbatim.
        void AppendMarkup(string line)
        {
            lock (linesLock)
            {
                lines.Add(line);
            }

            PublishSnapshot();
        }

        // Untrusted process output (pip/git print `[notice]`-style lines that Spectre parses as tags
        // and can throw at render); escape every streamed line before it enters the markup control.
        void AppendOutput(string line)
        {
            lock (linesLock)
            {
                lines.Add(Ui.EscapeMarkup(line));
            }

            PublishSnapshot();
        }

        window.PreviewKeyPressed += (_, e) =>
        {
            if (e.KeyInfo.Key == ConsoleKey.Escape)
            {
                e.Handled = true;
                if (running && cancellable)
                {
                    // Give immediate feedback: cancelling a process tree can take a moment.
                    AppendMarkup(Styles.Warn($"{Styles.Ic.Warn} Cancelling…"));
                    cancellation.Cancel();
                }
                else if (!running)
                {
                    system.CloseModalWindow(window);
                }
            }
            else if (!running && e.KeyInfo.Key == ConsoleKey.Enter)
            {
                e.Handled = true;
                system.CloseModalWindow(window);
            }
        };
        window.OnClosed += (_, _) => closed.TrySetResult();

        system.AddWindow(window);

        // Ticks the window title with elapsed seconds while the work runs, marshaled to the UI thread
        // like every other background-to-UI update here.
        using var elapsedTimer = new Timer(_ =>
        {
            system.EnqueueOnUIThread(() => window.Title = $" {title} ({(int)(DateTimeOffset.UtcNow - started).TotalSeconds}s) ");
        }, null, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(1));

        Result result;
        try
        {
            result = await work(AppendOutput, cancellation.Token);
        }
        catch (OperationCanceledException)
        {
            result = Result.Fail("Cancelled.");
        }
        catch (Exception ex)
        {
            result = Result.Fail(ex.Message);
        }

        running = false;
        await elapsedTimer.DisposeAsync();
        system.EnqueueOnUIThread(() => window.Title = $" {title} ");
        AppendMarkup(string.Empty);
        AppendMarkup(result.Succeeded
            ? $"{Styles.Ok($"{Styles.Ic.Ok} done")}   {Styles.Hints(("Esc", "close"), ("Enter", "close"))}"
            : $"{Styles.Danger($"{Styles.Ic.Fail} {Ui.EscapeMarkup(result.Error ?? "failed")}")}   {Styles.Hints(("Esc", "close"), ("Enter", "close"))}");

        await closed.Task;
        cancellation.Dispose();
        return result;
    }

    #endregion
}
