namespace QairtTui.Infrastructure.Logging;


public sealed class CrashLog(IAppPaths paths) : ICrashLog
{
    #region Public Methods

    public void Record(string where, Exception exception)
    {
        try
        {
            Directory.CreateDirectory(paths.LogsDirectory);
            var block =
                $"[{DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss}] {where}{Environment.NewLine}" +
                $"{exception.GetType().Name}: {exception.Message}{Environment.NewLine}" +
                $"{exception.StackTrace}{Environment.NewLine}{Environment.NewLine}";
            File.AppendAllText(paths.ErrorLogFile, block);
        }
        catch (IOException)
        {
            // Crash logging is best-effort; never let it mask or replace the original failure.
        }
    }

    #endregion
}
