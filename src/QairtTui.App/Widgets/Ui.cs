namespace QairtTui.App.Widgets;


/// <summary>
/// Small helpers over the SharpConsoleUI dialog primitives so screens read cleanly.
/// </summary>
public static class Ui
{
    #region Private Fields

    private static readonly Regex MarkupTag = new(@"\[[^\]]*\]", RegexOptions.Compiled);

    #endregion

    #region Public Methods

    /// <summary>
    /// An informational modal with a single OK button. The message is rendered as Spectre
    /// markup (the framework's ConfirmAsync renders plain text, which leaks literal tags —
    /// and has no one-button variant).
    /// </summary>
    public static async Task Message(ConsoleWindowSystem system, string title, string message)
    {
        var lines = message.Replace("\r", string.Empty).Split('\n').ToList();
        var body = new MarkupControl([.. lines, string.Empty]);
        var ok = new ButtonControl { Text = "OK" };

        var closed = new TaskCompletionSource();
        var longest = Math.Max(lines.Count == 0 ? 0 : lines.Max(VisibleWidth), VisibleWidth(title) + 4);
        var (width, height) = ClampSize(system, longest + 8, lines.Count + 7);
        var window = new WindowBuilder(system)
            .WithTitle($" {title} ")
            .WithSize(width, height)
            .Centered()
            .AsModal()
            .AddControl(body)
            .AddControl(ok)
            .Build();

        ok.Click += (_, _) => system.CloseModalWindow(window);
        window.PreviewKeyPressed += (_, e) =>
        {
            if (e.KeyInfo.Key is ConsoleKey.Escape or ConsoleKey.Enter)
            {
                e.Handled = true;
                system.CloseModalWindow(window);
            }
        };
        window.OnClosed += (_, _) => closed.TrySetResult();

        system.AddWindow(window);
        window.FocusControl(ok);
        await closed.Task;
    }

    /// <summary>A yes/no confirmation. Returns true on the affirmative choice.</summary>
    public static Task<bool> Confirm(ConsoleWindowSystem system, string title, string message, string ok = "Yes", string cancel = "No") =>
        Dialogs.ConfirmAsync(system, title, StripMarkup(message), ok: ok, cancel: cancel);

    /// <summary>A single-line text prompt. Returns the entered text, or null on cancel.</summary>
    public static Task<string?> Prompt(ConsoleWindowSystem system, string title, string message, string? initial = null) =>
        Dialogs.PromptAsync(system, title, StripMarkup(message), initial: initial);

    /// <summary>
    /// Removes markup tags and unescapes bracket pairs, for surfaces that render plain text
    /// (the framework's confirm/prompt bodies).
    /// </summary>
    public static string StripMarkup(string markup)
    {
        var protectedText = markup.Replace("[[", "\x01").Replace("]]", "\x02");
        var stripped = MarkupTag.Replace(protectedText, string.Empty);
        return stripped.Replace("\x01", "[").Replace("\x02", "]");
    }

    /// <summary>Escapes literal square brackets so arbitrary text is safe inside markup.</summary>
    public static string EscapeMarkup(string text) => text.Replace("[", "[[").Replace("]", "]]");

    /// <summary>The rendered length of a markup string with its `[tag]...[/]` spans stripped out.</summary>
    public static int VisibleWidth(string markup) => MarkupTag.Replace(markup, string.Empty).Length;

    /// <summary>A markup control from a multi-line string (each line rendered as markup).</summary>
    public static MarkupControl Markup(string text) => new([.. text.Replace("\r", string.Empty).Split('\n')]);

    /// <summary>Opens a URL in the platform's default browser. Best-effort; never throws.</summary>
    public static void OpenUrl(string url)
    {
        try
        {
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
        catch (Exception)
        {
            try
            {
                if (OperatingSystem.IsMacOS())
                {
                    Process.Start("open", url);
                }
                else if (OperatingSystem.IsLinux())
                {
                    Process.Start("xdg-open", url);
                }
            }
            catch (Exception)
            {
                // Opening a browser is a convenience; there is nothing to recover if it fails.
            }
        }
    }

    /// <summary>Clamps a desired window size to the current desktop with a small margin.</summary>
    public static (int Width, int Height) ClampSize(ConsoleWindowSystem system, int desiredWidth, int desiredHeight)
    {
        var width = Math.Clamp(desiredWidth, 40, Math.Max(40, system.DesktopDimensions.Width - 4));
        var height = Math.Clamp(desiredHeight, 10, Math.Max(10, system.DesktopDimensions.Height - 4));
        return (width, height);
    }

    #endregion
}
