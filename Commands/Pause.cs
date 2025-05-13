/// <summary>
/// Pauses The Shell Environment
/// </summary>
public class Pause : Command
{
    public Pause() :
        base("pause", "pauses the shell environment")
    {
        Logger.Log(Logger.LogLevel.Info, "PauseCommand Created");
    }

    public override void Execute(List<string> args)
    {
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
        Logger.Log(Logger.LogLevel.Info, "PauseCommand Executed");
    }
}