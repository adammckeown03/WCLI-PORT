/// <summary>
/// Writes arguments to standard output
/// </summary>
public class Echo : Command
{
    public Echo() : base("echo (alias : e)", "writes arguments to standard output")
    {
        Logger.Log(Logger.LogLevel.Info, "EchoCommand Created");
    }

    public override void Execute(IEnumerable<string> args)
    {
        var list = args.ToList();
        if (list.Count >= 2)
        {
            Console.WriteLine(string.Join(" ", list.Skip(1)));
            Logger.Log(Logger.LogLevel.Info, "EchoCommand Executed");
        }
        else
        {
            Logger.LogError("Not enough arguments - Usage: echo <string>");
        }
    }
}