public class Quit : Command
{
    private readonly IShellController _controller;

    public Quit(IShellController controller) :
        base("quit", "exits the shell environment")
    {
        _controller = controller;

        Console.WriteLine("quit command created");
    }

    public override void Execute(List<string> args)
    {
        Console.WriteLine("quit command executed");

        _controller.RequestShutdown();
    }
}