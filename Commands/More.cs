/// <summary>
/// Displays 20 lines of output from text file
/// </summary>
public class More : FileCommand
{
    public More() : base("more (alias : m)", "displays 20 lines of output from text file")
    {
        Logger.Log(Logger.LogLevel.Info, "More Command Created");
    }

    public override void Execute(IEnumerable<string> args)
    {
        var list = args.ToList();
        if (list.Count >= 2)
        {
            var filePath = list[1];
            PrintPaged(filePath);
            Logger.Log(Logger.LogLevel.Info, "MoreCommand Executed");
        }
        else
        {
            Logger.LogError("Not enough arguments - Usage: more <filename>");
        }
    }
}