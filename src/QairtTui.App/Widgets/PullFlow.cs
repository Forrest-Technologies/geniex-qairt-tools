namespace QairtTui.App.Widgets;


/// <summary>
/// Pulls a model, letting the user pick a GGUF quant with size + RAM-fit shown and the most
/// NPU-friendly fitting quant pre-selected. Mirrors Show-PullQuantFlow.
/// </summary>
public static class PullFlow
{
    #region Public Methods

    public static async Task Pull(
        ConsoleWindowSystem system,
        string modelId,
        IReadinessService readiness,
        IModelStoreService store,
        IMemoryInfo memory,
        string? preselectedQuant = null)
    {
        var quants = await Dialogs.RunWithProgressAsync(system, "Pull", $"Inspecting {modelId}…",
            async (cancellationToken, _) => await readiness.GetGgufQuants(modelId)) ?? [];

        if (quants.Count == 0)
        {
            // Not a GGUF repo — let geniex resolve it.
            await OutputRunner.Run(system, $"Pull {modelId}", (output, cancellationToken) => store.Pull(modelId, output, cancellationToken));
            return;
        }

        var snapshot = memory.Get();

        GgufQuant? chosen = preselectedQuant is not null
            ? quants.FirstOrDefault(q => string.Equals(q.Quant, preselectedQuant, StringComparison.OrdinalIgnoreCase))
            : null;

        if (chosen is null)
        {
            var recommended = Recommend(quants, snapshot);
            var options = quants.Select(q => Describe(q, snapshot)).ToList();

            var index = await SelectDialog.Show(system, $"Pull {ModelIdentity.Leaf(modelId)}", options, Styles.Muted("best pick pre-selected"), recommended);
            if (index is not int i)
            {
                return;
            }

            chosen = quants[i];
        }

        var fit = RamFitCalculator.Evaluate(chosen.SizeBytes, 0, snapshot.FreeBytes, snapshot.TotalBytes);
        if (fit.Verdict is RamFitVerdict.Evict or RamFitVerdict.Disk
            && !await Ui.Confirm(system, "RAM fit", $"{Styles.Accent(chosen.Quant)} is {Styles.RamFit(fit)} — {Styles.Muted(fit.Detail)}. Pull anyway?"))
        {
            return;
        }

        await OutputRunner.Run(system, $"Pull {ModelIdentity.Leaf(modelId)}:{chosen.Quant}",
            (output, cancellationToken) => store.Pull($"{modelId}:{chosen.Quant}", output, cancellationToken));
    }

    #endregion

    #region Private Methods

    private static int Recommend(IReadOnlyList<GgufQuant> quants, MemorySnapshot memory)
    {
        var indexed = quants.Select((quant, index) => (quant, index)).ToList();
        var fitting = indexed
            .Where(x => RamFitCalculator.Evaluate(x.quant.SizeBytes, 0, memory.FreeBytes, memory.TotalBytes).Verdict
                is RamFitVerdict.Fits or RamFitVerdict.Tight)
            .ToList();

        var pool = fitting.Count > 0 ? fitting : indexed;
        return pool
            .OrderBy(x => QuantRanker.NpuRank(x.quant.Quant))
            .ThenByDescending(x => x.quant.SizeBytes)
            .First().index;
    }

    private static string Describe(GgufQuant quant, MemorySnapshot memory)
    {
        var fit = RamFitCalculator.Evaluate(quant.SizeBytes, 0, memory.FreeBytes, memory.TotalBytes);
        var npu = QuantRanker.NpuRank(quant.Quant) == 0 ? $"  {Styles.Warn($"{Styles.Ic.Star} NPU")}" : string.Empty;
        return $"{Styles.Accent($"{Styles.Ic.Model} {quant.Quant,-12}")} {Styles.Dim($"{SizeText.Humanize(quant.SizeBytes),10}")}   {Styles.RamFit(fit)}{npu}";
    }

    #endregion
}
