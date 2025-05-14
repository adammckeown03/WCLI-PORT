using System.Reflection;
using MyShell.Config;

/// <summary>
/// Stateless Class With Static Helper Functions  
/// </summary>
public static class ShellUtils
{
    public static void Welcome()
    {
        var username = Environment.UserName;
        var version = ShellConfig.Get().Version;

        Console.WriteLine("+---------------------------------------+");
        Console.WriteLine("|                                       |");
        Console.WriteLine("|              MyShell                  |");
        Console.WriteLine("|                                       |");
        Console.WriteLine($"|           Name: {username,-22}|");
        Console.WriteLine($"|           Version: {version,-19}|");
        Console.WriteLine("|                                       |");
        Console.WriteLine("+---------------------------------------+");
        Console.WriteLine(GetTimestamp());
        Console.WriteLine("type 'help' for usable commands\n");
    }

    public static string GetTimestamp()
    {
        return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
    }

    public static string GetExecutableDirectory()
    {
        return Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)
               ?? Directory.GetCurrentDirectory();
    }

    public static void ApplyConsoleColours(ShellConfig config)
    {
        Console.BackgroundColor = ParseColour(config.BackgroundColour);
        Console.ForegroundColor = ParseColour(config.TextColour);
    }

    private static ConsoleColor ParseColour(string value)
    {
        try
        {
            return (ConsoleColor) Enum.Parse(typeof(ConsoleColor), value, ignoreCase: true);
        }
        catch
        {
            return ConsoleColor.Gray;
        }
    }
}