/// <summary>
/// Displays contents of a text file
/// </summary>
public class Type : FileCommand
{
    public Type() : base("type (alias : t)", "displays contents of a text file")
    {
        Logger.Log(Logger.LogLevel.Info, "TypeCommand Created");
    }

    public override void Execute(IEnumerable<string> args)
    {
        var list = args.ToList();
        if (list.Count >= 2)
        {
            var filePath = list[1];
            PrintFile(filePath);
            Logger.Log(Logger.LogLevel.Info, "TypeCommand Executed");
        }
        else
        {
            Logger.LogError("Not enough arguments - Usage: type <filename>");
        }
    }
}