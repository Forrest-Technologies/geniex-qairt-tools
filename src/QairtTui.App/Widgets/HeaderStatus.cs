using QairtTui.Services.Compute;

namespace QairtTui.App.Widgets;


/// <summary>
/// Builds the crafted status line: brand chip, geniex/HF/server health, chipset, compute (with the most
/// recent auto resolution when in auto mode), RAM (colored by pressure), and a clock. The server probe
/// is cached with a backoff after repeated failures so a wedged/absent server can't make the header
/// hammer the port every refresh. Mirrors New-HeaderLines / Update-EnvStatus.
/// </summary>
public sealed class HeaderStatus(
    IGeniexEnvironment environment,
    ISettingsAccessor settings,
    IServerService server,
    IComputeAdvisorService advisor,
    IMemoryInfo memory)
{
    #region Private Fields

    private static readonly TimeSpan HealthyProbeInterval = TimeSpan.FromSeconds(4);
    private static readonly TimeSpan MaxBackoff = TimeSpan.FromSeconds(60);

    private ServerStatus? cachedStatus;
    private DateTimeOffset nextProbeAt = DateTimeOffset.MinValue;
    private int consecutiveFailures;

    #endregion

    #region Public Methods

    public async Task<string> Build(CancellationToken cancellationToken = default)
    {
        var current = settings.Current;

        var geniex = environment.IsGeniexAvailable
            ? Styles.Ok($"{Styles.Ic.Ok} geniex")
            : environment.IsPythonAvailable ? Styles.Warn($"{Styles.Ic.Warn} geniex~py") : Styles.Danger($"{Styles.Ic.Fail} geniex");

        var token = string.IsNullOrEmpty(TokenCleaner.Clean(current.HfToken))
            ? Styles.Danger($"{Styles.Ic.Fail} hf")
            : Styles.Ok($"{Styles.Ic.Ok} hf");

        var status = await ProbeServer(cancellationToken);
        var serverBadge = status is { PortOpen: true }
            ? Styles.Ok($"{Styles.Ic.DotOn} :{status.Endpoint.Port}")
            : Styles.Dim($"{Styles.Ic.DotOff} off");

        var chipset = Styles.Info(current.Chipset.Replace("qualcomm-snapdragon-", string.Empty));
        var compute = FormatCompute(current.Compute);
        var ram = FormatRam(memory.Get());
        var clock = Styles.Dim(DateTime.Now.ToString("HH:mm"));
        var sep = Styles.Dim("·");

        return $"{Styles.Brand}  {geniex}  {token}  {serverBadge}  {sep}  {Styles.Dim(Styles.Ic.Chip)} {chipset}  {compute}  {sep}  {ram}  {sep}  {clock}";
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Returns the server status, probing at most once per refresh window. After a failed probe the
    /// interval doubles (capped at <see cref="MaxBackoff"/>) so a missing server is cheap to poll.
    /// </summary>
    private async Task<ServerStatus?> ProbeServer(CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        if (now < nextProbeAt)
        {
            return cachedStatus;
        }

        try
        {
            var status = await server.GetStatus(cancellationToken);
            cachedStatus = status;
            consecutiveFailures = status.PortOpen ? 0 : consecutiveFailures + 1;
            nextProbeAt = now + BackoffFor(consecutiveFailures);
            return status;
        }
        catch (Exception) when (!cancellationToken.IsCancellationRequested)
        {
            consecutiveFailures++;
            nextProbeAt = now + BackoffFor(consecutiveFailures);
            return cachedStatus;
        }
    }

    private static TimeSpan BackoffFor(int failures)
    {
        if (failures <= 0)
        {
            return HealthyProbeInterval;
        }

        // 4s, 8s, 16s, ... capped. Uses the healthy interval as the base unit.
        var scaled = HealthyProbeInterval * Math.Pow(2, Math.Min(failures, 5));
        return scaled < MaxBackoff ? scaled : MaxBackoff;
    }

    /// <summary>
    /// In auto mode, appends the most recent resolution (e.g. "auto→cpu"); otherwise shows the pinned
    /// unit. Kept cheap — reads the advisor's cached last advice, never re-resolves.
    /// </summary>
    private string FormatCompute(string configured)
    {
        var isAuto = string.Equals(configured.Trim(), "auto", StringComparison.OrdinalIgnoreCase)
            || string.IsNullOrWhiteSpace(configured);

        if (!isAuto)
        {
            return Styles.Accent(configured);
        }

        var resolved = advisor.LastAdvice?.Unit;
        return resolved is null
            ? Styles.Accent("auto")
            : $"{Styles.Accent("auto")}{Styles.Dim("→")}{Styles.Accent(resolved)}";
    }

    private static string FormatRam(MemorySnapshot snapshot)
    {
        if (!snapshot.Known)
        {
            return Styles.Dim("ram ?");
        }

        var ratio = snapshot.TotalBytes > 0 ? (double)snapshot.FreeBytes / snapshot.TotalBytes : 0;
        var value = $"ram {snapshot.FreeGb:0.#}/{snapshot.TotalGb:0.#}G";
        return ratio > 0.4 ? Styles.Ok(value) : ratio > 0.2 ? Styles.Warn(value) : Styles.Danger(value);
    }

    #endregion
}
