using MyShell.Config;

/// <summary>
/// Main Entry Point Of Program
/// </summary>
internal static class Program
{
    private static void Main(string[] args)
    {
        var logger = new Logger();

        Logger.Header("Starting Shell Execution");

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