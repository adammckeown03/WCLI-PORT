public class Pause : Command
{
    public Pause() :
        base("pause", "pauses the shell enviornment")
    {
        Console.WriteLine("pause command created");
    }

    public override void Execute(List<string> args)
    {
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }
}