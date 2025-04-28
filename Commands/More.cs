public class More : FileCommand
{
    public More() :
        base("more", "displays 20 lines of output from textfile")
    {
        Console.WriteLine("more command created");
    }

    public override void Execute(List<string> args)
    {
        if (args.Count < 2)
        {
            Console.Error.WriteLine("Usage: more <filename>");
            return;
        }
        string filePath = args[1];
        printPaged(filePath, _maxLines);
    }
}