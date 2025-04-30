using System.Reflection;

public static class ShellUtils
{
    public static string GetTimestamp()
    {
        return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
    }

    public static string GetExecutableDirectory()
    {
        return Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)
               ?? Directory.GetCurrentDirectory();
    }
}