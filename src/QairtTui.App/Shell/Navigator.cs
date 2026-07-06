namespace QairtTui.App.Shell;


/// <summary>
/// Owns the screen stack, the crafted header (status + breadcrumb + rule), and the crash guard.
/// Every transition and fire-and-forget action is guarded: on failure it logs to error.log, toasts,
/// and returns to a safe state — the console never dumps to the terminal.
/// </summary>
public sealed class Navigator
{
    #region Private Fields

    private readonly Stack<IScreen> stack = new();
    private readonly ConsoleWindowSystem system;
    private readonly Window window;
    private readonly ICrashLog crashLog;
    private readonly ILogger<Navigator> logger;

    private string statusMarkup = string.Empty;
    private MarkupControl? headerControl;

    // Bumped on every push/pop/replace/root/refresh. A screen's Build may await; if navigation happens
    // while it is suspended, its continuation would otherwise mutate the NEW screen's window. Capturing
    // this generation at Build start lets Render detect a stale build and repaint the real top screen,
    // discarding whatever the stale continuation added.
    private int generation;

    #endregion

    #region Constructors

    public Navigator(ConsoleWindowSystem system, Window window, ICrashLog crashLog, ILogger<Navigator> logger)
    {
        this.system = system;
        this.window = window;
        this.crashLog = crashLog;
        this.logger = logger;
        window.PreviewKeyPressed += OnPreviewKey;
    }

    #endregion

    #region Properties

    public ConsoleWindowSystem System => system;

    public Window Window => window;

    public IScreen Current => stack.Peek();

    public bool CanGoBack => stack.Count > 1;

    #endregion

    #region Public Methods

    public Task Root(IScreen screen)
    {
        stack.Clear();
        stack.Push(screen);
        return Render();
    }

    public Task Push(IScreen screen)
    {
        stack.Push(screen);
        return Render();
    }

    public Task Replace(IScreen screen)
    {
        if (stack.Count > 0)
        {
            stack.Pop();
        }

        stack.Push(screen);
        return Render();
    }

    public async Task Pop()
    {
        if (stack.Count > 1)
        {
            stack.Pop();
            await Render();
        }
    }

    public async Task PopToRoot()
    {
        while (stack.Count > 1)
        {
            stack.Pop();
        }

        await Render();
    }

    public Task Refresh() => Render();

    public void Quit() => system.RequestExit(0);

    /// <summary>Updates the live status line in the header (called by the background status loop).</summary>
    public void SetStatus(string markup)
    {
        statusMarkup = markup;
        if (headerControl is not null)
        {
            system.EnqueueOnUIThread(() => headerControl.SetContent(HeaderLines()));
        }
    }

    /// <summary>
    /// Queues an action to run on the next UI tick with the crash guard. Deferring past the current
    /// event keeps navigation (which clears controls) from mutating a control that is mid-dispatch.
    /// </summary>
    public void RunGuarded(Func<Task> action, string where)
    {
        system.EnqueueOnUIThread(() => _ = Guarded(action, where));
    }

    #endregion

    #region Private Methods

    private async Task Render()
    {
        var thisGeneration = ++generation;

        window.ClearControls();
        headerControl = new MarkupControl(HeaderLines());
        window.AddControl(headerControl);
        await Guarded(() => Current.Build(this), Current.Crumb);

        // If navigation advanced the generation while this screen's Build was awaiting, its tail just
        // mutated a window that no longer belongs to it. Repaint the real top screen to discard those
        // stale controls. The generation guard on the repaint prevents unbounded recursion.
        if (thisGeneration != generation)
        {
            await Render();
        }
    }

    private List<string> HeaderLines()
    {
        var width = Math.Max(24, system.DesktopDimensions.Width - 2);

        var screens = stack.Reverse().ToList();
        var crumbParts = screens.Select((s, i) => i == screens.Count - 1 ? Styles.Title(s.Crumb) : Styles.Muted(s.Crumb));
        var crumb = $"{Styles.Accent(Styles.Ic.Bar)} {string.Join($" {Styles.Dim(Styles.Ic.Chevron)} ", crumbParts)}";
        var hints = Styles.Hints(("Esc", "back"), ("?", "help"), ("Ctrl+Q", "quit"));

        return
        [
            statusMarkup.Length > 0 ? statusMarkup : Styles.Dim("gqt console"),
            PadBetween(crumb, hints, width),
            Styles.Rule(width)
        ];
    }

    private static string PadBetween(string left, string right, int width)
    {
        var gap = width - Ui.VisibleWidth(left) - Ui.VisibleWidth(right);
        return gap > 1 ? $"{left}{new string(' ', gap)}{right}" : $"{left}  {right}";
    }

    private async Task Guarded(Func<Task> action, string where)
    {
        try
        {
            await action();
        }
        catch (OperationCanceledException)
        {
            // User cancellation (Esc on a modal, a cancelled token) is a normal outcome, not a crash —
            // no error log, no toast, no jump to root.
            logger.LogDebug("Action {Where} was cancelled", where);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Screen {Where} failed", where);
            crashLog.Record(where, ex);
            system.ToastService.Show($"Something went wrong in {where}. Logged to error.log.", NotificationSeverity.Danger);
            await PopToRoot();
        }
    }

    private void OnPreviewKey(object? sender, KeyPressedEventArgs e)
    {
        if (e.Handled)
        {
            return;
        }

        if (Current.HandleKey(e.KeyInfo))
        {
            e.Handled = true;
            return;
        }

        if (e.KeyInfo.Key == ConsoleKey.Escape && CanGoBack)
        {
            e.Handled = true;
            RunGuarded(Pop, Current.Crumb);
        }
    }

    #endregion
}
