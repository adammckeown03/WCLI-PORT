public class Cls : Command
{
    public Cls() :
        base("cls", "clears console screen")
    {
        Console.WriteLine("cls command created");
    }

    public override void Execute(List<string> args)
    {
        Console.Clear();
    }
}