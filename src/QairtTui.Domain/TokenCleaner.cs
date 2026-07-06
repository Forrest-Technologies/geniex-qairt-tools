namespace QairtTui.Domain;


/// <summary>
/// Strips non-printable-ASCII characters from a pasted token. A BOM or trailing newline in a
/// token otherwise crashes HTTP header assignment. Mirrors Get-CleanToken.
/// </summary>
public static partial class TokenCleaner
{
    #region Private Fields

    [GeneratedRegex(@"[^\x21-\x7E]", RegexOptions.CultureInvariant)]
    private static partial Regex NonPrintableAscii();

    #endregion

    #region Public Methods

    public static string Clean(string? token) =>
        string.IsNullOrEmpty(token) ? string.Empty : NonPrintableAscii().Replace(token, string.Empty);

    #endregion
}
