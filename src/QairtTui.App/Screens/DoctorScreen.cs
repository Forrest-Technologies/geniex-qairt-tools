namespace QairtTui.App.Screens;


/// <summary>
/// Setup &amp; doctor: runs toolchain + network checks and offers one-key installs. Mirrors
/// Show-DoctorScreen and Show-NetworkDiagnostics.
/// </summary>
public sealed class DoctorScreen(IDoctorService doctor, ISetupService setup) : IScreen
{
    #region Private Fields

    private static readonly string ActionsHint =
        Styles.Hints(
            ("b", "install base"),
            ("l", "llama-quantize"),
            ("g", "install geniex"),
            ("u", "update geniex"),
            ("e", "cloud env"),
            ("n", "network"),
            ("r", "re-check"));

    private Navigator? navigator;

    #endregion

    #region Properties

    public string Crumb => "Doctor";

    #endregion

    #region Public Methods

    public async Task Build(Navigator nav)
    {
        navigator = nav;

        var loading = Controls.Markup(Styles.Dim($"{Styles.Ic.Bolt} Running checks…")).Build();
        nav.Window.AddControl(loading);

        var checks = await doctor.RunChecks();
        nav.Window.RemoveContent(loading);

        var report = Ui.Markup(RenderChecks(checks));
        var panel = Controls.ScrollablePanel().WithVerticalScroll(ScrollMode.Scroll).AddControl(report).Build();
        nav.Window.AddControl(panel);
        nav.Window.AddControl(Controls.Markup(ActionsHint).Build());
        nav.Window.FocusControl(panel);
    }

    public bool HandleKey(ConsoleKeyInfo key)
    {
        if (navigator is null)
        {
            return false;
        }

        switch (char.ToLowerInvariant(key.KeyChar))
        {
            case 'b':
                RunSetup("Install base prerequisites", setup.InstallBasePrerequisites);
                return true;
            case 'l':
                RunSetup("Download llama.cpp quantizer", setup.DownloadLlamaCppQuantizer);
                return true;
            case 'g':
                RunSetup("Install GenieX runtime", setup.InstallGeniex);
                return true;
            case 'u':
                RunSetup("Update GenieX runtime", setup.UpdateGeniex);
                return true;
            case 'e':
                RunCloudSetup();
                return true;
            case 'n':
                ShowNetwork();
                return true;
            case 'r':
                navigator.RunGuarded(navigator.Refresh, Crumb);
                return true;
            default:
                return false;
        }
    }

    #endregion

    #region Private Methods

    private void RunSetup(string title, Func<Action<string>, CancellationToken, Task<Result>> work)
    {
        navigator!.RunGuarded(async () =>
        {
            await OutputRunner.Run(navigator.System, title, work);
            await navigator.Refresh();
        }, Crumb);
    }

    private void RunCloudSetup()
    {
        navigator!.RunGuarded(async () =>
        {
            var token = await Ui.Prompt(navigator.System, "AI Hub token", "Qualcomm AI Hub API token (blank to skip):");
            await OutputRunner.Run(navigator.System, "Set up cloud-export env",
                (output, cancellationToken) => setup.SetupCloudExportEnv(string.IsNullOrWhiteSpace(token) ? null : token, output, cancellationToken));
            await navigator.Refresh();
        }, Crumb);
    }

    private void ShowNetwork()
    {
        navigator!.RunGuarded(async () =>
        {
            var checks = await doctor.RunNetworkDiagnostics();
            await TextViewer.Show(navigator.System, "Network diagnostics", RenderChecks(checks), markup: true);
        }, Crumb);
    }

    private static string RenderChecks(IReadOnlyList<DiagnosticCheck> checks) =>
        string.Join('\n', checks.Select(FormatCheck));

    private static string FormatCheck(DiagnosticCheck check)
    {
        var glyph = Styles.StatusGlyph(check.Status == CheckStatus.Ok, check.Status == CheckStatus.Warn);

        return $"{glyph} {Styles.Heading(string.Format("{0,-16}", check.Name))} {Styles.Dim(Ui.EscapeMarkup(check.Detail))}";
    }

    #endregion
}
