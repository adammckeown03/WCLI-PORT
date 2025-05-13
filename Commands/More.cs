/// <summary>
/// Displays 20 Lines Of Output From Text File
/// </summary>
public class More : FileCommand
{
    public More() :
        base("more", "displays 20 lines of output from text file")
    {
        Logger.Log(Logger.LogLevel.Info, "More Command Created");
    }

    public override void Execute(List<string> args)
    {
        if (args.Count >= 2)
        {
            var filePath = args[1];
            PrintPaged(filePath, _maxLines);

            Logger.Log(Logger.LogLevel.Info, "MoreCommand Executed");
        }
        else
        {
            Console.Error.WriteLine("Usage: more <filename>");
            Logger.Log(Logger.LogLevel.Error, "Not enough arguments passed to more");
        }
    }
}