namespace QairtTui.Tests.Domain;


public class ModelIdentityTests
{
    #region Public Methods

    [Theory]
    [InlineData("qualcomm/Qwen3-4B", "Qwen3-4B")]
    [InlineData("Qwen3-4B", "Qwen3-4B")]
    public void Leaf_takes_last_segment(string id, string expected)
    {
        Assert.Equal(expected, ModelIdentity.Leaf(id));
    }

    [Theory]
    [InlineData("CohereLabs/North-Mini-Code-1.0-w4a16", "North-Mini-Code-1.0")]
    [InlineData("unsloth/Qwen3-4B-GGUF", "Qwen3-4B")]
    [InlineData("org/Model-int4-awq", "Model")]
    [InlineData("org/Plain-Model", "Plain-Model")]
    public void BaseName_strips_trailing_quant_tokens(string id, string expected)
    {
        Assert.Equal(expected, ModelIdentity.BaseName(id));
    }

    [Theory]
    [InlineData("qualcomm/Qwen3-4B:Q4_0", "qualcomm/Qwen3-4B")]
    [InlineData("qualcomm/Qwen3-4B", "qualcomm/Qwen3-4B")]
    [InlineData("", "")]
    public void StripPrecision_drops_trailing_precision(string id, string expected)
    {
        Assert.Equal(expected, ModelIdentity.StripPrecision(id));
    }

    [Theory]
    [InlineData("qualcomm/Qwen3-4B:Q4_0", "Q4_0")]
    [InlineData("qualcomm/Qwen3-4B", "")]
    [InlineData("qualcomm/Qwen3-4B:", "")]
    public void Precision_takes_token_after_colon(string id, string expected)
    {
        Assert.Equal(expected, ModelIdentity.Precision(id));
    }

    #endregion
}
