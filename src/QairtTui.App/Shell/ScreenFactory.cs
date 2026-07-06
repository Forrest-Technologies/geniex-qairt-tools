namespace QairtTui.App.Shell;


/// <summary>
/// Creates screens with their service dependencies injected. A factory is warranted here because
/// screens need many injected services that cannot be passed as plain parameters.
/// </summary>
public sealed class ScreenFactory(IServiceProvider services)
{
    #region Public Methods

    public T Create<T>() where T : IScreen => ActivatorUtilities.CreateInstance<T>(services);

    public IScreen Create(Type screenType, params object[] arguments) =>
        (IScreen)ActivatorUtilities.CreateInstance(services, screenType, arguments);

    /// <summary>
    /// Resolves a registered service. Lets shared launch helpers (e.g. ChatLauncher) reach cross-cutting
    /// services without threading them through every screen call site.
    /// </summary>
    public T Get<T>() where T : notnull => services.GetRequiredService<T>();

    #endregion
}
