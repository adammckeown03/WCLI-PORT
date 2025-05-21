using MyShell.Config;

/// <summary>
/// Logging functionality
/// </summary>
public class Logger
{
    private static StreamWriter _logFile = null!;
    private static bool _isInitialised;

    public enum LogLevel
    {
        Debug,
        Info,
        Warning,
        Error,
        Test
    }

    public Logger()
    {
        try
        {
            _isInitialised = true;

            var logPath = ShellConfig.Get().LogPath;
            _logFile = new StreamWriter(logPath, append: false);
            Log(LogLevel.Info, "Log file opened successfully");
        }
        catch (IOException ex)
        {
            LogError($"Cannot open log file. {ex.Message}");
        }
    }

    private static string LogLevelToString(LogLevel level)
    {
        switch (level)
        {
        case LogLevel.Debug: return "[DEBUG]";
        case LogLevel.Info: return "[INFO]";
        case LogLevel.Warning: return "[WARNING]";
        case LogLevel.Error: return "[ERROR]";
        case LogLevel.Test: return "[Test]";
        default: return "[UNKNOWN]";
        }
    }

    public static void Log(LogLevel level, string message)
    {
        var timestamp = ShellUtils.GetTimestamp();
        var levelTag = LogLevelToString(level);
        var logMessage = $"{timestamp} {levelTag} | {message}";

        if (_isInitialised)
        {
            _logFile.WriteLine(logMessage);
            _logFile.Flush();
        }
        else
        {
            LogError("Logger is not initialised.");
        }
    }

    public static void LogError(string message)
    {
        var timestamp = ShellUtils.GetTimestamp();
        const string levelTag = "[Error]";
        var logMessage = $"{timestamp} {levelTag} | {message}";

        if (_isInitialised)
        {
            _logFile.WriteLine(logMessage);
            _logFile.Flush();
        }
        else
        {
            Console.Error.WriteLine("Logger is not initialised.");
        }
        Console.Error.WriteLine(message);
    }

    public static void Header(string testCaseName)
    {
        var header = $"\n-- {testCaseName} --";
        _logFile.WriteLine(header);
        _logFile.Flush();
    }
}