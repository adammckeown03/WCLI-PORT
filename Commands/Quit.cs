/// <summary>
/// Exits the shell environment
/// </summary>
public class Quit : Command
{
    private readonly IShellController _controller;

    public Quit(IShellController controller) : base("quit (alias : q)", "exits the shell environment")
    {
        _controller = controller;
        Logger.Log(Logger.LogLevel.Info, "QuitCommand Created");
    }

    public override void Execute(IEnumerable<string> args)
    {
        _controller.RequestShutdown();
        Logger.Log(Logger.LogLevel.Info, "QuitCommand Executed");
    }
}