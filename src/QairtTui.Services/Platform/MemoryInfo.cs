namespace QairtTui.Services.Platform;


/// <summary>
/// A snapshot of physical memory.
/// </summary>
public sealed record MemorySnapshot
{
    #region Properties

    public long TotalBytes { get; init; }

    public long FreeBytes { get; init; }

    public bool Known => TotalBytes > 0;

    public double TotalGb => TotalBytes / (1024.0 * 1024 * 1024);

    public double FreeGb => FreeBytes / (1024.0 * 1024 * 1024);

    #endregion
}


public interface IMemoryInfo
{
    #region Public Methods

    MemorySnapshot Get();

    #endregion
}


/// <summary>
/// Reads physical memory cross-platform: GlobalMemoryStatusEx on Windows, /proc/meminfo on Linux,
/// hw.memsize on macOS. The Snapdragon target uses the Windows path.
/// </summary>
public sealed partial class MemoryInfo(ILogger<MemoryInfo> logger) : IMemoryInfo
{
    #region Public Methods

    public MemorySnapshot Get()
    {
        try
        {
            if (OperatingSystem.IsWindows())
            {
                return WindowsMemory();
            }

            if (OperatingSystem.IsLinux())
            {
                return LinuxMemory();
            }

            if (OperatingSystem.IsMacOS())
            {
                return MacMemory();
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Could not read physical memory");
        }

        return new MemorySnapshot();
    }

    #endregion

    #region Windows

    [StructLayout(LayoutKind.Sequential)]
    private struct MemoryStatusEx
    {
        public uint Length;
        public uint MemoryLoad;
        public ulong TotalPhys;
        public ulong AvailPhys;
        public ulong TotalPageFile;
        public ulong AvailPageFile;
        public ulong TotalVirtual;
        public ulong AvailVirtual;
        public ulong AvailExtendedVirtual;
    }

    [LibraryImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool GlobalMemoryStatusEx(ref MemoryStatusEx buffer);

    private static MemorySnapshot WindowsMemory()
    {
        var status = new MemoryStatusEx { Length = (uint)Marshal.SizeOf<MemoryStatusEx>() };
        if (GlobalMemoryStatusEx(ref status))
        {
            return new MemorySnapshot { TotalBytes = (long)status.TotalPhys, FreeBytes = (long)status.AvailPhys };
        }

        return new MemorySnapshot();
    }

    #endregion

    #region Linux

    private static MemorySnapshot LinuxMemory()
    {
        long total = 0;
        long available = 0;

        foreach (var line in File.ReadLines("/proc/meminfo"))
        {
            if (line.StartsWith("MemTotal:", StringComparison.Ordinal))
            {
                total = ParseMeminfoKb(line);
            }
            else if (line.StartsWith("MemAvailable:", StringComparison.Ordinal))
            {
                available = ParseMeminfoKb(line);
            }
        }

        return new MemorySnapshot { TotalBytes = total * 1024, FreeBytes = available * 1024 };
    }

    private static long ParseMeminfoKb(string line)
    {
        var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length >= 2 && long.TryParse(parts[1], out var kb) ? kb : 0;
    }

    #endregion

    #region macOS

    [LibraryImport("libc", SetLastError = true, StringMarshalling = StringMarshalling.Utf8)]
    private static partial int sysctlbyname(string name, out long value, ref nuint length, IntPtr newValue, nuint newLength);

    private static MemorySnapshot MacMemory()
    {
        var length = (nuint)sizeof(long);
        if (sysctlbyname("hw.memsize", out var memSize, ref length, IntPtr.Zero, 0) == 0 && memSize > 0)
        {
            // vm_stat-based free accounting is impractical here; report total as free so fit stays optimistic.
            return new MemorySnapshot { TotalBytes = memSize, FreeBytes = memSize };
        }

        return new MemorySnapshot();
    }

    #endregion
}
