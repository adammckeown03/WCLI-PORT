public class ShellEngine(CommandProcessor processor, BuiltInManager manager) : IShellController
{

    private string? _inputLine;
    private bool _isRunning = true;

    public void Run()
    {
        ShellConfig.Get().ApplyConsoleColours();
        ShellUtils.Welcome();

        manager.RegisterCommand("quit", new Quit(this));

        Logger.Log(Logger.LogLevel.Info, "Shell Loop Running");

        while (_isRunning)
        {
            Console.Write($"{Environment.CurrentDirectory}> ");

            _inputLine = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(_inputLine))
            {
                processor.ProcessInput(_inputLine);
            }
        }
        Logger.Log(Logger.LogLevel.Info, "Shell Loop Exited");
    }

    public override void RequestShutdown()
    {
        _isRunning = false;
    }
}