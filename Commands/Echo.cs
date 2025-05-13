/// <summary>
/// Writes Arguments To Standard Output
/// </summary>
public class Echo : Command
{
    public Echo() :
        base("echo", "writes arguments to standard output")
    {
        Logger.Log(Logger.LogLevel.Info, "EchoCommand Created");
    }

    public override void Execute(List<string> args)
    {
        if (args.Count >= 2)
        {
            Console.WriteLine(string.Join(" ", args.Skip(1)));
            Logger.Log(Logger.LogLevel.Info, "EchoCommand Executed");
        }
        else
        {
            Console.Error.WriteLine("Usage: echo <string>");
            Logger.Log(Logger.LogLevel.Error, "Not enough arguments passed to echo");
        }
    }
}