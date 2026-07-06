namespace QairtTui.Domain;


/// <summary>
/// Pure heuristics for estimating a model's parameter count from its id.
/// Mirrors the PowerShell Get-ParamBillions behaviour so ranking stays identical.
/// </summary>
public static partial class ModelSizing
{
    #region Private Fields

    [GeneratedRegex(@"(\d+(?:\.\d+)?)\s*[bB]\b", RegexOptions.CultureInvariant)]
    private static partial Regex WordBoundaryBillions();

    [GeneratedRegex(@"(\d+(?:\.\d+)?)[bB](?:-|_|$)", RegexOptions.CultureInvariant)]
    private static partial Regex DelimitedBillions();

    #endregion

    #region Public Methods

    /// <summary>
    /// Rough parameter count in billions parsed from a model id (e.g. "Qwen3-4B" => 4.0).
    /// Returns <see cref="double.PositiveInfinity"/> when the size is unknown so it sorts last.
    /// </summary>
    public static double ParamBillions(string modelId)
    {
        if (string.IsNullOrWhiteSpace(modelId))
        {
            return double.PositiveInfinity;
        }

        var wordMatch = WordBoundaryBillions().Match(modelId);
        if (wordMatch.Success)
        {
            return double.Parse(wordMatch.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
        }

        var delimitedMatch = DelimitedBillions().Match(modelId);
        if (delimitedMatch.Success)
        {
            return double.Parse(delimitedMatch.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
        }

        return double.PositiveInfinity;
    }

    #endregion
}
