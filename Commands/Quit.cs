public class Quit : Command
{
    public Quit() :
        base("quit", "exits the shell environment")
    {
        Console.WriteLine("quit command created");
    }

    public override void Execute(List<string> args)
    {
        Console.WriteLine("quit commmand executed");
    }
}