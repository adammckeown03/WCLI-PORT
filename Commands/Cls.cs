/// <summary>
/// Clears Console Screen
/// </summary>
public class Cls : Command
{
    public Cls() :
        base("cls", "clears console screen")
    {
        Logger.Log(Logger.LogLevel.Info, "ClsCommand Created");
    }

    public override void Execute(List<string> args)
    {
        Console.Clear();
        Logger.Log(Logger.LogLevel.Info, "ClsCommand Executed");
    }
}