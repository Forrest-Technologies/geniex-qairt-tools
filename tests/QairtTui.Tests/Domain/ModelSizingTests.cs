namespace QairtTui.Tests.Domain;


public class ModelSizingTests
{
    #region Public Methods

    [Theory]
    [InlineData("Qwen3-4B", 4.0)]
    [InlineData("qualcomm/Qwen3-4B-Instruct-2507", 4.0)]
    [InlineData("Llama-v3.2-1B", 1.0)]
    [InlineData("Qwen2.5-VL-7B", 7.0)]
    [InlineData("gemma-2-2b-it", 2.0)]
    public void ParamBillions_parses_known_sizes(string modelId, double expected)
    {
        Assert.Equal(expected, ModelSizing.ParamBillions(modelId));
    }

    [Theory]
    [InlineData("some-mystery-model")]
    [InlineData("")]
    public void ParamBillions_returns_infinity_when_unknown(string modelId)
    {
        Assert.True(double.IsPositiveInfinity(ModelSizing.ParamBillions(modelId)));
    }

    #endregion
}
