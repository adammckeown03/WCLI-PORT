/// <summary>
/// Displays The Current User
/// </summary>
public class Whoami : Command
{
    public Whoami() :
        base("whoami", "displays the current user")
    {
        Logger.Log(Logger.LogLevel.Info, "WhoamiCommand Created");
    }

    public override void Execute(List<string> args)
    {
        Console.WriteLine($"Current user: {Environment.UserName}");
        Logger.Log(Logger.LogLevel.Info, "WhoamiCommand Executed");
    }
}