public class Type : FileCommand
{
    public Type() :
        base("type", "displays contents of a text file")
    {
        Console.WriteLine("type command created");
    }

    public override void Execute(List<string> args)
    {
        if (args.Count < 2)
        {
            Console.Error.WriteLine("Usage: type <filename>");
            return;
        }
        string filePath = args[1];
        printFile(filePath);
    }
}