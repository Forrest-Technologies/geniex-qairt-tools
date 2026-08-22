using QairtTui.Services.Server;

namespace QairtTui.Tests.Services;

public class ServerServiceCommandTests
{
    // The real geniex lives in a spaced path ("…\GenieX CLI\geniex.exe"). cmd /c strips the first
    // and last quote on the line, so without an outer wrap it splits the exe path at the space and
    // the launch fails instantly with no captured output.
    private static readonly IReadOnlyList<string> Invocation =
    [
        @"C:\Users\me\AppData\Local\GenieX CLI\geniex.exe",
        "serve", "--skip-update", "--host", "127.0.0.1:18181", "--keepalive", "300"
    ];

    private const string Log = @"C:\Users\me\.gqt\logs\server.log";
    private const string Err = @"C:\Users\me\.gqt\logs\server.err.log";

    [Fact]
    public void Wraps_whole_command_in_one_outer_quote_pair()
    {
        var args = ServerService.BuildWindowsServeArguments(Invocation, Log, Err);

        Assert.StartsWith("/c \"", args);
        Assert.EndsWith("\"", args);
    }

    [Fact]
    public void Keeps_the_spaced_executable_path_quoted_inside_the_wrap()
    {
        var args = ServerService.BuildWindowsServeArguments(Invocation, Log, Err);

        Assert.Contains("\"C:\\Users\\me\\AppData\\Local\\GenieX CLI\\geniex.exe\"", args);
    }

    [Fact]
    public void Redirects_stdout_and_stderr_to_the_log_files_inside_the_wrap()
    {
        var args = ServerService.BuildWindowsServeArguments(Invocation, Log, Err);

        Assert.Contains($">> \"{Log}\"", args);
        Assert.Contains($"2>> \"{Err}\"", args);

        // Both redirections must sit before the closing wrap quote, not after it.
        Assert.EndsWith($"2>> \"{Err}\"\"", args);
    }
}
