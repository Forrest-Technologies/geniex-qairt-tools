namespace QairtTui.Domain;


/// <summary>
/// Groups a GGUF repo's files into quantization variants, summing multi-part sizes.
/// Mirrors Get-HfGgufQuants (skips imatrix files, strips -NNNNN-of-NNNNN part suffixes).
/// </summary>
public static partial class GgufQuantExtractor
{
    #region Private Fields

    [GeneratedRegex(@"(?i)-\d{4,5}-of-\d{4,5}", RegexOptions.CultureInvariant)]
    private static partial Regex PartSuffix();

    [GeneratedRegex(@"(?i)(I?Q\d+_[A-Z0-9_]+|Q\d+|F16|F32|BF16|MXFP4|IQ\d+)", RegexOptions.CultureInvariant)]
    private static partial Regex QuantToken();

    #endregion

    #region Public Methods

    /// <summary>
    /// Builds one <see cref="GgufQuant"/> per quant token, sorted smallest first.
    /// Input is the repo's file list with sizes (siblings from models/&lt;id&gt;?blobs=true).
    /// </summary>
    public static IReadOnlyList<GgufQuant> Extract(IEnumerable<(string FileName, long Size)> files)
    {
        Dictionary<string, (long Size, int Count)> groups = new(StringComparer.OrdinalIgnoreCase);

        foreach (var (fileName, size) in files)
        {
            if (!fileName.EndsWith(".gguf", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (fileName.Contains("imatrix", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var stem = Path.GetFileNameWithoutExtension(fileName);
            var withoutParts = PartSuffix().Replace(stem, string.Empty);

            var tokenMatch = QuantToken().Match(withoutParts);
            var quant = tokenMatch.Success ? tokenMatch.Value.ToUpperInvariant() : withoutParts;

            var existing = groups.TryGetValue(quant, out var value) ? value : (0L, 0);
            groups[quant] = (existing.Item1 + size, existing.Item2 + 1);
        }

        return [.. groups
            .Select(g => new GgufQuant { Quant = g.Key, SizeBytes = g.Value.Size, Files = g.Value.Count })
            .OrderBy(q => q.SizeBytes)];
    }

    #endregion
}
