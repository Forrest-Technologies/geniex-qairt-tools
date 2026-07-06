namespace QairtTui.App.Screens;


/// <summary>
/// Convert a model: local GGUF (no account) or cloud w4a16 QNN (max NPU perf). Mirrors Show-ConvertScreen.
/// </summary>
public sealed class ConvertScreen(IConversionService conversion) : IScreen
{
    #region Private Fields

    private Navigator? navigator;

    #endregion

    #region Properties

    public string Crumb => "Convert";

    #endregion

    #region Public Methods

    public Task Build(Navigator nav)
    {
        navigator = nav;

        List<ListItem> items =
        [
            new($"{Styles.Key("1")}  {Styles.Accent(Styles.Ic.Chip)} Local — HF → GGUF Q4_0   {Styles.Dim("no account, any model, runs on NPU/GPU/CPU")}") { Tag = 'l' },
            new($"{Styles.Key("2")}  {Styles.Info(Styles.Ic.Bolt)} Cloud — AI Hub w4a16 QNN  {Styles.Dim("needs an API key, max NPU performance")}") { Tag = 'c' }
        ];

        var list = new ListControl(Styles.Title("Convert a model"), items);
        list.ItemActivated += (_, item) =>
        {
            if (item.Tag is char key)
            {
                Trigger(key);
            }
        };

        nav.Window.AddControl(list);
        nav.Window.AddControl(Controls.Markup(
            Styles.Muted("Least friction: try Local first (instant, universal). Use Cloud for maximum NPU perf when qai-hub supports the arch.")).Build());
        nav.Window.FocusControl(list);
        return Task.CompletedTask;
    }

    public bool HandleKey(ConsoleKeyInfo key)
    {
        if (navigator is null)
        {
            return false;
        }

        return char.ToLowerInvariant(key.KeyChar) switch
        {
            '1' or 'l' => Trigger('l'),
            '2' or 'c' => Trigger('c'),
            _ => false
        };
    }

    #endregion

    #region Private Methods

    private bool Trigger(char which)
    {
        if (which == 'l')
        {
            navigator!.RunGuarded(() => ConvertFlow.Local(navigator.System, conversion), Crumb);
        }
        else
        {
            navigator!.RunGuarded(() => ConvertFlow.Cloud(navigator.System, conversion), Crumb);
        }

        return true;
    }

    #endregion
}
