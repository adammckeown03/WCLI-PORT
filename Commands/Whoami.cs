/// <summary>
/// Displays the current user
/// </summary>
public class Whoami : Command
{
    public Whoami() : base("whoami (alias : who)", "displays the current user")
    {
        Logger.Log(Logger.LogLevel.Info, "WhoamiCommand Created");
    }

    public override void Execute(IEnumerable<string> args)
    {
        Console.WriteLine($"Current user: {Environment.UserName}");
        Logger.Log(Logger.LogLevel.Info, "WhoamiCommand Executed");
    }
}