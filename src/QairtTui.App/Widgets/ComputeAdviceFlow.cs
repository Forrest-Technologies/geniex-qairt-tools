using QairtTui.Services.Compute;

namespace QairtTui.App.Widgets;


/// <summary>
/// Surfaces the auto-compute recommendation before a chat starts and, when the model has never been
/// measured, offers a single-keypress calibration (the compute shootout). Because served chat runs
/// through the GenieX server — which cannot be steered to a compute unit — the wording is honest: the
/// advice tells the user what the infer/shootout paths would pick, not what the current chat will use.
///
/// Calibration is only offered when it is safe: never when the server already holds that model loaded
/// (the shootout would fight it for the runtime) and never when a second in-flight copy would not
/// comfortably fit in RAM alongside a server-held copy.
/// </summary>
public static class ComputeAdviceFlow
{
    #region Public Methods

    /// <summary>
    /// Resolves and shows the compute advice for a served id, optionally calibrating. Best-effort and
    /// non-fatal: any failure just skips the surface so the chat still opens. Returns the final advice.
    /// </summary>
    public static async Task<ComputeAdvice?> ResolveAndOffer(
        Navigator navigator,
        IComputeAdvisorService advisor,
        IShootoutService shootout,
        IModelStoreService store,
        IMemoryInfo memory,
        IReadOnlyList<string> servedModels,
        string servedId,
        bool servedChat)
    {
        var advice = await advisor.Advise(servedId);

        // A forced (pinned) unit needs no measurement dance — the header already shows it.
        if (advice.Source == ComputeAdviceSource.Forced)
        {
            return advice;
        }

        if (advice.Source == ComputeAdviceSource.Measured)
        {
            await Ui.Message(navigator.System, "Compute", Describe(advice, servedChat));
            return advice;
        }

        // Heuristic (unmeasured): offer calibration when it is safe, otherwise explain why not.
        var skip = await CalibrationBlockReason(servedId, servedModels, store, memory);
        if (skip is not null)
        {
            await Ui.Message(navigator.System, "Compute", $"{Describe(advice, servedChat)}\n\n{Styles.Dim(skip)}");
            return advice;
        }

        var calibrate = await Ui.Confirm(navigator.System, "Compute",
            $"{Describe(advice, servedChat)}\n\n{Styles.Body("Calibrate now? Runs this model once on each compute unit (~a minute) to measure the real best.")}",
            ok: "Calibrate", cancel: "Skip");

        if (!calibrate)
        {
            return advice;
        }

        await OutputRunner.Run(navigator.System, $"Calibrate compute — {servedId}",
            async (output, cancellationToken) =>
            {
                var result = await shootout.Run(servedId, output, cancellationToken);
                return result.Succeeded ? Result.Ok() : Result.Fail(result.Error ?? "Calibration produced no usable results.");
            });

        // Re-resolve against the freshly written measurements.
        var measured = await advisor.Advise(servedId);
        await Ui.Message(navigator.System, "Compute", Describe(measured, servedChat));
        return measured;
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// The advice line, phrased honestly for the transport. For served chat the compute cannot be
    /// forced, so the recommendation is framed as what the infer/shootout paths would use.
    /// </summary>
    private static string Describe(ComputeAdvice advice, bool servedChat)
    {
        var unit = Styles.Accent(advice.Unit);

        if (!servedChat)
        {
            return $"{Styles.Section("Auto compute")}\n{unit} {Styles.Dim("·")} {Styles.Muted(advice.Reason)}";
        }

        // GGUF server load defaults to hybrid; the server ignores any requested compute field.
        var bestLabel = advice.Source == ComputeAdviceSource.Measured ? "measured best" : "suggested";
        return $"{Styles.Section("Auto compute")}\n" +
               $"{Styles.Muted("server load default: hybrid")} {Styles.Dim("·")} {Styles.Muted($"{bestLabel}: {advice.Unit}")}\n" +
               $"{Styles.Dim("served chat can't force compute; infer/shootout paths use it.")}\n" +
               $"{Styles.Dim(advice.Reason)}";
    }

    /// <summary>
    /// Returns a human reason to skip calibration, or null when it is safe to offer. Guards: the server
    /// already holds the model (a shootout would fight it for the runtime), and — per RamFitCalculator —
    /// a second in-flight copy not comfortably fitting alongside a server-held one (doubles RAM).
    /// </summary>
    private static async Task<string?> CalibrationBlockReason(
        string servedId, IReadOnlyList<string> servedModels, IModelStoreService store, IMemoryInfo memory)
    {
        var name = ModelIdentity.StripPrecision(servedId);
        var leaf = ModelIdentity.Leaf(name);
        if (servedModels.Any(m => m.Contains(leaf, StringComparison.OrdinalIgnoreCase)))
        {
            return "Skipping calibration: the server has this model loaded — stop it first to measure cleanly.";
        }

        var snapshot = memory.Get();
        if (!snapshot.Known)
        {
            return null;
        }

        var sizeBytes = await ResolveSizeBytes(store, name);
        if (sizeBytes <= 0)
        {
            return null;
        }

        // A shootout loads its own copy; if the server later holds a keepalive copy that is a second
        // copy in RAM. Require the model to fit at ~2x before offering. Evict/Disk verdicts skip.
        var fit = RamFitCalculator.Evaluate(sizeBytes * 2, 0, snapshot.FreeBytes, snapshot.TotalBytes);
        if (fit.Verdict is RamFitVerdict.Evict or RamFitVerdict.Disk)
        {
            return $"Skipping calibration: two copies won't fit ({snapshot.FreeGb:0.#}G free) — close apps or stop the server, then calibrate from My models.";
        }

        return null;
    }

    private static async Task<long> ResolveSizeBytes(IModelStoreService store, string name)
    {
        try
        {
            var models = await store.GetModels();
            var match = models?.FirstOrDefault(m => string.Equals(m.Name, name, StringComparison.OrdinalIgnoreCase));
            return match?.SizeBytes ?? 0;
        }
        catch (Exception)
        {
            return 0;
        }
    }

    #endregion
}
