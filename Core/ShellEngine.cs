/// <summary>
/// Main shell engine loop
/// </summary>
public class ShellEngine : IShellController
{
    private readonly CommandProcessor _processor;
    private readonly BuiltInManager _manager;

    private bool _isRunning = true;

    public ShellEngine(CommandProcessor processor, BuiltInManager manager)
    {
        _processor = processor;
        _manager = manager;
    }

    public void Run()
    {
        _manager.RegisterCommand("quit", new Quit(this));

        Logger.Log(Logger.LogLevel.Info, "Shell Loop Running");
        while (_isRunning)
        {
            Console.Write($"{Environment.CurrentDirectory}> ");

            var inputLine = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(inputLine))
            {
                _processor.ProcessInput(inputLine);
            }
        }
        Logger.Log(Logger.LogLevel.Info, "Shell Loop Exited");
    }

    public override void RequestShutdown()
    {
        _isRunning = false;
    }
}