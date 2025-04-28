public class Echo : Command
{
    public Echo() :
        base("echo", "writes arguments to standard output")
    {
        Console.WriteLine("echo command created");
    }

    public override void Execute(List<string> args)
    {
        if (args.Count < 2)
        {
            Console.Error.WriteLine("Usage: echo <string>");
            return;
        }
        Console.WriteLine(string.Join(" ", args.Skip(1)));
    }
}