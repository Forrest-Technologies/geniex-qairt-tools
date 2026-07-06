namespace QairtTui.Domain;


/// <summary>
/// Normalizes what a user pastes into a "HuggingFace repo id" prompt: a bare id, or a full HF URL
/// with a scheme, host, and trailing path (/tree/main, /blob/..., /resolve/..., query, fragment).
/// </summary>
public static partial class HfUrlNormalizer
{
    #region Private Fields

    [GeneratedRegex(@"(?i)^https?://(www\.)?huggingface\.co/", RegexOptions.CultureInvariant)]
    private static partial Regex HostPrefix();

    [GeneratedRegex(@"(?i)/(tree|blob|resolve|commit|discussions)(/.*)?$", RegexOptions.CultureInvariant)]
    private static partial Regex TrailingRoute();

    #endregion

    #region Public Methods

    /// <summary>
    /// Strips a "https://huggingface.co/" prefix and any trailing route (/tree/main, /blob/...),
    /// query string, or fragment, leaving a bare "org/name" (or "name") repo id. Non-URL input is
    /// trimmed and returned as-is.
    /// </summary>
    public static string Normalize(string input)
    {
        var trimmed = input.Trim();
        if (trimmed.Length == 0)
        {
            return trimmed;
        }

        var withoutHost = HostPrefix().Replace(trimmed, string.Empty);
        var withoutQuery = withoutHost.Split('?', 2)[0].Split('#', 2)[0];
        var withoutRoute = TrailingRoute().Replace(withoutQuery, string.Empty);

        return withoutRoute.Trim('/');
    }

    #endregion
}
