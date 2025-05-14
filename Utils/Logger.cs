/// <summary>
/// Logging Functionality
/// </summary>
public class Logger
{
    private static StreamWriter _logFile = null!;
    private static readonly string _logPath = Path.Combine(ShellUtils.GetExecutableDirectory(), "WCLI-PORT.log");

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
            _logFile = new StreamWriter(_logPath, append: false);
            Log(LogLevel.Info, "Log file opened successfully");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Cannot open log file at: {_logPath}\n{ex.Message}");
        }
    }

    private static string LogLevelToString(LogLevel level)
    {
        return level switch
        {
            LogLevel.Debug => "[DEBUG]",
            LogLevel.Info => "[INFO]",
            LogLevel.Warning => "[WARNING]",
            LogLevel.Error => "[ERROR]",
            LogLevel.Test => "[Test]",
            _ => "[UNKNOWN]"
        };
    }

    public static void Log(LogLevel level, string message)
    {
        var timestamp = ShellUtils.GetTimestamp();
        var levelTag = LogLevelToString(level);
        var logMessage = $"{timestamp} {levelTag} | {message}";

        try
        {
            _logFile?.WriteLine(logMessage);
            _logFile?.Flush();
        }
        catch (IOException)
        {
            Console.Error.WriteLine("ERROR: Could not write to log file.");
        }
    }

    public static void Header(string testCaseName)
    {
        var header = $"\n-- {testCaseName} --";
        _logFile?.WriteLine(header);
        _logFile?.Flush();
    }
}