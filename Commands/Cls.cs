/// <summary>
/// Clears console screen
/// </summary>
public class Cls : Command
{
    public Cls() : base("cls (alias : clear)", "clears console screen")
    {
        Logger.Log(Logger.LogLevel.Info, "ClsCommand Created");
    }

    public override void Execute(IEnumerable<string> args)
    {
        Console.Clear();
        Logger.Log(Logger.LogLevel.Info, "ClsCommand Executed");
    }
}