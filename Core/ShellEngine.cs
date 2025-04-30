public class ShellEngine(CommandProcessor processor, BuiltInManager manager) : IShellController
{

    private string? _inputLine;
    private bool _isRunning = true;

    public void Run()
    {
        manager.RegisterCommand("quit", new Quit(this));

        while (_isRunning)
        {
            Console.Write($"{Environment.CurrentDirectory}> ");

            _inputLine = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(_inputLine))
            {
                processor.ProcessInput(_inputLine);
            }
        }
    }

    public override void RequestShutdown()
    {
        _isRunning = false;
    }
}