internal class Program
{
    private static void Main(string[] args)
    {
        var logger = new Logger();

        logger.Header("Starting Shell Execution");

        var config = ShellConfigLoader.Load();
        var manager = new BuiltInManager();
        var processor = new CommandProcessor(manager);
        var shell = new ShellEngine(processor, manager);

        shell.Run();

        logger.Header("Ending Shell Execution");
    }
}