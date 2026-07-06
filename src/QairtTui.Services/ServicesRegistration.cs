using QairtTui.Services.Compute;
using QairtTui.Services.Storage;

namespace QairtTui.Services;


/// <summary>
/// Wires every service in this project into a DI container behind its interface.
/// </summary>
public static class ServicesRegistration
{
    #region Public Methods

    public static IServiceCollection AddQairtServices(this IServiceCollection services)
    {
        services.AddSingleton<IGeniexEnvironment, GeniexEnvironment>();
        services.AddSingleton<IProcessRunner, ProcessRunner>();
        services.AddSingleton<IGeniexRunner, GeniexRunner>();
        services.AddSingleton<IMemoryInfo, MemoryInfo>();

        services.AddSingleton<ISettingsService, SettingsService>();
        services.AddSingleton<ISettingsAccessor>(sp => sp.GetRequiredService<ISettingsService>());

        services.AddSingleton<ICatalogService, CatalogService>();
        services.AddSingleton<IReadinessService, ReadinessService>();
        services.AddSingleton<IModelStoreService, ModelStoreService>();
        services.AddSingleton<IServerService, ServerService>();
        services.AddSingleton<IChatService, ChatService>();
        services.AddSingleton<IBenchmarkService, BenchmarkService>();
        services.AddSingleton<IShootoutService, ShootoutService>();
        services.AddSingleton<IComputeAdvisorService, ComputeAdvisorService>();
        services.AddSingleton<IBundleService, BundleService>();
        services.AddSingleton<IModelStorageService, ModelStorageService>();
        services.AddSingleton<IConversionService, ConversionService>();
        services.AddSingleton<ISetupService, SetupService>();
        services.AddSingleton<IDoctorService, DoctorService>();

        services.AddHttpClient<IHuggingFaceClient, HuggingFaceClient>(client =>
        {
            client.BaseAddress = new Uri("https://huggingface.co");
            client.DefaultRequestHeaders.UserAgent.ParseAdd("gqt-console");
        });

        services.AddHttpClient("openai");

        return services;
    }

    #endregion
}
