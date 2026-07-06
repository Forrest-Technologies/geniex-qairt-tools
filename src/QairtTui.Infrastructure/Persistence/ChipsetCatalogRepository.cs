namespace QairtTui.Infrastructure.Persistence;


/// <summary>
/// Reads the static chipset reference from an embedded copy of chipsets.json, so the console
/// never depends on a file existing alongside it.
/// </summary>
public sealed class ChipsetCatalogRepository(ILogger<ChipsetCatalogRepository> logger) : IChipsetCatalogRepository
{
    #region Private Fields

    private static readonly JsonSerializerOptions ChipsetJsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };

    #endregion

    #region Public Methods

    public async Task<ChipsetCatalog> GetCatalog(CancellationToken cancellationToken = default)
    {
        var assembly = typeof(ChipsetCatalogRepository).Assembly;
        var resourceName = assembly.GetManifestResourceNames()
            .FirstOrDefault(n => n.EndsWith("chipsets.json", StringComparison.OrdinalIgnoreCase));

        if (resourceName is null)
        {
            logger.LogError("Embedded chipsets.json resource is missing");
            return new ChipsetCatalog();
        }

        await using var stream = assembly.GetManifestResourceStream(resourceName)!;
        var catalog = await JsonSerializer.DeserializeAsync<ChipsetCatalog>(stream, ChipsetJsonOptions, cancellationToken);
        return catalog ?? new ChipsetCatalog();
    }

    #endregion
}
