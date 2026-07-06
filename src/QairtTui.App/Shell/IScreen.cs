namespace QairtTui.App.Shell;


/// <summary>
/// A single console screen. Screens build their controls into the shared full-screen window and
/// react to hotkeys. Navigation is a stack managed by <see cref="Navigator"/>.
/// </summary>
public interface IScreen
{
    #region Properties

    /// <summary>Short breadcrumb label (e.g. "Find", "Chat").</summary>
    string Crumb { get; }

    #endregion

    #region Public Methods

    /// <summary>Populates the window with this screen's controls. May await data loads.</summary>
    Task Build(Navigator navigator);

    /// <summary>
    /// Handles a hotkey synchronously. Return true to consume it (and kick off any async work
    /// as fire-and-forget via <see cref="Navigator.RunGuarded"/>). Default: not handled.
    /// </summary>
    bool HandleKey(ConsoleKeyInfo key) => false;

    #endregion
}
