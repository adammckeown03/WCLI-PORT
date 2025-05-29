/// <summary>
/// Pauses the shell environment
/// </summary>
public class Pause : Command
{
    public Pause() : base("pause (alias : p)", "pauses the shell environment")
    {
        Logger.Log(Logger.LogLevel.Info, "PauseCommand Created");
    }

    public override void Execute(IEnumerable<string> args)
    {
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
        Logger.Log(Logger.LogLevel.Info, "PauseCommand Executed");
    }
}