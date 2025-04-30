public class Type : FileCommand
{
    public Type() :
        base("type", "displays contents of a text file")
    {
        Logger.Log(Logger.LogLevel.Info, "TypeCommand Created");
    }

    public override void Execute(List<string> args)
    {
        if (args.Count < 2)
        {
            Console.Error.WriteLine("Usage: type <filename>");
            return;
        }
        var filePath = args[1];
        PrintFile(filePath);
    }
}