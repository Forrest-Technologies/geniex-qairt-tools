namespace QairtTui.App.Screens;


/// <summary>
/// Scrollable help. Mirrors Show-ConsoleHelp: navigation, chat, pagers, and things worth knowing.
/// </summary>
public sealed class HelpScreen : IScreen
{
    #region Private Fields

    private const string HelpText =
        """
        # gqt console — help

        ## Navigation
        - **↑ / ↓** or the mouse wheel move the selection
        - **Enter** opens the highlighted item
        - **Esc** goes back one screen; on Home it asks before quitting
        - **Ctrl+Q** quits from anywhere
        - Type a **number / letter** shown in a menu to jump straight to it

        ## Chat
        - Chat streams **inside** this console against the local NPU or a remote endpoint
        - Scroll the transcript with the **wheel** or **PgUp / PgDn**, even mid-reply
        - **Shift+Enter** inserts a newline; **Enter** sends
        - **↑ / ↓** recall previous prompts (shared across sessions)
        - Slash commands: `/help /new /model /system /params /temp /max /ctx /think /retry /copy /save /repl /quit`

        ## Long output
        - Logs, the error log, and help open in a scrollable viewer — **Esc / q / Enter** closes it

        ## Good to know
        - The server runs **hidden**; it keeps serving after you leave and is reused next time
        - **Q4_0** is the only quant with real Hexagon NPU kernels — pick it for NPU offload
        - **Storage** offloads big models to an external drive or NAS; the local copy is deleted only after the shelf copy is verified, and you can bring a model back on demand
        - Any crash is logged to `~/.gqt/logs/error.log` and drops you back to the menu, never to a bare shell
        """;

    #endregion

    #region Properties

    public string Crumb => "Help";

    #endregion

    #region Public Methods

    public Task Build(Navigator navigator)
    {
        var help = Controls.Markdown(HelpText).WithSelectionEnabled().Build();
        var panel = Controls.ScrollablePanel().WithVerticalScroll(ScrollMode.Scroll).AddControl(help).Build();
        navigator.Window.AddControl(panel);
        navigator.Window.FocusControl(panel);
        return Task.CompletedTask;
    }

    #endregion
}
