/// <summary>
/// Displays Contents Of A Text File
/// </summary>
public class Type : FileCommand
{
    public Type() :
        base("type", "displays contents of a text file")
    {
        Logger.Log(Logger.LogLevel.Info, "TypeCommand Created");
    }

    public override void Execute(List<string> args)
    {
        if (args.Count >= 2)
        {
            var filePath = args[1];
            PrintFile(filePath);

            Logger.Log(Logger.LogLevel.Info, "TypeCommand Executed");
        }
        else
        {
            Console.Error.WriteLine("Usage: type <filename>");
            Logger.Log(Logger.LogLevel.Error, "Not enough arguments passed to type");
        }
    }
}