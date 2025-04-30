public class Quit : Command
{
    private readonly IShellController _controller;

    public Quit(IShellController controller) :
        base("quit", "exits the shell environment")
    {
        _controller = controller;

        Logger.Log(Logger.LogLevel.Info, "QuitCommand Created");
    }

    public override void Execute(List<string> args)
    {
        Console.WriteLine("quit command executed");

        _controller.RequestShutdown();
    }
}