namespace QairtTui.Domain;


/// <summary>
/// Formats a timestamp as a compact age (e.g. "3d", "2w", "5mo", "1y") for search result rows.
/// </summary>
public static class AgeFormatter
{
    #region Public Methods

    public static string Format(DateTimeOffset createdAt, DateTimeOffset now)
    {
        var span = now - createdAt;
        if (span < TimeSpan.Zero)
        {
            span = TimeSpan.Zero;
        }

        return span switch
        {
            { TotalMinutes: < 1 } => "now",
            { TotalHours: < 1 } => $"{(int)span.TotalMinutes}m",
            { TotalDays: < 1 } => $"{(int)span.TotalHours}h",
            { TotalDays: < 7 } => $"{(int)span.TotalDays}d",
            { TotalDays: < 30 } => $"{(int)(span.TotalDays / 7)}w",
            { TotalDays: < 365 } => $"{(int)(span.TotalDays / 30)}mo",
            _ => $"{(int)(span.TotalDays / 365)}y"
        };
    }

    #endregion
}
