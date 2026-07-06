namespace QairtTui.Tests.Domain;


public class SizeTextTests
{
    #region Public Methods

    [Fact]
    public void Parses_gibibytes()
    {
        Assert.Equal((long)(6.4 * 1024 * 1024 * 1024), SizeText.Parse("6.4 GiB"));
    }

    [Fact]
    public void Parses_mebibytes()
    {
        Assert.Equal(800L * 1024 * 1024, SizeText.Parse("800 MiB"));
    }

    [Fact]
    public void Parses_decimal_terabytes()
    {
        Assert.Equal((long)(1.2 * 1000 * 1000 * 1000 * 1000), SizeText.Parse("1.2 TB"));
    }

    [Fact]
    public void Unparseable_returns_zero()
    {
        Assert.Equal(0, SizeText.Parse("n/a"));
        Assert.Equal(0, SizeText.Parse(null));
    }

    [Fact]
    public void Malformed_number_returns_zero_without_throwing()
    {
        // The permissive [\d.]+ group can match a malformed token; parsing must not throw.
        Assert.Equal(0, SizeText.Parse("1.2.3 GiB"));
    }

    [Fact]
    public void Humanize_round_trips_to_readable()
    {
        Assert.Equal("6.4 GB", SizeText.Humanize((long)(6.4 * 1024 * 1024 * 1024)));
    }

    [Theory]
    [InlineData(0, "0")]
    [InlineData(999, "999")]
    [InlineData(12345, "12.3k")]
    [InlineData(2_500_000, "2.5M")]
    public void HumanizeCount_formats_compactly(long count, string expected)
    {
        Assert.Equal(expected, SizeText.HumanizeCount(count));
    }

    #endregion
}
