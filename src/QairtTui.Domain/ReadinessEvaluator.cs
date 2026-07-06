namespace QairtTui.Domain;


/// <summary>
/// Decides whether GenieX can run a repo, from its file list, tags, and chipset bundle
/// availability. Pure mirror of Get-Readiness / Test-Model.ps1.
/// </summary>
public static partial class ReadinessEvaluator
{
    #region Private Fields

    [GeneratedRegex(@"(?i)^(compressed-tensors|awq|gptq|fp8|mlx|exl2)$", RegexOptions.CultureInvariant)]
    private static partial Regex QuantFormatTag();

    #endregion

    #region Public Methods

    public static Readiness Evaluate(
        string id,
        bool repoFound,
        IReadOnlyList<string> filenames,
        IReadOnlyList<string> tags,
        BundleAvailability bundle)
    {
        var baseName = ModelIdentity.BaseName(id);

        if (!repoFound)
        {
            return new Readiness { Id = id, Status = ReadinessStatus.Missing, BaseName = baseName };
        }

        var hasGguf = bundle.HasGguf
            || filenames.Any(f => f.EndsWith(".gguf", StringComparison.OrdinalIgnoreCase))
            || tags.Any(t => t.Equals("gguf", StringComparison.OrdinalIgnoreCase));

        var hasSafetensors = filenames.Any(f => f.EndsWith(".safetensors", StringComparison.OrdinalIgnoreCase));
        var quantFormats = tags.Where(t => QuantFormatTag().IsMatch(t)).ToList();

        List<string> runtimes = [];
        if (bundle.HasQairt)
        {
            runtimes.Add("geniex_qairt");
        }

        if (bundle.HasGenie)
        {
            runtimes.Add("genie");
        }

        var status =
            bundle.HasNpuBundle ? ReadinessStatus.Bundle :
            hasGguf ? ReadinessStatus.Gguf :
            ReadinessStatus.Blocked;

        return new Readiness
        {
            Id = id,
            Status = status,
            BaseName = baseName,
            Runtimes = runtimes,
            Qairt = bundle.Qairt,
            HasSafetensors = hasSafetensors,
            QuantFormats = quantFormats
        };
    }

    #endregion
}
