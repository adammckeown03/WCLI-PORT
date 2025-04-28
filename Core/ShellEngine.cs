public class ShellEngine : IShellController
{
    private readonly CommandProcessor _processor;
    private readonly BuiltInManager _manager;

    private string? _inputLine;
    private bool _isRunning = true;

    public ShellEngine(CommandProcessor processor, BuiltInManager manager)
    {
        _manager = manager;
        _processor = processor;
    }

    public void run()
    {
        _manager.RegisterCommand("quit", new Quit(this));

        while (_isRunning)
        {
            Console.Write($"{Environment.CurrentDirectory}> ");

            _inputLine = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(_inputLine))
            {
                _processor.ProcessInput(_inputLine);
            }
        }
    }

    public override void RequestShutdown()
    {
        _isRunning = false;
    }
}