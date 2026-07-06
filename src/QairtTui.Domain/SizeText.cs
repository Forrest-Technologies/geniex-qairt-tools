namespace QairtTui.Domain;


/// <summary>
/// Parses and formats human byte sizes. Parsing mirrors ConvertFrom-SizeText for the box-table
/// sizes printed by `geniex list` (e.g. "29 GiB", "6.4 GiB", "800 MiB", "1.2 TB").
/// </summary>
public static partial class SizeText
{
    #region Private Fields

    [GeneratedRegex(@"(?i)([\d.]+)\s*([KMGT]i?B)", RegexOptions.CultureInvariant)]
    private static partial Regex SizePattern();

    #endregion

    #region Public Methods

    /// <summary>Parses "6.4 GiB" style text to bytes; returns 0 when unparseable.</summary>
    public static long Parse(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return 0;
        }

        var match = SizePattern().Match(text);
        if (!match.Success)
        {
            return 0;
        }

        // The number group is permissive ([\d.]+), so a malformed token like "1.2.3" can slip through
        // the regex; TryParse keeps that from throwing up through GeniexListParser into My Models.
        if (!double.TryParse(match.Groups[1].Value, System.Globalization.NumberStyles.Float,
            System.Globalization.CultureInfo.InvariantCulture, out var value))
        {
            return 0;
        }

        var unit = match.Groups[2].Value.ToUpperInvariant();
        var binary = unit.Contains('I');
        var factor = binary ? 1024.0 : 1000.0;

        var exponent = unit[0] switch
        {
            'K' => 1,
            'M' => 2,
            'G' => 3,
            'T' => 4,
            _ => 0
        };

        return (long)(value * Math.Pow(factor, exponent));
    }

    /// <summary>Formats bytes as a compact binary size (e.g. 6871947673 => "6.4 GB").</summary>
    public static string Humanize(long bytes)
    {
        if (bytes <= 0)
        {
            return "?";
        }

        string[] units = ["B", "KB", "MB", "GB", "TB"];
        double size = bytes;
        var unit = 0;
        while (size >= 1024 && unit < units.Length - 1)
        {
            size /= 1024;
            unit++;
        }

        return unit == 0
            ? $"{(long)size} {units[unit]}"
            : $"{size:0.#} {units[unit]}";
    }

    /// <summary>Formats a plain count compactly (e.g. 12345 => "12k", 2500000 => "2.5M").</summary>
    public static string HumanizeCount(long count)
    {
        if (count < 1000)
        {
            return count.ToString();
        }

        string[] units = ["k", "M", "B"];
        double value = count;
        var unit = -1;
        while (value >= 1000 && unit < units.Length - 1)
        {
            value /= 1000;
            unit++;
        }

        return $"{value:0.#}{units[unit]}";
    }

    #endregion
}
