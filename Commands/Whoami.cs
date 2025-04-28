using System.IO;

public class Whoami : Command
{
    public Whoami() :
        base("whoami", "displays the current user")
    {
        Console.WriteLine("whoami command created");
    }

    public override void Execute(List<string> args)
    {
        Console.WriteLine($"Current user: {Environment.UserName}");
    }
}