namespace QairtTui.App.Screens;


/// <summary>
/// Prompts for a HuggingFace repo id and opens the readiness verdict. Mirrors Show-CheckScreen.
/// </summary>
public sealed class CheckScreen(ISettingsAccessor settings, ScreenFactory screens) : IScreen
{
    #region Properties

    public string Crumb => "Check";

    #endregion

    #region Public Methods

    public async Task Build(Navigator nav)
    {
        nav.Window.AddControl(Ui.Markup(
            $"{Styles.Section("Check a model id")}\n\n" +
            Styles.Muted("Paste a HuggingFace repo id (or a full huggingface.co URL). Remember: a name like\n" +
            "'-w4a16' is a precision label, not a Qualcomm bundle — GenieX needs a GGUF or a QNN bundle to\n" +
            "run it on the NPU.")));

        var recents = settings.Current.RecentModels;
        var id = recents.Count > 0 ? await PickOrType(nav) : await Type(nav);
        if (string.IsNullOrWhiteSpace(id))
        {
            nav.System.ToastService.Show("No id entered", NotificationSeverity.Info);
            await nav.Pop();
            return;
        }

        await nav.Replace(screens.Create(typeof(ModelActionScreen), HfUrlNormalizer.Normalize(id)));
    }

    #endregion

    #region Private Methods

    private async Task<string?> PickOrType(Navigator nav)
    {
        var recents = settings.Current.RecentModels;
        var options = recents.Select(m => $"{Styles.Accent(Styles.Ic.Model)} {m}").Append(Styles.Muted("type an id…")).ToList();

        var index = await SelectDialog.Show(nav.System, "Check a model", options);
        if (index is not int i)
        {
            return null;
        }

        return i < recents.Count ? recents[i] : await Type(nav);
    }

    private static Task<string?> Type(Navigator nav) => Ui.Prompt(nav.System, "Check a model", "HuggingFace repo id:");

    #endregion
}
