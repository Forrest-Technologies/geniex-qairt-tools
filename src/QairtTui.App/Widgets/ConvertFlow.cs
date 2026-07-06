namespace QairtTui.App.Widgets;


/// <summary>
/// The two conversion paths, shared by the Convert and model-action screens. Mirrors
/// Start-LocalConvert and the Cloud branch of Convert-Model.
/// </summary>
public static class ConvertFlow
{
    #region Public Methods

    public static async Task Local(ConsoleWindowSystem system, IConversionService conversion, string? presetModel = null)
    {
        var model = presetModel;
        if (string.IsNullOrWhiteSpace(model))
        {
            model = await Ui.Prompt(system, "Convert — local", "HF repo id or local weights path:");
        }

        if (string.IsNullOrWhiteSpace(model))
        {
            return;
        }

        var quantChoice = await SelectDialog.Show(system, "Quantization",
        [
            $"{Styles.Accent($"{Styles.Ic.Model} Q4_0")}    {Styles.Warn($"{Styles.Ic.Star} recommended")} {Styles.Dim("— best Hexagon NPU")}",
            $"{Styles.Accent($"{Styles.Ic.Model} Q4_K_M")}  {Styles.Dim("(better quality, weaker NPU)")}",
            $"{Styles.Accent($"{Styles.Ic.Model} Q8_0")}    {Styles.Dim("(near-lossless, biggest)")}"
        ]);

        if (quantChoice is not int qi)
        {
            return;
        }

        var quant = qi switch { 1 => "Q4_K_M", 2 => "Q8_0", _ => "Q4_0" };
        var setupTools = await Ui.Confirm(system, "Tooling",
            "Bootstrap llama.cpp tooling if missing? (clones the repo and pip-installs the converter)");

        await OutputRunner.Run(system, $"Convert {ModelIdentity.Leaf(model)} → {quant}",
            (output, cancellationToken) => conversion.ConvertLocal(model.Trim(), quant, setupTools, output, cancellationToken));
    }

    public static async Task Cloud(ConsoleWindowSystem system, IConversionService conversion)
    {
        var package = await Ui.Prompt(system, "Convert — cloud", "qai-hub package (underscores, e.g. qwen3_4b):");
        if (string.IsNullOrWhiteSpace(package))
        {
            return;
        }

        var contextText = await Ui.Prompt(system, "Context length", "optional (blank for the model default):");
        int? contextLength = int.TryParse(contextText, out var value) && value > 0 ? value : null;

        await OutputRunner.Run(system, $"Cloud export {package}",
            (output, cancellationToken) => conversion.ConvertCloud(package.Trim(), contextLength, output, cancellationToken));
    }

    #endregion
}
