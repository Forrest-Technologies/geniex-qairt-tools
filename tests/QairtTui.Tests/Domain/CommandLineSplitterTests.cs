namespace QairtTui.Tests.Domain;


public class CommandLineSplitterTests
{
    #region Public Methods

    [Fact]
    public void Splits_on_whitespace()
    {
        Assert.Equal(["list", "--all"], CommandLineSplitter.Split("list --all"));
    }

    [Fact]
    public void Collapses_runs_of_whitespace()
    {
        Assert.Equal(["a", "b", "c"], CommandLineSplitter.Split("  a   b\tc  "));
    }

    [Fact]
    public void Keeps_double_quoted_span_as_one_token()
    {
        Assert.Equal(["pull", "org/name", "--local-path", "C:\\Program Files\\model"],
            CommandLineSplitter.Split("pull org/name --local-path \"C:\\Program Files\\model\""));
    }

    [Fact]
    public void Quotes_can_be_mid_token()
    {
        Assert.Equal(["--path=a b"], CommandLineSplitter.Split("--path=\"a b\""));
    }

    [Fact]
    public void Doubled_quote_inside_quotes_is_a_literal_quote()
    {
        Assert.Equal(["say \"hi\""], CommandLineSplitter.Split("\"say \"\"hi\"\"\""));
    }

    [Fact]
    public void Empty_and_whitespace_yield_no_tokens()
    {
        Assert.Empty(CommandLineSplitter.Split(null));
        Assert.Empty(CommandLineSplitter.Split(""));
        Assert.Empty(CommandLineSplitter.Split("   "));
    }

    [Fact]
    public void Unbalanced_trailing_quote_is_tolerated()
    {
        Assert.Equal(["a", "b c"], CommandLineSplitter.Split("a \"b c"));
    }

    [Fact]
    public void Empty_quoted_string_is_an_empty_token()
    {
        Assert.Equal(["--name", ""], CommandLineSplitter.Split("--name \"\""));
    }

    #endregion
}
