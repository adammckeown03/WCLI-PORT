using System.IO;

public class Whomai : Command
{
    public Whomai() :
        base("whoami", "displays the current user")
    {
        Console.WriteLine("whoami command created");
    }

    public override void Execute(List<string> args)
    {
        Console.WriteLine($"Current user: {Environment.UserName}");
    }
}