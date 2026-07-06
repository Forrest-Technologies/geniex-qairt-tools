namespace QairtTui.Domain;


/// <summary>
/// Parses the U+2502 box-drawing table printed by `geniex list`. Mirrors Get-GeniexModels,
/// including the deliberate null-vs-empty distinction: null means "the store could not be read"
/// (geniex missing/errored), an empty list means "the store is readable but has no models".
/// </summary>
public static class GeniexListParser
{
    #region Public Methods

    public static IReadOnlyList<GeniexModel>? Parse(string? output)
    {
        if (output is null)
        {
            return null;
        }

        if (output.Contains("GenieX is not installed", StringComparison.OrdinalIgnoreCase)
            || output.Contains("geniex error:", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        List<GeniexModel> models = [];

        foreach (var raw in output.Split('\n'))
        {
            var line = raw.TrimEnd('\r');
            if (!line.Contains('│') && !line.Contains('|'))
            {
                continue;
            }

            var cells = line
                .Split('│', '|')
                .Select(c => c.Trim())
                .Where(c => c.Length > 0)
                .ToList();

            if (cells.Count < 2)
            {
                continue;
            }

            var name = cells[0];
            if (name.Equals("NAME", StringComparison.OrdinalIgnoreCase) || !name.Any(char.IsLetterOrDigit))
            {
                continue;
            }

            var sizeText = cells[1];
            var precisions = cells.Count > 2
                ? cells[2].Split(',').Select(p => p.Trim()).Where(p => p.Length > 0).ToList()
                : [];

            models.Add(new GeniexModel
            {
                Name = name,
                SizeText = sizeText,
                SizeBytes = SizeText.Parse(sizeText),
                Precisions = precisions
            });
        }

        return models;
    }

    #endregion
}
