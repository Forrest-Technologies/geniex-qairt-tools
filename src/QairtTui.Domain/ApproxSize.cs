namespace QairtTui.Domain;


/// <summary>
/// Estimates a model's download size from its name alone (~0.62 GB per billion parameters),
/// used to show a size + RAM-fit badge before any files are inspected. Mirrors Get-ApproxSizeFromName.
/// </summary>
public static class ApproxSize
{
    #region Private Fields

    private const double GbPerBillion = 0.62;

    #endregion

    #region Public Methods

    /// <summary>Estimated size in GB, or null when the parameter count can't be inferred.</summary>
    public static double? FromName(string modelId)
    {
        var billions = ModelSizing.ParamBillions(modelId);
        return double.IsPositiveInfinity(billions) ? null : billions * GbPerBillion;
    }

    /// <summary>Estimated size in bytes, or 0 when unknown.</summary>
    public static long BytesFromName(string modelId)
    {
        var gb = FromName(modelId);
        return gb is null ? 0 : (long)(gb.Value * 1024 * 1024 * 1024);
    }

    #endregion
}
