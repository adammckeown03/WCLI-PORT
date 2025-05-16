using MyShell.Config;

/// <summary>
/// Main entry point of program
/// </summary>
public class Program
{
    public static void Main(string[] args)
    {
        var logger = new Logger();

        Logger.Header("Starting Shell Execution\n");

        var config = ShellConfig.Get();
        var manager = new BuiltInManager();
        var processor = new CommandProcessor(manager);
        var shell = new ShellEngine(processor, manager);

        ShellUtils.ApplyConsoleColours(config);
        ShellUtils.Welcome();

        shell.Run();

        Logger.Header("Ending Shell Execution");
    }
}