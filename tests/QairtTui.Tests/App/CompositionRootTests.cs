using QairtTui.Services.Compute;
using QairtTui.Services.Storage;

namespace QairtTui.Tests.App;


/// <summary>
/// Validates that the whole dependency graph — infrastructure, services, HTTP clients, and the
/// shell — resolves. This catches constructor/registration mismatches at test time rather than at
/// launch. Uses a throwaway GQT_HOME so it never touches the real ~/.gqt.
/// </summary>
public sealed class CompositionRootTests : IDisposable
{
    #region Private Fields

    private readonly string home = Path.Combine(Path.GetTempPath(), $"gqt-di-{Guid.NewGuid():N}");
    private readonly string? previousHome = Environment.GetEnvironmentVariable("GQT_HOME");

    #endregion

    #region Constructors

    public CompositionRootTests()
    {
        Environment.SetEnvironmentVariable("GQT_HOME", home);
    }

    #endregion

    #region Public Methods

    [Fact]
    public void Whole_graph_resolves()
    {
        using var provider = ServiceConfiguration.Build();

        Assert.NotNull(provider.GetRequiredService<AppShell>());
        Assert.NotNull(provider.GetRequiredService<ICatalogService>());
        Assert.NotNull(provider.GetRequiredService<IReadinessService>());
        Assert.NotNull(provider.GetRequiredService<IChatService>());
        Assert.NotNull(provider.GetRequiredService<IServerService>());
        Assert.NotNull(provider.GetRequiredService<IDoctorService>());
        Assert.NotNull(provider.GetRequiredService<IHuggingFaceClient>());
        Assert.NotNull(provider.GetRequiredService<IComputeAdvisorService>());
        Assert.NotNull(provider.GetRequiredService<IModelStorageService>());
        Assert.NotNull(provider.GetRequiredService<IOffloadManifestRepository>());
    }

    [Fact]
    public void Screen_factory_builds_every_menu_destination()
    {
        using var provider = ServiceConfiguration.Build();
        var factory = provider.GetRequiredService<ScreenFactory>();

        Assert.NotNull(factory.Create<MainMenuScreen>());
        Assert.NotNull(factory.Create<FindScreen>());
        Assert.NotNull(factory.Create<SearchScreen>());
        Assert.NotNull(factory.Create<CheckScreen>());
        Assert.NotNull(factory.Create<MyModelsScreen>());
        Assert.NotNull(factory.Create<StorageScreen>());
        Assert.NotNull(factory.Create<ChatEntryScreen>());
        Assert.NotNull(factory.Create<ServerScreen>());
        Assert.NotNull(factory.Create<BenchScreen>());
        Assert.NotNull(factory.Create<ConvertScreen>());
        Assert.NotNull(factory.Create<DoctorScreen>());
        Assert.NotNull(factory.Create<SettingsScreen>());
        Assert.NotNull(factory.Create<HelpScreen>());
        Assert.NotNull(factory.Create<EndpointsScreen>());
        Assert.NotNull(factory.Create<BundlesScreen>());
    }

    [Fact]
    public void Parameterized_screens_build_with_arguments()
    {
        using var provider = ServiceConfiguration.Build();
        var factory = provider.GetRequiredService<ScreenFactory>();

        Assert.NotNull(factory.Create(typeof(ModelActionScreen), "qualcomm/Qwen3-4B"));
        Assert.NotNull(factory.Create(typeof(ChatScreen),
            new ChatTarget { BaseUrl = "http://127.0.0.1:18181/v1", Model = "demo", IsLocal = true }));
    }

    public void Dispose()
    {
        Environment.SetEnvironmentVariable("GQT_HOME", previousHome);
        if (Directory.Exists(home))
        {
            Directory.Delete(home, recursive: true);
        }
    }

    #endregion
}
