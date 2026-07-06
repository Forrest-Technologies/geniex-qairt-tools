namespace QairtTui.Tests.Domain;


public class HfUrlNormalizerTests
{
    #region Public Methods

    [Theory]
    [InlineData("qualcomm/Qwen3-4B", "qualcomm/Qwen3-4B")]
    [InlineData("https://huggingface.co/qualcomm/Qwen3-4B", "qualcomm/Qwen3-4B")]
    [InlineData("http://huggingface.co/qualcomm/Qwen3-4B", "qualcomm/Qwen3-4B")]
    [InlineData("https://www.huggingface.co/qualcomm/Qwen3-4B", "qualcomm/Qwen3-4B")]
    [InlineData("https://huggingface.co/qualcomm/Qwen3-4B/tree/main", "qualcomm/Qwen3-4B")]
    [InlineData("https://huggingface.co/qualcomm/Qwen3-4B/blob/main/README.md", "qualcomm/Qwen3-4B")]
    [InlineData("https://huggingface.co/qualcomm/Qwen3-4B/resolve/main/model.gguf", "qualcomm/Qwen3-4B")]
    [InlineData("https://huggingface.co/qualcomm/Qwen3-4B/discussions/1", "qualcomm/Qwen3-4B")]
    [InlineData("https://huggingface.co/qualcomm/Qwen3-4B/", "qualcomm/Qwen3-4B")]
    [InlineData("  https://huggingface.co/qualcomm/Qwen3-4B  ", "qualcomm/Qwen3-4B")]
    [InlineData("https://huggingface.co/qualcomm/Qwen3-4B?query=1", "qualcomm/Qwen3-4B")]
    [InlineData("", "")]
    public void Normalize_strips_host_and_trailing_route(string input, string expected)
    {
        Assert.Equal(expected, HfUrlNormalizer.Normalize(input));
    }

    #endregion
}
