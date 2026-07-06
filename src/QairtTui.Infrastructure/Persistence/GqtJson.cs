namespace QairtTui.Infrastructure.Persistence;


/// <summary>
/// Centralized JSON options for all persisted files. Property names are written verbatim (PascalCase)
/// and enums as numbers so files stay interchangeable with the PowerShell front end.
/// </summary>
public static class GqtJson
{
    #region Properties

    public static JsonSerializerOptions Options { get; } = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.Never,
        // System.Text.Json throws on non-finite doubles by default. Older cache files (and any shared
        // ~/.gqt file the PowerShell front end wrote) can carry "Infinity"/"NaN" tokens, so read/write
        // them as named literals rather than letting a single bad value break the whole file.
        NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowNamedFloatingPointLiterals
    };

    #endregion
}
