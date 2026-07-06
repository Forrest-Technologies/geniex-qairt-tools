namespace QairtTui.Infrastructure.Logging;


/// <summary>
/// An <see cref="ILoggerProvider"/> that writes to a daily file under ~/.gqt/logs. The console is
/// off-limits for logging because the TUI owns the screen; diagnostics go to disk only.
/// </summary>
public sealed class FileLoggerProvider : ILoggerProvider
{
    #region Private Fields

    private readonly object gate = new();
    private readonly string logFilePath;
    private readonly LogLevel minLevel;

    #endregion

    #region Constructors

    public FileLoggerProvider(IAppPaths paths, LogLevel minLevel)
    {
        this.minLevel = minLevel;
        Directory.CreateDirectory(paths.LogsDirectory);
        logFilePath = Path.Combine(paths.LogsDirectory, $"gqt-{DateTime.Now:yyyyMMdd}.log");
    }

    #endregion

    #region Public Methods

    public ILogger CreateLogger(string categoryName) => new FileLogger(categoryName, this);

    public void Dispose()
    {
    }

    #endregion

    #region Helpers

    internal LogLevel MinLevel => minLevel;

    internal void Append(string line)
    {
        lock (gate)
        {
            try
            {
                File.AppendAllText(logFilePath, line + Environment.NewLine);
            }
            catch (IOException)
            {
                // Logging must never throw into application code.
            }
        }
    }

    #endregion

    #region Nested Types

    private sealed class FileLogger(string category, FileLoggerProvider provider) : ILogger
    {
        public IDisposable BeginScope<TState>(TState state) where TState : notnull => NullScope.Instance;

        public bool IsEnabled(LogLevel logLevel) => logLevel >= provider.MinLevel && logLevel != LogLevel.None;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel))
            {
                return;
            }

            var message = formatter(state, exception);
            var line = $"[{DateTime.Now:HH:mm:ss.fff}] {logLevel,-11} {category}: {message}";
            if (exception is not null)
            {
                line += $"{Environment.NewLine}{exception}";
            }

            provider.Append(line);
        }
    }

    private sealed class NullScope : IDisposable
    {
        public static readonly NullScope Instance = new();

        public void Dispose()
        {
        }
    }

    #endregion
}
